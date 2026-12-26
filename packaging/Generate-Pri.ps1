param([Parameter(Mandatory=$true)][string]$PublishPath)
$ErrorActionPreference = 'Stop'
$publish = (Resolve-Path $PublishPath).Path
$parent = Split-Path $publish
$makePri = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin" -Filter MakePri.exe -Recurse -ErrorAction SilentlyContinue |
    Where-Object FullName -match '\\x64\\makepri\.exe$' | Sort-Object FullName -Descending | Select-Object -First 1
if (!$makePri) { throw 'Install the Windows SDK x64 MakePri tool before publishing WinTP.' }
$rootPri = Join-Path $publish 'resources.pri'
$inventory = @(Get-ChildItem $publish -Recurse -File | Where-Object Extension -in '.pri','.xbf')
$inventory | Select-Object FullName,Length | Format-Table -AutoSize | Out-String -Width 220 | Set-Content (Join-Path $parent 'resource-inventory.txt')
$sourceDir = Split-Path $PSScriptRoot
$generatedApp = Get-ChildItem (Join-Path $sourceDir 'obj') -Recurse -File -Filter 'App.g*.cs'
foreach ($f in $generatedApp) {
  $lines = @(Get-Content $f.FullName)
  $matches = Select-String -Path $f.FullName -Pattern 'void InitializeComponent|void Connect' -Context 0,32
  ($f.FullName + "`n" + ($matches | Out-String -Width 200)) | Add-Content (Join-Path $parent 'app-generated.txt')
}
# Keep the compiler-generated application index: it maps App.xaml to App.xbf.
# Rebuilding only dependency PRIs loses that mapping and can silently skip the XAML resources.
if (Test-Path $rootPri) {
    Write-Output 'Using the compiler-generated application resources.pri.'
    & $makePri.FullName dump /if $rootPri /of (Join-Path $parent 'app-pri-dump.xml') /o
    if ($LASTEXITCODE -ne 0) { throw 'Compiler-generated application PRI is invalid.' }
    return
}
$work = Join-Path $parent ('pri-' + [guid]::NewGuid().ToString('N'))
$inputDir = Join-Path $work 'input'
New-Item $inputDir -ItemType Directory -Force | Out-Null
try {
    $dependencies = @(Get-ChildItem $publish -Recurse -File | Where-Object Extension -in '.pri','.xbf')
    if (!$dependencies.Count) { throw 'The self-contained WinUI dependency PRI files are missing.' }
    # Index only dependency PRI files. Indexing loose files AND those same imported
    # PRI entries creates duplicate candidates for WinUI assets (PRI277).
    foreach ($file in $dependencies) {
        $relative = $file.FullName.Substring($publish.Length).TrimStart('\','/')
        $target = Join-Path $inputDir $relative
        New-Item (Split-Path $target) -ItemType Directory -Force | Out-Null
        Copy-Item $file.FullName $target
        Write-Output "Import dependency PRI: $relative"
    }
    $config = Join-Path $work 'config.xml'
    & $makePri.FullName createconfig /cf $config /dq en-US /o
    if ($LASTEXITCODE -ne 0) { throw 'MakePri createconfig failed.' }
    [xml]$xml = Get-Content $config -Raw
    @($xml.SelectNodes('//packaging')) | ForEach-Object { [void]$_.ParentNode.RemoveChild($_) }
    $index = $xml.SelectSingleNode('//index')
    if (!$index) { throw 'MakePri generated a configuration without an index.' }
    if (!$index.SelectSingleNode("indexer-config[translate(@type,'abcdefghijklmnopqrstuvwxyz','ABCDEFGHIJKLMNOPQRSTUVWXYZ')='PRI']")) {
        $priIndexer = $xml.CreateElement('indexer-config')
        $priIndexer.SetAttribute('type', 'PRI')
        [void]$index.AppendChild($priIndexer)
    }
    $xml.Save($config)
    Copy-Item $config (Join-Path $parent 'pri-config.xml') -Force
    $generated = Join-Path $work 'resources.pri'
    & $makePri.FullName new /pr $inputDir /cf $config /in Application /of $generated /o
    if ($LASTEXITCODE -ne 0 -or !(Test-Path $generated)) { throw 'MakePri failed; no stale root PRI will be retained.' }
    if ((Get-Item $generated).Length -lt 1024) { throw 'Generated resources.pri is unexpectedly small.' }
    & $makePri.FullName dump /if $generated /of (Join-Path $parent 'pri-dump.xml') /o
    if ($LASTEXITCODE -ne 0) { throw 'Generated resources.pri could not be inspected.' }
    Copy-Item $generated $rootPri -Force
    Write-Output "Published root resources.pri: $((Get-Item $rootPri).Length) bytes"
} finally {
    Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}
