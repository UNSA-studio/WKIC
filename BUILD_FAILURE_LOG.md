# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52857759675
42938c2ac795744bf98c1b4262ce93571af5a3eb
failure
verify	Set up job	﻿2026-12-30T22:59:16.6204394Z Current runner version: '2.338.2'
verify	Set up job	2026-12-30T22:59:16.6250154Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-30T22:59:16.6250995Z Hosted Compute Agent
verify	Set up job	2026-12-30T22:59:16.6251632Z Version: 20261207.648
verify	Set up job	2026-12-30T22:59:16.6252282Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-30T22:59:16.6253079Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-30T22:59:16.6253819Z Worker ID: {4cac5600-4d09-4c51-b150-73070f69815d}
verify	Set up job	2026-12-30T22:59:16.6254595Z Region: eastus2
verify	Set up job	2026-12-30T22:59:16.6255177Z Cloud: Azure
verify	Set up job	2026-12-30T22:59:16.6255741Z ##[endgroup]
verify	Set up job	2026-12-30T22:59:16.6257256Z ##[group]Operating System
verify	Set up job	2026-12-30T22:59:16.6257964Z Microsoft Windows Server 2022
verify	Set up job	2026-12-30T22:59:16.6258609Z 10.0.20348
verify	Set up job	2026-12-30T22:59:16.6259140Z Datacenter
verify	Set up job	2026-12-30T22:59:16.6259660Z ##[endgroup]
verify	Set up job	2026-12-30T22:59:16.6260191Z ##[group]Runner Image
verify	Set up job	2026-12-30T22:59:16.6260808Z Image: windows-2022
verify	Set up job	2026-12-30T22:59:16.6261377Z Version: 20261213.394.1
verify	Set up job	2026-12-30T22:59:16.6262608Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-30T22:59:16.6264800Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-30T22:59:16.6265924Z ##[endgroup]
verify	Set up job	2026-12-30T22:59:16.6267117Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-30T22:59:16.6269042Z Contents: read
verify	Set up job	2026-12-30T22:59:16.6269672Z Metadata: read
verify	Set up job	2026-12-30T22:59:16.6270244Z ##[endgroup]
verify	Set up job	2026-12-30T22:59:16.6272351Z Secret source: Actions
verify	Set up job	2026-12-30T22:59:16.6273277Z Cache mode: write
verify	Set up job	2026-12-30T22:59:16.6274016Z Prepare workflow directory
verify	Set up job	2026-12-30T22:59:16.6580669Z Prepare all required actions
verify	Set up job	2026-12-30T22:59:16.6636248Z Getting action download info
verify	Set up job	2026-12-30T22:59:16.9321991Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-30T22:59:17.0283270Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-30T22:59:17.2591869Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-30T22:59:17.3906033Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-30T22:59:17.6623155Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-30T22:59:17.8624343Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8625181Z with:
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8625495Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8625866Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8629155Z   token: ***
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8629452Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8629757Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8630038Z   clean: true
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8630343Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8630705Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8631002Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8631299Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8631601Z   lfs: false
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8631888Z   submodules: false
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8632197Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8632579Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-30T22:59:17.8633097Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:17.9731779Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:59:17.9733116Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-30T22:59:17.9733558Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T22:59:18.0401939Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-30T22:59:18.3534942Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-30T22:59:18.3564100Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:18.3578223Z Temporarily overriding HOME='D:\a\_temp\d52da15c-83a0-42fb-abaf-27ff3ad394fd' before making global git config changes
verify	Run actions/checkout@v4	2026-12-30T22:59:18.3579352Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-30T22:59:18.3587223Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T22:59:18.4130635Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T22:59:18.4134702Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-30T22:59:18.4142260Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T22:59:18.4773010Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-30T22:59:18.4799648Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:59:18.5542613Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:18.5543667Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-30T22:59:18.5549873Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-30T22:59:18.5768412Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:18.5769343Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-30T22:59:18.5777269Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T22:59:18.6016436Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:59:19.8814426Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:59:19.9032139Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:59:20.2730324Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T22:59:20.2946619Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T22:59:20.6670549Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-30T22:59:20.6891019Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:20.6891433Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-30T22:59:20.6900430Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +42938c2ac795744bf98c1b4262ce93571af5a3eb:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3028375Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3029118Z  * [new ref]         42938c2ac795744bf98c1b4262ce93571af5a3eb -> origin/main
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3050729Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3051057Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3052561Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3059918Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3461677Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3681266Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-30T22:59:23.3687860Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T22:59:24.0286723Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-30T22:59:24.0344145Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-30T22:59:24.0476647Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:59:24.0808201Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-30T22:59:24.1005097Z 42938c2ac795744bf98c1b4262ce93571af5a3eb
verify	Run actions/checkout@v4	2026-12-30T22:59:24.1027907Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-30T22:59:24.1033999Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T22:59:24.1246167Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:59:24.4877957Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:59:24.5077735Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:59:24.5103378Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:59:24.5332109Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:59:24.8950293Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T22:59:24.9166498Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T22:59:25.2850379Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-30T22:59:25.3129960Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.3130255Z with:
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.3130418Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.3130612Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.3130766Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.4391747Z (node:780) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.4392439Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:25.5000853Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:26.7246945Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:26.8203603Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-30T22:59:27.5874329Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-30T22:59:27.6602752Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:27.6603051Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:27.6603225Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:27.6603415Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:27.6603606Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:27.6603796Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:27.7539332Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:59:28.1758821Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-30T22:59:28.1999792Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2000324Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2000783Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2001201Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2340120Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2340443Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2340629Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:28.2340823Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3494336Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3496564Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3498326Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3499859Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3501266Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3502686Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3504199Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3505651Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3507343Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3509187Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3510542Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.3512184Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4049804Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4056415Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4111263Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4112692Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4114546Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4116613Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4118798Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4120259Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4121726Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4123136Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4126575Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4128110Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4129840Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4131111Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4132289Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4133550Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4134727Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4161756Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4162960Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4164569Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4165945Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4167441Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4217102Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4297426Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4347655Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.4348946Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5127961Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5610404Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5611316Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5612837Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5746596Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5747983Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5767873Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5858618Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5859994Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5864004Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.5865557Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6053076Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6091511Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6092911Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6190845Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6561435Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6592363Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6740401Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6811641Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6816150Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6902150Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6903598Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6914734Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6916152Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6917869Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6919552Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6920815Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6922413Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6923731Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6925202Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.6926615Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7198098Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7199944Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7201574Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7203275Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7204630Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7206956Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:59:47.7208814Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-30T22:59:47.8423521Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-30T22:59:47.8424430Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-30T22:59:47.8425030Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-30T22:59:47.8425565Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-30T22:59:47.8426066Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-30T22:59:47.8455571Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-30T22:59:47.8455837Z env:
verify	Portable native regression checks	2026-12-30T22:59:47.8456007Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-30T22:59:47.8456199Z ##[endgroup]
verify	Portable native regression checks	2026-12-30T22:59:51.8354553Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-30T22:59:52.9472527Z 
verify	Portable native regression checks	2026-12-30T22:59:56.8479210Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-30T23:00:01.8490732Z   lz4.c
verify	Portable native regression checks	2026-12-30T23:00:07.4121252Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-30T23:00:07.6045921Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-30T23:00:07.6329132Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6329569Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6330132Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6330696Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6331550Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6361321Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6361589Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6361759Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.6361969Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.9415019Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:07.9609949Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:12.3334226Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:39.9539886Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 26.44 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:40.2800845Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:42.7366613Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:43.7590788Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.0115127Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.0446004Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.0848398Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1322117Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1330190Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1330660Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1331033Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1332695Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1334057Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1334486Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1334850Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1335990Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1337347Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1337833Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1338233Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1339241Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1340508Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1340922Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:44.1341281Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:00:47.2503865Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:11.9995706Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:12.9839082Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.5165551Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.5178532Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.5191402Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.5208529Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.6384949Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.6385483Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.6386470Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@c^@5^@9^@b^@e^@b^@b^@3^@4^@0^@f^@f^@4^@e^@6^@6^@a^@6^@a^@7^@d^@7^@f^@8^@5^@4^@1^@f^@6^@7^@8^@8^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.6387162Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.6387464Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:17.6387759Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5702833Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5703272Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5706716Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5710539Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5710739Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5710924Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5711270Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5711701Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5711974Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5712211Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5712848Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5713187Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5713427Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5713690Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5713956Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@9^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5714273Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5714532Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.5714803Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.7860127Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.7860674Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.7860975Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.7861327Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:01:18.7925862Z   ^@Published root resources.pri: 1352200 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-30T23:01:18.9010956Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9011383Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9011685Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9012428Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9013177Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9013554Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9013983Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9014465Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9014786Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9015025Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9015257Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9015542Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9016162Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9016908Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9017343Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9017725Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9048051Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9048332Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9048504Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:01:18.9048703Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-30T23:01:26.3033645Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-30T23:01:26.3034729Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-30T23:01:26.3064476Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-30T23:01:26.3064750Z env:
verify	Locate installer compiler	2026-12-30T23:01:26.3064920Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-30T23:01:26.3065123Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-30T23:01:26.5988784Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.5989411Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.6018421Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.6018698Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.6018879Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.6019088Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.6019244Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.6019402Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:26.8982691Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:27.1524828Z Consolidated 203 managed assemblies into DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:27.1598804Z Microsoft.CSharp.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WinUI.dll, mscorlib.dll, netstandard.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WindowsBase.dll, WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:27.1620161Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.1617055Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=F5921EE1E3802135FA0AF938A7D54FC3B44E3D95
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.1759261Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.2883306Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.3152562Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.3433077Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.3710110Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.5109435Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.5111211Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.5112529Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.5114102Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.5115372Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.5116686Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.6202138Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.6202646Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.6204105Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7181941Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7183453Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7230451Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7231691Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7232924Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7234098Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7235261Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7236457Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7237616Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7239474Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7242262Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7243383Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7244591Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7246772Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7248955Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7250312Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7251767Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7253182Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7254560Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7255816Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7257526Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7258820Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7260115Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7261454Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7262657Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7263941Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7265251Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7266695Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7268062Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7269446Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:28.7270915Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0414500Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0433738Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0505261Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0516544Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0530004Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0530696Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0531127Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0531400Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0575209Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0576475Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0579612Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0580991Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0584579Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0585722Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0587641Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0588717Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0590033Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0591844Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0593462Z Parsing [Icons] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0594773Z Parsing [Icons] section, line 41
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0596117Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0597446Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0598832Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0600155Z Parsing [UninstallDelete] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0601493Z Parsing [Run] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0603109Z Parsing [Run] section, line 47
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0604501Z Parsing [Files] section, line 38
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0658122Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.0700782Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.1442560Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.1447275Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.1469444Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.1499163Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.1573231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.1785478Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.4971242Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.5414004Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.5419688Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:29.5864511Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.2912500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.4222888Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.5314449Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.6153463Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.6532542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.6569132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.6889866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.7767541Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.7830625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.7832869Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.7861536Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8226802Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8229022Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8231528Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8233505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8234834Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8236646Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8280778Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8746214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8747817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8754989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8766401Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.8783162Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.9469740Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.9477568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.9481689Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.9543656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.9843202Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:30.9871191Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.2038071Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.2471641Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.7937798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.8020386Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.8309086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.8705496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.8710035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9106487Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9330568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9624930Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9625911Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9635686Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9637804Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9639854Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9641853Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9644742Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9725507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:31.9925640Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0007919Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0009599Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0322465Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0324537Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0326861Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0335597Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0337282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0339839Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0342182Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0357131Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0359692Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0362189Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0365280Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0367962Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0370466Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0372388Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0374965Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0377194Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0379377Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0383917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0386152Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0387964Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0716617Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0718502Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0720232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0722102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0724413Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0726499Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0729106Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0731153Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0733207Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.0735513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1518055Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1520837Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1561615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1576986Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1683994Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1684828Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.1721625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.2471131Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.2473401Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.2474686Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.2503972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.3111946Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.3559879Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.4005205Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.4016849Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:32.4068399Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.0631674Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.0635192Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.0639652Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.1016752Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.1023921Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.1028253Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.1421086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.6484488Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.6485214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.6485843Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.6500506Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.6534084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7029467Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7030734Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7034131Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7113387Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7113950Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7513543Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7516814Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7857382Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7886425Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.7892489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.8230334Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.8231296Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9529300Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9530220Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9530890Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9532457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9534981Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9537159Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9539295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9982431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9984681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9986931Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9990034Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9992226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9995666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:33.9997872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0001200Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0003476Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0007234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0008838Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0012985Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0015003Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0018793Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0020939Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0024308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0026955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0032960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0035277Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0038263Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0040183Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0043922Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0045858Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0049491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0051602Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0055028Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0057247Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0060572Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0062994Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0066443Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0068696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0425735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.0428106Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1139928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1160124Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1168505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1498538Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1500678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1911342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1913396Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1925931Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1929814Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1933059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1941612Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1950387Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1953776Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1963566Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1966880Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1971756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1979224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1984275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1988969Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.1995968Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.2002431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.2005489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.2009235Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.2295547Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.2299303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.2303915Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8489193Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8490422Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8498629Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8503739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8508954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8513080Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8534076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:34.8536600Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0445062Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0449557Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0459583Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0461947Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0464366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0482240Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0506818Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0700774Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0774554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.0784410Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1068093Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1085927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1088966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1092908Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1098282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1106170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1511256Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1513199Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1533707Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.1536807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2521342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2522125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2525989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2528457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2531109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2910054Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2914062Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2945015Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2950070Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2957065Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2959432Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2973426Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2975742Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2981181Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.2984094Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3349287Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3350310Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3373187Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3399976Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3402250Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3404767Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3407176Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3415685Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3439996Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3442307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3448096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3450652Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3781834Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3782862Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3788760Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3791155Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3800391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3809570Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3818150Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3820391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3836585Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.3838791Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.4238007Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.5355965Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.5726859Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.5741893Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.5770010Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.5784796Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.5787313Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.6541282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.6552232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.6601554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7014374Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7024290Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7038954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7048624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7069931Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7453148Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7483432Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7543112Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7548285Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7960755Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7975403Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7982739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7987526Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.7997341Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.8014885Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.8379044Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.8418088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.8420223Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.8428802Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.9262351Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:35.9285449Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2420726Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2833980Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2839598Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2842466Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2854933Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2857355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2859786Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.2862157Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3327310Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3328321Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3333505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3336060Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3339083Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3344589Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3347010Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3350612Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3355566Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3358143Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3360604Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3370171Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3375705Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3377676Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3380455Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3382860Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3729186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3730243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3758670Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3761960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3766241Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3768778Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3790069Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3800052Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3802482Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3805674Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.3808205Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4657732Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4658877Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4660541Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4663459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4665823Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4668564Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4671044Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4688833Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4691082Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4693677Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.4696204Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.5095376Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.5096567Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.5099112Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.5112346Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6015535Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6439778Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6451836Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6460421Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6463226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6507750Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6510087Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6512505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6525239Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6527593Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6530022Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6532380Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6534888Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6950593Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6951745Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6954167Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6960734Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6962851Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6965911Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6968282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6971130Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6973475Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6975768Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6978131Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6980579Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6982975Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6986512Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.6988847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7360053Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7362081Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7364253Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7367366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7369422Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7372614Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7374693Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7378095Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7380151Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7383533Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7385563Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7388876Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7391012Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7394379Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7396467Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7399926Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7402231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7406592Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7408559Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7413615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7415744Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7419626Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7421873Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7425784Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7428045Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7432040Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7434303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7438316Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7440519Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7444591Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7446743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7450444Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7452595Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7456245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7458454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7462191Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7464362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7468223Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7470394Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7724627Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7725424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7728992Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7730835Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7734383Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7736503Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7739728Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7741727Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7745134Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7747199Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7750136Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7752864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7756184Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7758279Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7761613Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7763678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7766902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7768980Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7772243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7774301Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7777175Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7779204Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7782483Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7784520Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7787859Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7790293Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7791096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7791908Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7792754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7796137Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7798099Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7801462Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7803512Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7806763Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7808821Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7812108Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7814168Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7817938Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7818853Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7823514Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7825655Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7829757Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7832051Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7835751Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7837992Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7841782Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7843954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7847720Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7849928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7853615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7855748Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7859563Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7861895Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7865782Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7867971Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7871674Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.7874868Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8081349Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8083874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8085921Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8089096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8091108Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8094469Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8096489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8099826Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8101904Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8105232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8107284Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8110704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8112775Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8116134Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8118158Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8121625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8123667Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8127131Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8129135Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8132639Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8134717Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8138186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8140206Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8143468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8145539Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8148913Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8150952Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8154302Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8156336Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8159618Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8161654Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8165588Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8167631Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8170925Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8172993Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8176195Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8178226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8181495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8183537Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8187100Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8189217Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8388837Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8390507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8394038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8396189Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8399587Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8401484Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8404940Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8406969Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8410204Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8412281Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8415072Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8417165Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8473033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:36.8958346Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3280430Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3281147Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3281358Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3282361Z Warning: Line 109, Column 20: [Hint] Support function "FileCopy" has been renamed. Use "CopyFile" instead.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3284593Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3285686Z Successful compile (8.703 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3286458Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:37.3361503Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:38.4142904Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:42.4283770Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:42.4303184Z 2b0cc7ebb337f65c7efe80f2ebcd245ea2bd4965dac0b34adbbf7ab6f02cd4cd  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:01:42.4304130Z 24ba24b9d4ea4e79880d1a595a1071dfe481879adf3c249ddb8fb11f34e648f6  WinTP-portable-x64.zip
verify	Verify consolidated layout still launches	﻿2026-12-30T23:01:42.4648811Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4649268Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4649583Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4650294Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4651104Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'Consolidated layout smoke test timed out' }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4651574Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4651978Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4652428Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4652743Z ^[[36;1m  }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4652953Z ^[[36;1m  throw "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4653195Z ^[[36;1m}^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4685721Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4685994Z env:
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4686303Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.4686498Z ##[endgroup]
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.7737700Z Unhandled exception. System.IO.FileNotFoundException: Could not load file or assembly 'System.Runtime, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'. The system cannot find the file specified.
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.7740641Z File name: 'System.Runtime, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.9245734Z ^[[31;1mException: ^[[0mD:\a\_temp\24b9357f-b87c-4ee0-af90-7f609ede54ab.ps1:10^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.9246393Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.9247007Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.9247599Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.9248341Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mConsolidated layout failed to start (-532462766)^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:01:42.9649077Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-30T23:01:42.9770394Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9770677Z with:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9770860Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9771094Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9771321Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9771492Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9771648Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9771806Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9771974Z env:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9772119Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:42.9772309Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.1174174Z (node:4580) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.1174789Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.1275409Z With the provided path, there will be 22 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.1279232Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.1280573Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.3420821Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.4053194Z (node:4580) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.4356570Z Uploaded bytes 637882
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.4466859Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.4467943Z SHA256 digest of uploaded artifact zip is de564c31c4c139fb3068c12ff19143f0ceec658fc0b9d29376a6629b8b0a6f65
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.4469756Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.7845643Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18284403655
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.7846476Z Artifact WinTP-verification has been successfully uploaded! Final size is 637882 bytes. Artifact ID is 18284403655
verify	Retain test logs and synthetic screenshots	2026-12-30T23:01:43.7855006Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52857759675/artifacts/18284403655
verify	Post Run actions/checkout@v4	﻿2026-12-30T23:01:43.8107802Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-30T23:01:43.9365720Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-30T23:01:43.9575426Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-30T23:01:43.9618645Z Temporarily overriding HOME='D:\a\_temp\22d39e79-a006-47e7-afc7-65eb1068a126' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-30T23:01:43.9619319Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-30T23:01:43.9627421Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-30T23:01:43.9852357Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-30T23:01:44.0071760Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:01:44.3808028Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-30T23:01:44.4029137Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:01:44.7719864Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-30T23:01:44.7938971Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-30T23:01:45.1773811Z Cleaning up orphan processes
verify	Complete job	2026-12-30T23:01:45.1922617Z Terminate orphan process: pid (3792) (MSBuild)
verify	Complete job	2026-12-30T23:01:45.2096874Z Terminate orphan process: pid (772) (conhost)
verify	Complete job	2026-12-30T23:01:45.2223115Z Terminate orphan process: pid (2656) (VBCSCompiler)
verify	Complete job	2026-12-30T23:01:45.2384525Z Terminate orphan process: pid (5008) (conhost)
verify	Complete job	2026-12-30T23:01:45.2448303Z Terminate orphan process: pid (3996) (vctip)
verify	Complete job	2026-12-30T23:01:45.2536283Z Terminate orphan process: pid (1132) (mspdbsrv)
verify	Complete job	2026-12-30T23:01:45.2642563Z Terminate orphan process: pid (2936) (VBCSCompiler)
verify	Complete job	2026-12-30T23:01:45.2739303Z Terminate orphan process: pid (8044) (conhost)
verify	Complete job	2026-12-30T23:01:45.2834977Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
