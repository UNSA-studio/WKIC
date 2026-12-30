param([Parameter(Mandatory=$true)][string]$PublishPath)
$ErrorActionPreference = 'Stop'
$payload = (Resolve-Path $PublishPath).Path
$parent = Split-Path $payload
$out = Join-Path $parent 'installer'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $parent 'package.txt'
function Log([string]$message) { $message | Tee-Object -FilePath $log -Append }
trap { $_ | Out-String | Tee-Object -FilePath $log -Append; throw }
Log "payload=$payload"
& (Join-Path $PSScriptRoot 'Consolidate-ManagedDlls.ps1') -PublishPath $payload | Tee-Object -FilePath $log -Append
if ($env:SIGNING_PFX) {
    Log 'loading configured PFX'
    $file = Join-Path ([IO.Path]::GetTempPath()) ([guid]::NewGuid().ToString()+'.pfx')
    try {
        [IO.File]::WriteAllBytes($file, [Convert]::FromBase64String($env:SIGNING_PFX))
        $password = ConvertTo-SecureString $env:SIGNING_PASSWORD -AsPlainText -Force
        $cert = Import-PfxCertificate -FilePath $file -CertStoreLocation Cert:\CurrentUser\My -Password $password | Where-Object HasPrivateKey | Select-Object -First 1
    } finally { Remove-Item -LiteralPath $file -Force -ErrorAction SilentlyContinue }
} else {
    Log 'creating free self-signed code-signing certificate'
    $cert = New-SelfSignedCertificate -Type CodeSigningCert -Subject 'CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN' -CertStoreLocation Cert:\CurrentUser\My -NotAfter (Get-Date).AddYears(3) -KeyAlgorithm RSA -KeyLength 3072
}
if (!$cert -or !$cert.HasPrivateKey) { throw 'Signing key unavailable' }
Log "certificate=$($cert.Subject) thumbprint=$($cert.Thumbprint)"
Export-Certificate -Cert $cert -FilePath (Join-Path $payload 'WinTP-signer.cer') -Force | Out-Null
$signatureLog = Join-Path $out 'signatures.txt'
function Sign-File([string]$path) {
    Log "signing $(Split-Path $path -Leaf)"
    if (!(Test-Path $path)) { throw "Missing file to sign: $path" }
    Set-AuthenticodeSignature -FilePath $path -Certificate $cert -HashAlgorithm SHA256 | Out-Null
    $sig = Get-AuthenticodeSignature -FilePath $path
    if (!$sig.SignerCertificate) { throw "No signer certificate: $path" }
    if ($sig.SignerCertificate.Thumbprint -ne $cert.Thumbprint) { throw "Unexpected signer: $path" }
    if ($sig.Status -eq 'HashMismatch' -or $sig.Status -eq 'NotSigned' -or $sig.Status -eq 'Incompatible') { throw "Invalid Authenticode signature: $path ($($sig.Status))" }
    "$(Split-Path $path -Leaf) : $($sig.Status) : $($sig.SignerCertificate.Subject)" | Add-Content -LiteralPath $signatureLog
}
foreach ($name in @('WinTP.exe','WinTP.Bench.dll','WinTP.dll','WinARP.exe')) { Sign-File (Join-Path $payload $name) }
$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
if (!(Test-Path $iscc)) { throw 'Install Inno Setup 6.3 or newer' }
Log 'building Inno Setup installer'
& $iscc ("/DPayload=" + $payload) (Join-Path $PSScriptRoot 'WinTP.iss') 2>&1 | Tee-Object -FilePath (Join-Path $out 'innosetup.log') -Append
if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed with $LASTEXITCODE" }
$installer = Join-Path $out 'WinTP-Setup-x64.exe'
Sign-File $installer
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = Join-Path $out 'WinTP-portable-x64.zip'
if (Test-Path $zip) { Remove-Item $zip -Force }
Log 'creating portable ZIP'
[IO.Compression.ZipFile]::CreateFromDirectory($payload, $zip, [IO.Compression.CompressionLevel]::Optimal, $false)
$archive = [IO.Compression.ZipFile]::OpenRead($zip)
try {
    $dllDir = Get-ChildItem -LiteralPath $payload -Directory | Where-Object { Test-Path (Join-Path $_.FullName 'System.IO.Compression.dll') } | Select-Object -First 1
if (!$dllDir) { throw 'Consolidated DLL folder not found' }
Log "consolidated folder: $($dllDir.Name)"
foreach ($rel in @('WinTP.exe','WinTP.dll','WinTP.Bench.dll','WinARP.exe','coreclr.dll','resources.pri','Theme.xaml','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/DirectX-SDK-Samples.txt','LICENSES/raylib.txt','assets/app.ico','WinTP-signer.cer',($dllDir.Name + '/System.IO.Compression.dll'))) {
        if (!$archive.GetEntry($rel)) { throw "Missing portable content: $rel" }
    }
} finally { $archive.Dispose() }
Get-FileHash -Algorithm SHA256 -Path $installer,$zip | ForEach-Object { "$($_.Hash.ToLowerInvariant())  $(Split-Path $_.Path -Leaf)" } | Set-Content (Join-Path $out 'SHA256.txt') -Encoding ascii
Log 'packaging completed'
Get-Content (Join-Path $out 'SHA256.txt')