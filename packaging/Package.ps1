param([Parameter(Mandatory=$true)][string]$PublishPath)
$ErrorActionPreference = 'Stop'
$payload = (Resolve-Path $PublishPath).Path
$out = Join-Path (Split-Path $payload) 'installer'
New-Item -ItemType Directory -Force -Path $out | Out-Null
if ($env:SIGNING_PFX) {
    $file = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString()+'.pfx')
    try {
        [IO.File]::WriteAllBytes($file, [Convert]::FromBase64String($env:SIGNING_PFX))
        $password = ConvertTo-SecureString $env:SIGNING_PASSWORD -AsPlainText -Force
        $cert = Import-PfxCertificate -FilePath $file -CertStoreLocation Cert:\CurrentUser\My -Password $password |
            Where-Object HasPrivateKey | Select-Object -First 1
    } finally { Remove-Item -LiteralPath $file -Force -ErrorAction SilentlyContinue }
} else {
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject 'CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN' -CertStoreLocation Cert:\CurrentUser\My -NotAfter (Get-Date).AddYears(3) -KeyAlgorithm RSA -KeyLength 3072
}
if (!$cert -or !$cert.HasPrivateKey) { throw 'Signing key unavailable' }
if ($cert.GetNameInfo([Security.Cryptography.X509Certificates.X509NameType]::EmailName, $false) -ne 'UNSA-studio@outlook.com') { throw 'Unexpected signing contact' }
Export-Certificate -Cert $cert -FilePath (Join-Path $payload 'WinTP-signer.cer') -Force | Out-Null
function Sign-File([string]$path) {
    Set-AuthenticodeSignature -FilePath $path -Certificate $cert -HashAlgorithm SHA256 | Out-Null
    $sig = Get-AuthenticodeSignature -FilePath $path
    if ($sig.SignerCertificate.Thumbprint -ne $cert.Thumbprint -or $sig.Status -in @('HashMismatch','NotSigned','NotSupportedFileFormat','Incompatible')) { throw "Invalid Authenticode signature: $path" }
    # Self-signed certs are not system-trusted. Do not import any certificate into Root.
    "$(Split-Path $path -Leaf) : $($sig.Status) : $($sig.SignerCertificate.Subject) : $($cert.Thumbprint)" | Tee-Object -FilePath (Join-Path $out 'signatures.txt') -Append
}
foreach ($name in @('WinTP.exe','WinTP.Bench.dll','WinTP.dll')) { Sign-File (Join-Path $payload $name) }
$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (!(Test-Path $iscc)) { throw 'Install Inno Setup 6.3 or newer' }
& $iscc ("/DPayload=" + $payload) (Join-Path $PSScriptRoot 'WinTP.iss') | Select-Object -Last 8
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup failed' }
$installer = Join-Path $out 'WinTP-Setup-x64.exe'
Sign-File $installer
$zip = Join-Path $out 'WinTP-portable-x64.zip'
if (Test-Path $zip) { Remove-Item $zip -Force }
[IO.Compression.ZipFile]::CreateFromDirectory($payload, $zip, [IO.Compression.CompressionLevel]::Optimal, $false)
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    foreach ($rel in @('WinTP.exe','WinTP.dll','WinTP.Bench.dll','coreclr.dll','Microsoft.UI.Xaml.dll','resources.pri','Theme.xaml','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/DirectX-SDK-Samples.txt','LICENSES/raylib.txt','assets/app.ico','WinTP-signer.cer')) {
        if (!$archive.GetEntry($rel)) { throw "Missing portable content: $rel" }
    }
} finally { $archive.Dispose() }
Get-FileHash -Algorithm SHA256 -Path $installer,$zip | ForEach-Object { "$($_.Hash.ToLowerInvariant())  $(Split-Path $_.Path -Leaf)" } | Set-Content (Join-Path $out 'SHA256.txt') -Encoding ascii
Get-Content (Join-Path $out 'SHA256.txt')