param([Parameter(Mandatory=$true)][string]$PublishPath)
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path $PublishPath).Path
$subName = 'DLL Code files'
$sub = Join-Path $root $subName

function Test-ManagedAssembly([string]$path) {
    $fs = [IO.File]::OpenRead($path)
    try {
        $br = New-Object IO.BinaryReader($fs)
        $fs.Position = 0x3C
        $peOffset = $br.ReadInt32()
        if ($peOffset -le 0 -or ($peOffset + 24) -ge $fs.Length) { return $false }
        $fs.Position = $peOffset
        $sig = $br.ReadUInt32()
        if ($sig -ne 0x00004550) { return $false }
        [void]$br.ReadUInt16()
        [void]$br.ReadUInt16()
        [void]$br.ReadUInt32()
        [void]$br.ReadUInt32()
        [void]$br.ReadUInt32()
        [void]$br.ReadUInt16()
        [void]$br.ReadUInt16()
        $optStart = $fs.Position
        $magic = $br.ReadUInt16()
        if ($magic -eq 0x10b) { $comOffset = $optStart + 96 + 14 * 8 }
        elseif ($magic -eq 0x20b) { $comOffset = $optStart + 112 + 14 * 8 }
        else { return $false }
        if (($comOffset + 8) -gt $fs.Length) { return $false }
        $fs.Position = $comOffset
        $rva = $br.ReadUInt32()
        $size = $br.ReadUInt32()
        return ($rva -ne 0 -and $size -ne 0)
    } finally { $fs.Dispose() }
}

$keepRoot = @('hostfxr.dll','hostpolicy.dll','coreclr.dll','clrjit.dll','clrgc.dll','clretwrc.dll','mscordaccore.dll','mscordbi.dll','mscorrc.dll')
$moved = New-Object 'System.Collections.Generic.List[string]'
foreach ($f in Get-ChildItem -LiteralPath $root -Filter *.dll -File) {
    if ($f.Name -like 'WinTP*') { continue }
    # System.Private.CoreLib 由 coreclr 在启动阶段直接按根目录解析，必须留在根目录
    if ($f.Name -ieq 'System.Private.CoreLib.dll') { continue }
    if ($f.Name -ieq 'System.Runtime.dll') { continue }
    # 原生 DLL（WinAppSDK/WinUI 等）由 WindowsAppRuntime 按 exe 目录解析，必须留在根目录
    if (-not (Test-ManagedAssembly $f.FullName)) { continue }
    $moved.Add($f.Name)
}
if ($moved.Count -eq 0) { throw 'No managed assemblies found to consolidate' }

New-Item -ItemType Directory -Force -Path $sub | Out-Null
foreach ($name in $moved) {
    Move-Item -LiteralPath (Join-Path $root $name) -Destination (Join-Path $sub $name) -Force
}

$depsPath = Join-Path $root 'WinTP.deps.json'
$text = [IO.File]::ReadAllText($depsPath)
foreach ($name in $moved) {
    $escaped = [regex]::Escape($name)
    $text = [regex]::Replace($text, '"' + $escaped + '"', '"' + $subName + '/' + $name + '"')
}
[IO.File]::WriteAllText($depsPath, $text, (New-Object System.Text.UTF8Encoding($false)))

# 通过 runtimeconfig 的 STARTUP_HOOKS 在 Main 之前注册程序集解析器，托管 DLL 才能放在子目录
$rcPath = Join-Path $root 'WinTP.runtimeconfig.json'
$rc = Get-Content -LiteralPath $rcPath -Raw | ConvertFrom-Json
if (!$rc.runtimeOptions.configProperties) {
    $rc.runtimeOptions | Add-Member -NotePropertyName configProperties -NotePropertyValue ([pscustomobject]@{}) -Force
}
$rc.runtimeOptions.configProperties | Add-Member -NotePropertyName STARTUP_HOOKS -NotePropertyValue 'WinTP.Hook' -Force
[IO.File]::WriteAllText($rcPath, ($rc | ConvertTo-Json -Depth 30), (New-Object System.Text.UTF8Encoding($false)))
Write-Output "Consolidated $($moved.Count) DLLs (managed + native) into $subName"
Write-Output (($moved | Sort-Object) -join ', ')