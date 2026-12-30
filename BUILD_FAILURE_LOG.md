# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52859076131
7c1d87cbfb3546707071e0c60a9faafe8cb5a8ca
failure
verify	Set up job	﻿2026-12-30T23:07:54.0356183Z Current runner version: '2.338.2'
verify	Set up job	2026-12-30T23:07:54.0407971Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-30T23:07:54.0408789Z Hosted Compute Agent
verify	Set up job	2026-12-30T23:07:54.0409280Z Version: 20261207.648
verify	Set up job	2026-12-30T23:07:54.0409809Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-30T23:07:54.0410493Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-30T23:07:54.0411064Z Worker ID: {47481c65-6f07-4320-a293-f3963246b837}
verify	Set up job	2026-12-30T23:07:54.0411682Z Region: westus3
verify	Set up job	2026-12-30T23:07:54.0412125Z Cloud: Azure
verify	Set up job	2026-12-30T23:07:54.0412552Z ##[endgroup]
verify	Set up job	2026-12-30T23:07:54.0413754Z ##[group]Operating System
verify	Set up job	2026-12-30T23:07:54.0414351Z Microsoft Windows Server 2022
verify	Set up job	2026-12-30T23:07:54.0414886Z 10.0.20348
verify	Set up job	2026-12-30T23:07:54.0415322Z Datacenter
verify	Set up job	2026-12-30T23:07:54.0415754Z ##[endgroup]
verify	Set up job	2026-12-30T23:07:54.0416246Z ##[group]Runner Image
verify	Set up job	2026-12-30T23:07:54.0416730Z Image: windows-2022
verify	Set up job	2026-12-30T23:07:54.0417192Z Version: 20261213.394.1
verify	Set up job	2026-12-30T23:07:54.0418138Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-30T23:07:54.0419906Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-30T23:07:54.0420723Z ##[endgroup]
verify	Set up job	2026-12-30T23:07:54.0421692Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-30T23:07:54.0424380Z Contents: read
verify	Set up job	2026-12-30T23:07:54.0424914Z Metadata: read
verify	Set up job	2026-12-30T23:07:54.0425378Z ##[endgroup]
verify	Set up job	2026-12-30T23:07:54.0427324Z Secret source: Actions
verify	Set up job	2026-12-30T23:07:54.0428108Z Cache mode: write
verify	Set up job	2026-12-30T23:07:54.0428875Z Prepare workflow directory
verify	Set up job	2026-12-30T23:07:54.0806917Z Prepare all required actions
verify	Set up job	2026-12-30T23:07:54.0873885Z Getting action download info
verify	Set up job	2026-12-30T23:07:54.5588672Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-30T23:07:54.6908159Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-30T23:07:55.3790430Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-30T23:07:55.8224172Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-30T23:07:56.1472885Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-30T23:07:56.3639182Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3640639Z with:
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3641310Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3642113Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3648481Z   token: ***
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3649134Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3649800Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3650428Z   clean: true
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3651122Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3651908Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3652574Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3653237Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3653915Z   lfs: false
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3654533Z   submodules: false
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3655212Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3656015Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-30T23:07:56.3657056Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:07:56.5054671Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:07:56.5056980Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-30T23:07:56.5057915Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T23:07:56.5983804Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-30T23:07:56.9406830Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-30T23:07:56.9446029Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:07:56.9465417Z Temporarily overriding HOME='D:\a\_temp\2e646cf1-f77b-45cd-844e-10b778ba9d0a' before making global git config changes
verify	Run actions/checkout@v4	2026-12-30T23:07:56.9467025Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-30T23:07:56.9475708Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T23:07:57.0083237Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T23:07:57.0088577Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-30T23:07:57.0097083Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T23:07:57.0888520Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-30T23:07:57.0936483Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:07:57.1712304Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:07:57.1713176Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-30T23:07:57.1720967Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-30T23:07:57.1999191Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:07:57.1999966Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-30T23:07:57.2011425Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T23:07:57.2295654Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:07:58.6914148Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:07:58.7205507Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:07:59.1915282Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T23:07:59.2199663Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T23:07:59.6467744Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-30T23:07:59.6762099Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:07:59.6762920Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-30T23:07:59.6774592Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +7c1d87cbfb3546707071e0c60a9faafe8cb5a8ca:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8255484Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8256245Z  * [new ref]         7c1d87cbfb3546707071e0c60a9faafe8cb5a8ca -> origin/main
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8291302Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8291961Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8293989Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8304022Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-30T23:08:02.8788720Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-30T23:08:02.9073498Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-30T23:08:02.9082542Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T23:08:03.7401283Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-30T23:08:03.7470083Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-30T23:08:03.7659822Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:08:03.8083068Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-30T23:08:03.8350498Z 7c1d87cbfb3546707071e0c60a9faafe8cb5a8ca
verify	Run actions/checkout@v4	2026-12-30T23:08:03.8384356Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-30T23:08:03.8392760Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T23:08:03.8686854Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:08:04.3393567Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:08:04.3671297Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:08:04.3717265Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:08:04.4008177Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:08:04.8545003Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T23:08:04.8873567Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T23:08:05.3720996Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-30T23:08:05.4049384Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.4049735Z with:
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.4049938Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.4050171Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.4050353Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.5629362Z (node:7968) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.5630153Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:05.6536536Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:06.8297684Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:06.9677537Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-30T23:08:07.6993488Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-30T23:08:07.7865309Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:07.7865679Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:07.7865910Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:07.7866127Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:07.7866320Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:07.7866570Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:07.9310399Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:08:08.4303349Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-30T23:08:08.4605932Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.4606648Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.4607356Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.4608035Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.5039075Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.5039508Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.5039756Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:08.5040043Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6388225Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6390711Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6394132Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6396796Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6399028Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6401357Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6403793Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6406243Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6408676Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6410477Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6413386Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.6417177Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7066066Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7070903Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7135284Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7137551Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7140313Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7141765Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7143866Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7146438Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7148621Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7150802Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7156054Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7159168Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7161124Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7163055Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7164565Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7166974Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7168625Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7201869Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7203776Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7205346Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7207863Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7211210Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7267726Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7370903Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7422358Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.7424285Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.8344417Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.8884656Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.8895530Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.8899091Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9057314Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9059987Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9082457Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9197300Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9199982Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9202802Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9204931Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9382112Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9428205Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9430369Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9543251Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9838667Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9873377Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:30.9989038Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0072076Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0078160Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0178688Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0180721Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0192687Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0195670Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0197808Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0200087Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0202053Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0204268Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0206437Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0208791Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0211043Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0503366Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0505898Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0508177Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0510241Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0513992Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0516409Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:08:31.0518689Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-30T23:08:31.2749806Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-30T23:08:31.2750922Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-30T23:08:31.2751669Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-30T23:08:31.2752351Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-30T23:08:31.2752984Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-30T23:08:31.2793115Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-30T23:08:31.2793554Z env:
verify	Portable native regression checks	2026-12-30T23:08:31.2793789Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-30T23:08:31.2794085Z ##[endgroup]
verify	Portable native regression checks	2026-12-30T23:08:35.3920006Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-30T23:08:36.6355039Z 
verify	Portable native regression checks	2026-12-30T23:08:50.8299701Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-30T23:08:57.5198934Z   lz4.c
verify	Portable native regression checks	2026-12-30T23:09:03.7693085Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-30T23:09:03.9831482Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-30T23:09:04.0186818Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0187389Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0188099Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0188838Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0189914Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0230795Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0231157Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0231398Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.0231669Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.3911145Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:04.4130224Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:09.5441838Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:42.6063572Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 31.81 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:43.0561505Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:46.0160677Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.2928156Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.6527022Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.7053210Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.7520540Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8143187Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8153477Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8154172Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8154703Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8156461Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8158275Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8158854Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8159357Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8160880Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8162837Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8163512Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8164074Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8165434Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8167238Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8167816Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:47.8168323Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:09:51.8195195Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:16.4934280Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:17.7086454Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.6729978Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.6750880Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.6768035Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.6791238Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.8050158Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.8050856Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.8051642Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@a^@3^@6^@a^@b^@5^@b^@e^@a^@a^@5^@7^@4^@3^@d^@6^@8^@e^@1^@8^@2^@7^@f^@8^@d^@e^@9^@8^@b^@d^@d^@c^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.8052887Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.8054514Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:22.8055098Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8294248Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8294799Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8299065Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8303673Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8303952Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8304231Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8304652Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8305054Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8305375Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8305722Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8306167Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8306629Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8306998Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8307404Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8307832Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@9^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8308255Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8308634Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.8309055Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.9894584Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.9895252Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.9896851Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.9897301Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:10:23.9975190Z   ^@Published root resources.pri: 1352200 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-30T23:10:24.1425501Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1426050Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1426400Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1427289Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1428228Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1428697Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1429197Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1429784Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1430176Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1430456Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1430733Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1431073Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1431846Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1432779Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1433333Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1433804Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1473741Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1474087Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1474326Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:10:24.1474571Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-30T23:10:31.6251738Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-30T23:10:31.6253451Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-30T23:10:31.6293169Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-30T23:10:31.6293543Z env:
verify	Locate installer compiler	2026-12-30T23:10:31.6293755Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-30T23:10:31.6294015Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-30T23:10:31.9427714Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9428451Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9468269Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9468621Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9468832Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9469115Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9469330Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:31.9469536Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:32.2898387Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:32.6029264Z Consolidated 203 managed assemblies into DLLCodeFiles
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:32.6123376Z Microsoft.CSharp.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WinUI.dll, mscorlib.dll, netstandard.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WindowsBase.dll, WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:32.6159650Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.2564101Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=25061D0EED3086B2C471292F4D0A38FFC05E17DE
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.2735911Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.4102922Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.4555319Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.4924247Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.5234369Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.6762258Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.6765078Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.6767752Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.6769530Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.6771619Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.6775215Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.8237062Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.8239772Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.8242938Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9380498Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9383603Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9440411Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9442527Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9445717Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9447774Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9449455Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9451445Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9453708Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9456001Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9460628Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9462227Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9465041Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9466547Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9468579Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9470378Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9472333Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9474239Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9476011Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9477941Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9479810Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9481576Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9483415Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9485177Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9487236Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9489138Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9490989Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9492891Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9494731Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9496736Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:34.9498648Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3133326Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3159356Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3250015Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3270949Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3273496Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3278261Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3280488Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3282357Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3335822Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3337613Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3342121Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3343982Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3349073Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3350438Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3352439Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3354779Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3357316Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3359124Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3360887Z Parsing [Icons] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3362722Z Parsing [Icons] section, line 41
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3364595Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3366346Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3368193Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3370020Z Parsing [UninstallDelete] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3371780Z Parsing [Run] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3373633Z Parsing [Run] section, line 47
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3375451Z Parsing [Files] section, line 38
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3434066Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.3492498Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.4300001Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.4307542Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.4339466Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.4374360Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.4443022Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.4627252Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.8955554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.9544456Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:35.9551065Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:36.0128112Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:36.8664142Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.0346569Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.1815776Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.2900556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.3425655Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.3464961Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.3876951Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5061947Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5128881Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5130144Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5156814Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5787581Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5790763Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5794494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5796604Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5798183Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5800681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.5872416Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.6414132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.6415633Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.6425894Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.6438496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.6457589Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.7398577Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.7408477Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.7412696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.7495919Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.8023625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:37.8055206Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.1036426Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.1567309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.8786422Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.8876903Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.9270191Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.9839171Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:38.9848050Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.0387016Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.0698461Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1114025Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1115080Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1131903Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1134651Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1137586Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1140544Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1143651Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1272257Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1569856Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1661138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.1662081Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2108030Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2108909Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2112938Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2128724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2130495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2133689Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2137240Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2163864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2167049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2171174Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2174967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2178696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2182171Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2185001Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2190485Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2193115Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2194847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2199981Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2202835Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2204947Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2674293Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2675522Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2678088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2680643Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2683271Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2686235Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2688209Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2691664Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2695187Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.2698130Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.3765013Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.3767390Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.3817641Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.3833487Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.4012040Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.4013303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.4054652Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.5074450Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.5076640Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.5078047Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.5111771Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.6010491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.6623284Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.7250280Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.7263346Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:39.7317395Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.6220960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.6224474Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.6228658Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.6706301Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.6713498Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.6718164Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:40.7255660Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.4525404Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.4526721Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.4527670Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.4545224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.4581915Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5217115Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5218281Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5225205Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5334810Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5335757Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5857332Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.5861224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.6312007Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.6341042Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.6347062Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.6810766Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.6811643Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8554361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8555851Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8556978Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8558275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8560608Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8564020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.8565707Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9160243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9162047Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9164280Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9168806Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9170273Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9175030Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9176511Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9181198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9182697Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9187963Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9189154Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9194078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9195694Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9200920Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9202706Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9207578Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9209033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9214085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9215615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9220393Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9222059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9227080Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9228439Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9233339Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9234936Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9239728Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9241361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9246333Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9247696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9252606Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9254158Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9752317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:41.9755126Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.0754869Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.0778458Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.0786215Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1215034Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1216288Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1764042Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1765085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1786991Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1793015Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1796550Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1806309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1815363Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1819261Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1830208Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1833828Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1839375Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1847549Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1853274Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1858659Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1866647Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1873958Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1877407Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.1881926Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.2319098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.2323228Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:42.2331200Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0616490Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0619123Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0629159Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0635697Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0642098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0647195Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0674854Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.0678292Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3204359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3210591Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3221527Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3224032Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3226591Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3247321Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3275577Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3568235Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3647807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.3658371Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4062539Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4083365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4085224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4091370Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4096996Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4106076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4652800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4653798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4672343Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.4674403Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.5961210Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.5962430Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.5966620Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.5968711Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.5972284Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6506381Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6510710Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6543984Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6549290Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6557488Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6559630Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6575653Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6577131Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6584196Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.6587394Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7125269Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7126225Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7164955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7213012Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7216297Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7219613Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7222798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7237106Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7281856Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7285884Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7292954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7294760Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7763798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7764794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7773376Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7774724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7785519Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7795794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7805044Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7838990Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7842011Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.7843275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.8410295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:43.9872675Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.0369072Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.0386603Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.0429741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.0456720Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.0460550Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.1570932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.1584101Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.1637980Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2230522Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2242332Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2259823Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2269771Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2293735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2822708Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2857588Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2937011Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.2942043Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.3514307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.3530890Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.3543507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.3550741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.3568231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.3599562Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.4108251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.4151304Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.4159101Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.4169457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.5286233Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.5312588Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:44.9492482Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0069725Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0076861Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0079159Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0094602Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0096445Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0099884Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0103149Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0723230Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0725070Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0730681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0732805Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0736615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0742874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0745149Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0750469Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0755936Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0758160Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0761952Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0772927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0779023Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0781122Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0785001Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.0788601Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1293864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1294979Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1348831Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1350247Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1357465Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1359307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1384068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1394724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1397227Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1400497Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.1403563Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2512364Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2514154Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2515922Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2519932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2522132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2526058Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2528221Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2548417Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2549966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2554181Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.2555972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.3094357Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.3095652Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.3099489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.3122529Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4316578Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4882599Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4896354Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4905496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4907686Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4956796Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4959020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4963047Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4977932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4979362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4983380Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4985248Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.4989259Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5546322Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5547431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5550155Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5558580Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5559932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5564779Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5567029Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5572170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5575271Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5578655Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5581940Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5585468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5588781Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5594342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.5597730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6106620Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6108318Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6110294Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6115022Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6116840Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6121431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6123124Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6127830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6129468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6134109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6135846Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6140500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6142569Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6147327Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6148796Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6153457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6155126Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6159955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6161883Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6166477Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6168156Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6172947Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6174956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6179800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6181307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6186068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6187618Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6192666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6194732Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6199457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6200741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6205562Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6207182Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6211830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6213325Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6217969Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6219472Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6224262Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6225816Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6589528Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6590413Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6591179Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6591960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6596060Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6598029Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6602793Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6604299Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6609147Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6610872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6615146Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6616853Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6621584Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6624662Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6628644Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6630508Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6635141Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6636899Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6641499Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6643273Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6647523Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6649175Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6653677Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6655900Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6661224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6663192Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6665105Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6666453Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6667389Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6669161Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6672551Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6676685Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6678188Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6683193Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6684779Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6690079Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6691544Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6697045Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6698220Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6702595Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6704286Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6709908Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6711642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6716600Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6717962Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6722800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6724375Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6729583Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6730985Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6735810Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6737383Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6742129Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6743528Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6748469Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6749848Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6754619Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.6756084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7061713Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7063203Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7065290Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7070220Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7071597Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7076453Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7078440Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7083167Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7085140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7089831Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7091977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7096822Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7098407Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7103154Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7104863Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7109851Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7111448Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7116368Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7117929Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7122695Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7124609Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7129685Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7131551Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7136251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7138990Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7143272Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7144937Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7149824Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7151183Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7156030Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7158354Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7162808Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7164522Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7169368Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7170725Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7175464Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7176847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7181340Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7183164Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7188710Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7190095Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7473949Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7475165Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7479128Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7481086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7485285Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7486929Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7491504Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7493370Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7497693Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7499853Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7503514Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7505572Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.7509253Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:45.8235398Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.4948316Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.4949377Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.4949633Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.4953337Z Warning: Line 109, Column 20: [Hint] Support function "FileCopy" has been renamed. Use "CopyFile" instead.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.4954979Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.5011588Z Successful compile (11.656 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.5013063Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:46.5078681Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:47.8240487Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:52.1887507Z consolidated folder: DLLCodeFiles
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:52.4197796Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:52.4219754Z 20a5296bb76a14fb30205261fefe8e452bb74dfc7ae14383029823930cb003ff  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:10:52.4220954Z 5e734e51b0f4021414ed4c9d2d87e140bbfee67da9d3bedde3bd8402f208bb17  WinTP-portable-x64.zip
verify	Verify consolidated layout still launches	﻿2026-12-30T23:10:52.4650315Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4650989Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4651398Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4652280Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4653259Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'Consolidated layout smoke test timed out' }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4653805Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4654327Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4654913Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4655360Z ^[[36;1m  }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4655662Z ^[[36;1m  throw "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4655996Z ^[[36;1m}^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4692643Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4692996Z env:
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4693222Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.4693487Z ##[endgroup]
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.8456991Z Unhandled exception. System.IO.FileNotFoundException: Could not load file or assembly 'System.Runtime, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'. The system cannot find the file specified.
verify	Verify consolidated layout still launches	2026-12-30T23:10:52.8460843Z File name: 'System.Runtime, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a'
verify	Verify consolidated layout still launches	2026-12-30T23:10:53.0131229Z ^[[31;1mException: ^[[0mD:\a\_temp\2162a62d-cf66-4f46-a314-96cf730dd063.ps1:10^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:53.0132031Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:53.0132863Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:53.0133713Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:53.0134405Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mConsolidated layout failed to start (-532462766)^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:10:53.0612935Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-30T23:10:53.0762373Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0762793Z with:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0762991Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0763297Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0763574Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0763787Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0763992Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0764189Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0764400Z env:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0764586Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.0764827Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.2629671Z (node:3632) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.2630370Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.2782271Z With the provided path, there will be 22 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.2788273Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.2789984Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.6170331Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:53.6867959Z (node:3632) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.2548177Z Uploaded bytes 636146
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.3141450Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.3143152Z SHA256 digest of uploaded artifact zip is 36078918122db497886658c691c4ae70baf0f722ad25d0513fff26af55792749
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.3145647Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.6681859Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18285017602
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.6682926Z Artifact WinTP-verification has been successfully uploaded! Final size is 636146 bytes. Artifact ID is 18285017602
verify	Retain test logs and synthetic screenshots	2026-12-30T23:10:54.6692051Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52859076131/artifacts/18285017602
verify	Post Run actions/checkout@v4	﻿2026-12-30T23:10:54.7016302Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.8816181Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.9081717Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.9147496Z Temporarily overriding HOME='D:\a\_temp\bd9bdd7d-4f2a-4266-a356-0bac98b10a1f' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.9148838Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.9160069Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.9472248Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-30T23:10:54.9761198Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:10:55.4393384Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-30T23:10:55.4684936Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:10:55.9572117Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-30T23:10:55.9863481Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-30T23:10:56.5057331Z Cleaning up orphan processes
verify	Complete job	2026-12-30T23:10:56.5271751Z Terminate orphan process: pid (6296) (MSBuild)
verify	Complete job	2026-12-30T23:10:56.5511404Z Terminate orphan process: pid (1260) (VBCSCompiler)
verify	Complete job	2026-12-30T23:10:56.5702716Z Terminate orphan process: pid (1096) (conhost)
verify	Complete job	2026-12-30T23:10:56.5811670Z Terminate orphan process: pid (5292) (vctip)
verify	Complete job	2026-12-30T23:10:56.5911819Z Terminate orphan process: pid (3576) (mspdbsrv)
verify	Complete job	2026-12-30T23:10:56.6052356Z Terminate orphan process: pid (5896) (VBCSCompiler)
verify	Complete job	2026-12-30T23:10:56.6240753Z Terminate orphan process: pid (3688) (conhost)
verify	Complete job	2026-12-30T23:10:56.6379323Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
