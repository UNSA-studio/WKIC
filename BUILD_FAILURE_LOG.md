# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52858452002
03575bc3b25dbea5752c865a0e2524b6f3a859e4
failure
verify	Set up job	﻿2026-12-30T23:03:48.8982274Z Current runner version: '2.338.2'
verify	Set up job	2026-12-30T23:03:48.9034309Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-30T23:03:48.9035285Z Hosted Compute Agent
verify	Set up job	2026-12-30T23:03:48.9035895Z Version: 20261207.648
verify	Set up job	2026-12-30T23:03:48.9036534Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-30T23:03:48.9037320Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-30T23:03:48.9038061Z Worker ID: {8dfb5727-9b4a-40b5-b08b-69fc8d3f4386}
verify	Set up job	2026-12-30T23:03:48.9038809Z Region: westus
verify	Set up job	2026-12-30T23:03:48.9039388Z Cloud: Azure
verify	Set up job	2026-12-30T23:03:48.9039918Z ##[endgroup]
verify	Set up job	2026-12-30T23:03:48.9041298Z ##[group]Operating System
verify	Set up job	2026-12-30T23:03:48.9042020Z Microsoft Windows Server 2022
verify	Set up job	2026-12-30T23:03:48.9042706Z 10.0.20348
verify	Set up job	2026-12-30T23:03:48.9043327Z Datacenter
verify	Set up job	2026-12-30T23:03:48.9043845Z ##[endgroup]
verify	Set up job	2026-12-30T23:03:48.9044390Z ##[group]Runner Image
verify	Set up job	2026-12-30T23:03:48.9044989Z Image: windows-2022
verify	Set up job	2026-12-30T23:03:48.9045556Z Version: 20261213.394.1
verify	Set up job	2026-12-30T23:03:48.9046826Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-30T23:03:48.9049006Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-30T23:03:48.9050114Z ##[endgroup]
verify	Set up job	2026-12-30T23:03:48.9051302Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-30T23:03:48.9053919Z Contents: read
verify	Set up job	2026-12-30T23:03:48.9054573Z Metadata: read
verify	Set up job	2026-12-30T23:03:48.9055144Z ##[endgroup]
verify	Set up job	2026-12-30T23:03:48.9057382Z Secret source: Actions
verify	Set up job	2026-12-30T23:03:48.9058366Z Cache mode: write
verify	Set up job	2026-12-30T23:03:48.9059209Z Prepare workflow directory
verify	Set up job	2026-12-30T23:03:48.9471689Z Prepare all required actions
verify	Set up job	2026-12-30T23:03:48.9566648Z Getting action download info
verify	Set up job	2026-12-30T23:03:49.5217393Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-30T23:03:49.6517916Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-30T23:03:50.0592546Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-30T23:03:50.3186973Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-30T23:03:50.6939865Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-30T23:03:50.9000393Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9001968Z with:
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9002780Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9003761Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9011726Z   token: ***
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9012526Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9013308Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9014066Z   clean: true
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9014888Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9015847Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9016628Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9017428Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9018251Z   lfs: false
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9019044Z   submodules: false
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9019861Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9020822Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-30T23:03:50.9022016Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:51.0682075Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:03:51.0684759Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-30T23:03:51.0685946Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T23:03:51.1780631Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5047453Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5094479Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5115795Z Temporarily overriding HOME='D:\a\_temp\e70b182a-d3aa-4589-aa3f-88e0603be936' before making global git config changes
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5118375Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5127496Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5805320Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5808383Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-30T23:03:51.5813794Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T23:03:51.6576910Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-30T23:03:51.6619109Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7262289Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7264146Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7271570Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7576775Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7578420Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7589795Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T23:03:51.7917724Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:03:53.2510832Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:03:53.2837306Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:03:53.8342022Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T23:03:53.8655370Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T23:03:54.3851670Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-30T23:03:54.4163989Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:54.4164893Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-30T23:03:54.4179922Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +03575bc3b25dbea5752c865a0e2524b6f3a859e4:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3287956Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3288811Z  * [new ref]         03575bc3b25dbea5752c865a0e2524b6f3a859e4 -> origin/main
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3320700Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3321655Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3323921Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3338203Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-30T23:03:57.3804250Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-30T23:03:57.4129192Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-30T23:03:57.4139167Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T23:03:58.1753564Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-30T23:03:58.1812935Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-30T23:03:58.1999334Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:03:58.2411459Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-30T23:03:58.2683532Z 03575bc3b25dbea5752c865a0e2524b6f3a859e4
verify	Run actions/checkout@v4	2026-12-30T23:03:58.2716109Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-30T23:03:58.2724543Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T23:03:58.3023201Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:03:58.8118800Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:03:58.8385581Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:03:58.8421400Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:03:58.8740872Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:03:59.3900606Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T23:03:59.4202439Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T23:03:59.9208443Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-30T23:03:59.9594933Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-30T23:03:59.9595323Z with:
verify	Run actions/setup-dotnet@v4	2026-12-30T23:03:59.9595542Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-30T23:03:59.9595801Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-30T23:03:59.9596009Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-30T23:04:00.1339097Z (node:6916) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-30T23:04:00.1340144Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-30T23:04:00.2684779Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-30T23:04:01.8847079Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-30T23:04:02.0749114Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-30T23:04:03.2320927Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-30T23:04:03.3328578Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:03.3328943Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:03.3329169Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:03.3329405Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:03.3329620Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:03.3329890Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:03.4824799Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:04:04.0053837Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-30T23:04:04.0387466Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0388209Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0388952Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0389668Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0821888Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0822451Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0822757Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:04.0823138Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9107049Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9112665Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9116975Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9120211Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9122773Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9125880Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9129563Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9134393Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9137269Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9140465Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9143858Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9147259Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9823882Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9833421Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9900874Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9905267Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9907053Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9910196Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9913028Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9915981Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9919497Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9924422Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9927360Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9929746Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9932388Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9941202Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9942040Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9942875Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9943728Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9987067Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9990297Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9992582Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9994834Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:24.9996933Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.0051282Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.0140282Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.0199420Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.0202051Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1032218Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1751627Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1772317Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1773433Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1938577Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1940659Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.1967752Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2138996Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2143288Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2147277Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2148142Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2401605Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2451889Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2453323Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2562131Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.2989598Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3028907Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3270715Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3360451Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3367572Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3478483Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3480814Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3496174Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3499106Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3501801Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3504210Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3506345Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3509062Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3511855Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3514655Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3517046Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3849442Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3852179Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3857483Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3858950Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3860823Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3864587Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:04:25.3867181Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-30T23:04:25.5387143Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-30T23:04:25.5388689Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-30T23:04:25.5389703Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-30T23:04:25.5390613Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-30T23:04:25.5391511Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-30T23:04:25.5432485Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-30T23:04:25.5432857Z env:
verify	Portable native regression checks	2026-12-30T23:04:25.5433055Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-30T23:04:25.5433321Z ##[endgroup]
verify	Portable native regression checks	2026-12-30T23:04:29.3363298Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-30T23:04:30.4975671Z 
verify	Portable native regression checks	2026-12-30T23:04:34.6412109Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-30T23:04:39.8531503Z   lz4.c
verify	Portable native regression checks	2026-12-30T23:04:45.7710005Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-30T23:04:45.9747918Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-30T23:04:46.0096852Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0097434Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0098268Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0099118Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0100391Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0142315Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0142670Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0142874Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.0143127Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.4326999Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:46.4609014Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:04:51.2166901Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:21.9088303Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 29.52 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:22.3665537Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:25.3631317Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:26.7278310Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.0749441Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.1319169Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.1803604Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2430673Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2442084Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2442743Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2443261Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2445030Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2446945Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2447561Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2448078Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2449710Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2451771Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2452470Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2453039Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2454525Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2456449Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2457076Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:27.2457581Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:31.2705344Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:54.3367490Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:55.5810666Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:59.9234795Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:59.9255829Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:59.9273867Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:05:59.9297074Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:00.0531389Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:00.0532261Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:00.0534316Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@a^@0^@8^@e^@9^@0^@e^@8^@5^@f^@1^@8^@4^@8^@b^@9^@a^@1^@b^@5^@5^@4^@c^@a^@c^@d^@7^@8^@b^@4^@b^@c^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:00.0535300Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:00.0536902Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:00.0538532Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2225018Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2225798Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2234397Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2240097Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2240460Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2240781Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2241289Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2241785Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2242219Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2242586Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2243026Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2243479Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2243834Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2244195Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2244564Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@9^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2244935Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2247192Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.2247847Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.4017520Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.4018527Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.4019945Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.4020735Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:06:01.4101950Z   ^@Published root resources.pri: 1352200 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-30T23:06:01.5567875Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5568672Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5569238Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5570393Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5571885Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5572676Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5573542Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5574585Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5575140Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5575436Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5575746Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5576134Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5577027Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5578570Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5579383Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5579927Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5631255Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5631626Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5631840Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:06:01.5632100Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-30T23:06:09.2346591Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-30T23:06:09.2348596Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-30T23:06:09.2391516Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-30T23:06:09.2391925Z env:
verify	Locate installer compiler	2026-12-30T23:06:09.2392144Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-30T23:06:09.2392446Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-30T23:06:09.6156143Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6156999Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6198097Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6198492Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6198701Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6198986Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6199194Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:09.6199408Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:10.0113992Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:10.3423113Z Consolidated 203 managed assemblies into DLLCodeFiles
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:10.3522160Z Microsoft.CSharp.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WinUI.dll, mscorlib.dll, netstandard.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WindowsBase.dll, WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:10.3552629Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.5776083Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=23E1C3ECF1ED5DC17641D835C379B5D4B7BAF9E6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.5955225Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.7292211Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.7733545Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.8071880Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.8456029Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.9820923Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.9823574Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.9826135Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.9828588Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.9830996Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:11.9833815Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.1009102Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.1012204Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.1015238Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.1969280Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.1973383Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2031966Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2034248Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2036980Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2039665Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2042205Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2044726Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2047238Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2049721Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2054717Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2057774Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2060125Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2063290Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2067956Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2071169Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2073927Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2076409Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2079119Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2081673Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2084084Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2086571Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2089030Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2091304Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2093683Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2095963Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2098444Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2100786Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2103407Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2107263Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.2109390Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5291374Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5321787Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5418900Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5433505Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5436148Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5438283Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5442914Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5445134Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5495202Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5497541Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5502254Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5504779Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5510808Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5512077Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5514735Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5516659Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5519946Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5522437Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5524904Z Parsing [Icons] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5527208Z Parsing [Icons] section, line 41
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5529653Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5531953Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5534246Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5536596Z Parsing [UninstallDelete] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5539034Z Parsing [Run] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5541475Z Parsing [Run] section, line 47
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5543812Z Parsing [Files] section, line 38
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5608192Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.5668206Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.6411144Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.6419841Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.6450090Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.6485461Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.6561406Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:12.6788625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:13.1472068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:13.2080718Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:13.2086919Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:13.2698634Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.1886291Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.3845110Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.5347124Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.6460710Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.7001675Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.7044723Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.7484956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.8682530Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.8752487Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.8753934Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.8787234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9293450Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9296419Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9298649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9300442Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9303350Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9305039Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9353427Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9935048Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9936700Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9945564Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9959657Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:14.9979295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.0915425Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.0924959Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.0930002Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.1007485Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.1416102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.1449525Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.4334871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:15.4861390Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.2166976Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.2263264Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.2660578Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.3192271Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.3198855Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.3734909Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4045755Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4452476Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4454008Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4465777Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4468026Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4470641Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4474505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4477917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4557885Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4843817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4939726Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.4942187Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5380574Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5382276Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5386057Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5396740Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5398333Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5401739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5405030Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5422493Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5426004Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5429102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5433991Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5437649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5441270Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5443064Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5447102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5448882Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5452565Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5458624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5461870Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5463948Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5931928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5934557Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5936455Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5938377Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5941110Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5943652Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5947284Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5952803Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5956075Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.5958629Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7010641Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7014915Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7061779Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7079456Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7242383Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7243468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.7287319Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.8302126Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.8305994Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.8306849Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.8340471Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.9180133Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:16.9789104Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.0379821Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.0393900Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.0450897Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.9410322Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.9414518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.9419043Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.9910106Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.9918067Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:17.9923209Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.0457064Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.7321209Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.7322140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.7322922Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.7344002Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.7402218Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8052554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8054185Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8058173Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8124431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8125335Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8667122Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.8671416Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.9119871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.9153871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.9160632Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.9623867Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:18.9624872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1360494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1361585Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1362396Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1363830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1367502Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1369390Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1372916Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1983093Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1985685Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1989295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1993219Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.1995350Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2000153Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2002199Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2007317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2009152Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2014503Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2016177Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2021402Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2024278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2029376Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2032693Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2037703Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2039777Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2045730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2047970Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2053581Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2055599Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2061465Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2063608Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2069303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2071513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2076837Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2079681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2084369Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2087138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2091984Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2094747Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2594207Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.2597459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.3561054Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.3588376Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.3597394Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4031352Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4033049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4578786Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4580864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4596704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4601702Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4605690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4615757Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4626044Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4630311Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4641393Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4645596Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4651358Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4659963Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4665955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4671690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4680058Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4688245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4692114Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.4696851Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.5091347Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.5097298Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:19.5104243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3410500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3412195Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3420254Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3425366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3430366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3434822Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3454489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.3457474Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6037866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6044587Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6056014Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6058481Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6062003Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6082341Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6112833Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6394989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6481241Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6493033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6893248Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6915920Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6919419Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6924107Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6930227Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.6939790Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.7488218Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.7490109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.7510081Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.7514471Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.8863032Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.8864268Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.8868937Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.8871491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.8875230Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9400866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9407753Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9460983Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9468924Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9479783Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9482953Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9506108Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9509275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9517850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:20.9521897Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0044629Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0046764Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0075832Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0107206Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0109642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0113459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0115996Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0126300Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0154730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0157310Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0164940Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0168573Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0634118Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0636023Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0647457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0650910Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0664865Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0676109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0686177Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0688894Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0708870Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.0711670Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.1267205Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.2839603Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.3342343Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.3361678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.3394804Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.3412020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.3415122Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.4450521Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.4464137Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.4522219Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5088403Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5099640Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5116731Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5128223Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5152940Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5676428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5714329Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5783261Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.5789283Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6360582Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6377946Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6386183Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6392014Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6404204Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6425343Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6931114Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6979359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6980882Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.6991839Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.8123121Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:21.8150067Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2390454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2956191Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2963990Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2966621Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2981495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2984091Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2987840Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.2991877Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3616810Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3617983Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3625799Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3628879Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3631998Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3641139Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3644255Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3649720Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3657612Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3661063Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3664207Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3679972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3688682Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3691307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3694985Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.3698647Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4183378Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4185558Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4219584Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4221820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4228844Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4231945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4257418Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4269142Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4271966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4275783Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.4278330Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5435275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5436524Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5440133Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5443222Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5446536Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5450172Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5453353Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5483195Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5485340Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5489319Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.5492570Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.6033581Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.6034783Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.6038490Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.6060142Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7274145Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7877345Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7891404Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7901409Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7903686Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7955243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7958924Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7961725Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7977153Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7979412Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7983226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7985896Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.7989674Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8557965Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8558976Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8563138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8573135Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8576343Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8580706Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8583945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8588046Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8591347Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8594615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8597862Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8601278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8604495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8609888Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.8613287Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLLCodeFiles\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9123527Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9127056Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9129816Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9135129Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9137886Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9142696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9145396Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9150887Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9153550Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9158896Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9161607Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9166686Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9169355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9174466Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9177138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9182208Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9185327Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9190107Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9192912Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9197903Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9200567Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9205845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9208312Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9213585Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9216278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9221480Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9223997Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9229278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9231847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9237068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9239505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9244621Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9247226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9252004Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9263831Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9277500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9279678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9281874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9283446Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9627274Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9628332Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9633491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9635945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9640983Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9642816Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9647902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9650023Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9654820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9656799Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9662234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9664031Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9669043Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9671074Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9675848Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9677961Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9682666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9684682Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9689492Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9691527Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9695847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9697707Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9702469Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9704418Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9709320Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9711638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9712823Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9714298Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9715425Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9719405Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9721335Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9726692Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9728741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9733429Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9735456Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9740239Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9742262Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9747596Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9748763Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9753942Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9757054Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9762257Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9765154Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9769824Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9772627Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9777495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9779753Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9785050Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9787351Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9792372Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9795120Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9799910Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9802486Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9807508Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9810228Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9815007Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:22.9816905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0103411Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0106972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0108724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0113609Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0115599Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0120543Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0122645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0127409Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0129231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0134186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0136065Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0141013Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0143053Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0147944Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0149743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0154889Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0156901Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0161830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0163704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0168702Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0170900Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0175721Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0177899Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0182772Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0184920Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0189865Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0192854Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0197691Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0199720Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0204506Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0206323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0211424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0214866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0219004Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0221450Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0226062Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0229342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0233481Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0235336Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0240280Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0242183Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0518764Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0519877Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0524635Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0527200Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0531219Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0533518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0538345Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0540333Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0545147Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0547329Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0551477Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0553439Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.0557666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.1287504Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6673492Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6674306Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6674723Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6675593Z Warning: Line 109, Column 20: [Hint] Support function "FileCopy" has been renamed. Use "CopyFile" instead.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6678920Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6679676Z Successful compile (11.578 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6680715Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:23.6743381Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:24.8923204Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5005445Z Exception: D:\a\WKIC\WKIC\packaging\Package.ps1:54
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5006201Z Line |
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5007234Z   54 |  … (!$archive.GetEntry($rel)) { throw "Missing portable content: $rel" }
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5008179Z      |                                 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5009077Z      | Missing portable content: DLL Code files/System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5009628Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5009638Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5363444Z ^[[31;1mException: ^[[0mD:\a\WKIC\WKIC\packaging\Package.ps1:9^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5364455Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5365291Z ^[[31;1m^[[0m^[[36;1m^[[36;1m   9 | ^[[0m trap { $_ | Out-String | Tee-Object -FilePath $log -Append; ^[[36;1mthrow^[[0m }^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5366346Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m                                                             ~~~~~^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5367221Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mScriptHalted^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:06:29.5658169Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-30T23:06:29.5848340Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5848763Z with:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5848998Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5849341Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5849700Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5849984Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5850240Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5850495Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5850768Z env:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5850991Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.5851301Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.7741911Z (node:6168) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.7743248Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.7916634Z With the provided path, there will be 22 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.7923564Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:29.7925776Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:30.1820871Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:30.2641843Z (node:6168) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:30.8938209Z Uploaded bytes 636021
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:30.9675806Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:30.9677330Z SHA256 digest of uploaded artifact zip is 9f1c7af66ab7c57fbb7108fdde8ddb79098c1e2f61b14454433f6cafe223f3ed
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:30.9679789Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:31.3559600Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18284494089
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:31.3562105Z Artifact WinTP-verification has been successfully uploaded! Final size is 636021 bytes. Artifact ID is 18284494089
verify	Retain test logs and synthetic screenshots	2026-12-30T23:06:31.3574671Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52858452002/artifacts/18284494089
verify	Post Run actions/checkout@v4	﻿2026-12-30T23:06:31.3916550Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.5875764Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.6218022Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.6291818Z Temporarily overriding HOME='D:\a\_temp\3868ffad-ca23-4313-9908-da54497d6655' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.6293487Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.6305521Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.6647558Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-30T23:06:31.6945413Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:06:32.1663102Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-30T23:06:32.1961714Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:06:32.7007404Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-30T23:06:32.7305106Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-30T23:06:33.2343238Z Cleaning up orphan processes
verify	Complete job	2026-12-30T23:06:33.2519639Z Terminate orphan process: pid (8036) (MSBuild)
verify	Complete job	2026-12-30T23:06:33.2697316Z Terminate orphan process: pid (368) (conhost)
verify	Complete job	2026-12-30T23:06:33.2805944Z Terminate orphan process: pid (6544) (VBCSCompiler)
verify	Complete job	2026-12-30T23:06:33.3011579Z Terminate orphan process: pid (6444) (conhost)
verify	Complete job	2026-12-30T23:06:33.3083134Z Terminate orphan process: pid (4744) (vctip)
verify	Complete job	2026-12-30T23:06:33.3198734Z Terminate orphan process: pid (1252) (mspdbsrv)
verify	Complete job	2026-12-30T23:06:33.3333565Z Terminate orphan process: pid (1348) (VBCSCompiler)
verify	Complete job	2026-12-30T23:06:33.3516396Z Terminate orphan process: pid (3708) (conhost)
verify	Complete job	2026-12-30T23:06:33.3642284Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
