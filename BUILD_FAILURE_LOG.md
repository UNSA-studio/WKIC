# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52910108802
d1bce225d12929c23c8b8832a458a9f9b9a048ee
failure
verify	Set up job	﻿2026-12-31T05:39:55.6915578Z Current runner version: '2.338.2'
verify	Set up job	2026-12-31T05:39:55.6956798Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-31T05:39:55.6957517Z Hosted Compute Agent
verify	Set up job	2026-12-31T05:39:55.6958001Z Version: 20261207.648
verify	Set up job	2026-12-31T05:39:55.6958489Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-31T05:39:55.6959055Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-31T05:39:55.6959575Z Worker ID: {c398e5c2-47f6-43d2-a2b2-a9879a1deb90}
verify	Set up job	2026-12-31T05:39:55.6960117Z Region: westus3
verify	Set up job	2026-12-31T05:39:55.6960517Z Cloud: Azure
verify	Set up job	2026-12-31T05:39:55.6960923Z ##[endgroup]
verify	Set up job	2026-12-31T05:39:55.6961850Z ##[group]Operating System
verify	Set up job	2026-12-31T05:39:55.6962326Z Microsoft Windows Server 2022
verify	Set up job	2026-12-31T05:39:55.6962797Z 10.0.20348
verify	Set up job	2026-12-31T05:39:55.6963201Z Datacenter
verify	Set up job	2026-12-31T05:39:55.6963635Z ##[endgroup]
verify	Set up job	2026-12-31T05:39:55.6964030Z ##[group]Runner Image
verify	Set up job	2026-12-31T05:39:55.6964500Z Image: windows-2022
verify	Set up job	2026-12-31T05:39:55.6964951Z Version: 20261213.394.1
verify	Set up job	2026-12-31T05:39:55.6965797Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-31T05:39:55.6967363Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-31T05:39:55.6968082Z ##[endgroup]
verify	Set up job	2026-12-31T05:39:55.6968967Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-31T05:39:55.6971295Z Contents: read
verify	Set up job	2026-12-31T05:39:55.6971745Z Metadata: read
verify	Set up job	2026-12-31T05:39:55.6972145Z ##[endgroup]
verify	Set up job	2026-12-31T05:39:55.6973909Z Secret source: Actions
verify	Set up job	2026-12-31T05:39:55.6974618Z Cache mode: write
verify	Set up job	2026-12-31T05:39:55.6975276Z Prepare workflow directory
verify	Set up job	2026-12-31T05:39:55.7232802Z Prepare all required actions
verify	Set up job	2026-12-31T05:39:55.7292843Z Getting action download info
verify	Set up job	2026-12-31T05:39:56.2348251Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-31T05:39:56.3369515Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-31T05:39:57.0130669Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-31T05:39:57.4323267Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-31T05:39:57.7313311Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-31T05:39:57.9335868Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9337464Z with:
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9338114Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9338984Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9344355Z   token: ***
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9344969Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9345610Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9346241Z   clean: true
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9346894Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9347625Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9348276Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9348917Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9349593Z   lfs: false
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9350231Z   submodules: false
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9350869Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9351600Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-31T05:39:57.9352579Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:39:58.0615436Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:39:58.0617428Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-31T05:39:58.0618243Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T05:39:58.1441830Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-31T05:39:58.4967750Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5002773Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5018412Z Temporarily overriding HOME='D:\a\_temp\8042b133-96fb-4563-9bfd-084528f287b2' before making global git config changes
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5020282Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5027727Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5603228Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5608479Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-31T05:39:58.5616546Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T05:39:58.6334748Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-31T05:39:58.6366348Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:39:58.6986934Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:39:58.6988294Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-31T05:39:58.6994148Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-31T05:39:58.7234600Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:39:58.7235729Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-31T05:39:58.7244232Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T05:39:58.7492167Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:40:00.2737202Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:40:00.2995876Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:40:00.7637162Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T05:40:00.7886513Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T05:40:01.2503498Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-31T05:40:01.2794104Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:40:01.2794813Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-31T05:40:01.2809968Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +d1bce225d12929c23c8b8832a458a9f9b9a048ee:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T05:40:04.7608184Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:40:04.7610008Z  * [new ref]         d1bce225d12929c23c8b8832a458a9f9b9a048ee -> origin/main
verify	Run actions/checkout@v4	2026-12-31T05:40:04.7639558Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:40:04.7640314Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-31T05:40:04.7641761Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:40:04.7651894Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-31T05:40:04.8066598Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-31T05:40:04.8319467Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-31T05:40:04.8327491Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T05:40:05.6624475Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-31T05:40:05.6686489Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-31T05:40:05.6880376Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:40:05.7244410Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-31T05:40:05.7464141Z d1bce225d12929c23c8b8832a458a9f9b9a048ee
verify	Run actions/checkout@v4	2026-12-31T05:40:05.7494094Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-31T05:40:05.7501939Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T05:40:05.7749898Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:40:06.2079705Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:40:06.2297229Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:40:06.2330050Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:40:06.2579472Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:40:06.6502615Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T05:40:06.6754761Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T05:40:07.1214629Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-31T05:40:07.1532172Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.1532555Z with:
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.1532804Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.1533093Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.1533334Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.2906668Z (node:6788) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.2907486Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:07.3666842Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:08.5999764Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:08.7147894Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-31T05:40:09.4631111Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-31T05:40:09.5401015Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:09.5401460Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:09.5401825Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:09.5402115Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:09.5402407Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:09.5402752Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:09.6612617Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:40:10.1770073Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-31T05:40:10.2052589Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2053211Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2053772Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2054286Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2483286Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2483692Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2483948Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:10.2484213Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3272612Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3274263Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3276189Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3278385Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3280735Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3283883Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3285831Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3287904Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3289644Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3292210Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3294502Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3296502Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3970379Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.3976853Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4046209Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4048687Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4050616Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4051917Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4053646Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4055586Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4057483Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4059137Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4063317Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4065590Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4066569Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4067992Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4068927Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4070135Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4071506Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4103187Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4104353Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4105604Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4106565Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4108718Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4166582Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4267261Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4326884Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.4328445Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.5265895Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.5840862Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.5856202Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.5857345Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6031666Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6033477Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6053724Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6156685Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6159065Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6161133Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6164727Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6305555Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6351123Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6352757Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6468326Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6882165Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.6925551Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7109698Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7235950Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7241906Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7335760Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7336626Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7349875Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7353346Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7354941Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7357735Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7359249Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7360868Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7363066Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7364743Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7366984Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7715238Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7717405Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7720316Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7723226Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7724906Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7726618Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:40:32.7729984Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-31T05:40:32.8959282Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-31T05:40:32.8960416Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-31T05:40:32.8961126Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-31T05:40:32.8961737Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-31T05:40:32.8962375Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-31T05:40:32.8994961Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-31T05:40:32.8995351Z env:
verify	Portable native regression checks	2026-12-31T05:40:32.8995628Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-31T05:40:32.8995939Z ##[endgroup]
verify	Portable native regression checks	2026-12-31T05:40:37.1826344Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-31T05:40:38.4782682Z 
verify	Portable native regression checks	2026-12-31T05:40:44.2546368Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-31T05:40:49.7416451Z   lz4.c
verify	Portable native regression checks	2026-12-31T05:40:55.9763408Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-31T05:40:56.1837419Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-31T05:40:56.2157109Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2157783Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2158401Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2159093Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2160005Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2189977Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2190363Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2190615Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.2190881Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.5296837Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:40:56.5515285Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:01.5545425Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:03.3012696Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 307 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:42.4354602Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 39.74 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:42.7927383Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:45.6243005Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:46.7644168Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.1003016Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.1570965Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2014455Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2583326Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2593247Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2593799Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2594329Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2595852Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2597512Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2597994Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2598469Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2599784Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2601321Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2601882Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2602417Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2603649Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2605142Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2605650Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:47.2606130Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:41:50.9600567Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:00.2911409Z   WinTP.Hook -> D:\a\WKIC\WKIC\Hook\bin\x64\Release\net8.0\WinTP.Hook.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:14.7567199Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:15.8651492Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.5436357Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.5453917Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.5472237Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.5494084Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.7309850Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.7310522Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.7313148Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@7^@1^@6^@e^@c^@a^@9^@7^@6^@0^@b^@8^@4^@b^@b^@b^@9^@b^@1^@0^@b^@c^@3^@5^@c^@8^@8^@9^@9^@1^@0^@e^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.7314087Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.7314702Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:20.7315077Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7012952Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7013678Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7017441Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7020984Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7021279Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7021541Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7021994Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7022405Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7022740Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7023089Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7023480Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7023888Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7024259Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@3^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7024678Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7025026Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@9^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7025388Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7025734Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.7026089Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.8489629Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.8490388Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.8490818Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.8491301Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:42:21.8534961Z   ^@Published root resources.pri: 1352328 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-31T05:42:22.1031143Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1031688Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1032087Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1032897Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1033724Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1034207Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1034744Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1035320Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1035713Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1036111Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1036430Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1036788Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1037516Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1038393Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1038944Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1039437Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1070115Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1070458Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1070787Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T05:42:22.1071082Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-31T05:42:29.4667291Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-31T05:42:29.4668400Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-31T05:42:29.4698409Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-31T05:42:29.4698797Z env:
verify	Locate installer compiler	2026-12-31T05:42:29.4699210Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-31T05:42:29.4699506Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-31T05:42:29.7462096Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7462836Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7494076Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7494469Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7494759Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7495070Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7495341Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:29.7495602Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:30.0492218Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:30.3115166Z Consolidated 256 DLLs (managed + native) into DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:30.3175918Z CoreMessagingXP.dll, dcompi.dll, DirectML.dll, dwmcorei.dll, DwmSceneI.dll, DWriteCore.dll, marshal.dll, Microsoft.CSharp.dll, Microsoft.DiaSymReader.Native.amd64.dll, Microsoft.DirectManipulation.dll, Microsoft.Graphics.Display.dll, Microsoft.Graphics.Imaging.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InputStateManager.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.Internal.FrameworkUdk.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.UI.Composition.OSSupport.dll, Microsoft.UI.Designer.dll, Microsoft.UI.dll, Microsoft.UI.Input.dll, Microsoft.UI.Windowing.Core.dll, Microsoft.UI.Windowing.dll, Microsoft.UI.Xaml.Controls.dll, Microsoft.ui.xaml.dll, Microsoft.UI.Xaml.Internal.dll, Microsoft.UI.Xaml.Phone.dll, Microsoft.ui.xaml.resources.19h1.dll, Microsoft.ui.xaml.resources.common.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.AICapabilities.dll, Microsoft.Windows.AI.ContentSafety.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.Windows.Workloads.dll, Microsoft.Windows.Workloads.Resources_ec.dll, Microsoft.Windows.Workloads.Resources.dll, Microsoft.WindowsAppRuntime.Bootstrap.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WindowsAppRuntime.dll, Microsoft.WindowsAppRuntime.Insights.Resource.dll, Microsoft.WinUI.dll, MRM.dll, mscordaccore_amd64_amd64_8.0.3426.52217.dll, mscorlib.dll, msquic.dll, netstandard.dll, onnxruntime_providers_shared.dll, onnxruntime.dll, PushNotificationsLongRunningTask.ProxyStub.dll, SessionHandleIPCProxyStub.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.Native.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WebView2Loader.dll, WindowsAppRuntime.DeploymentExtensions.OneCore.dll, WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll, WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll, WindowsBase.dll, WinRT.Runtime.dll, WinUIEdit.dll, wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:30.3219966Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.3309012Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=258CDFBA979452ED7AAA1294BCDED31A1D9D7CF5
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.3466503Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.4810555Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.5222273Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.5649781Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.6137090Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.7693319Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.7695288Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.7697300Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.7698826Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.7700143Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.7702042Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.8950033Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.8950944Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:31.8953359Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0004753Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0007419Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0076582Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0079148Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0080940Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0082156Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0083571Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0084883Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0086105Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0087157Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0091336Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0091876Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0093938Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0095648Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0097530Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0099389Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0101275Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0103361Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0105812Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0107825Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0109803Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0111539Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0113219Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0115248Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0116863Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0118654Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0120630Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0122445Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0124292Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0126133Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.0127980Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3841053Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3865965Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3945174Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3964480Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3965834Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3967965Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3972567Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.3974178Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4027763Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4029265Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4032339Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4033913Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4038669Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4040565Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4041984Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4043147Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4044388Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4045766Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4047962Z Parsing [Icons] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4049512Z Parsing [Icons] section, line 41
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4051455Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4053176Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4054844Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4056363Z Parsing [UninstallDelete] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4057959Z Parsing [Run] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4059542Z Parsing [Run] section, line 47
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4061141Z Parsing [Files] section, line 38
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4112154Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4160288Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4946027Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4954750Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.4978977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.5006486Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.5061245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.5205193Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8424291Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8429359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8458982Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8491009Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8492534Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8494244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8495920Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8497640Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8499893Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8504393Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8880968Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8889003Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8892718Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.8919820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9357974Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9974840Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9976836Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9978401Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9979571Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9982186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9986561Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9988359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9990722Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9993262Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:32.9996019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0002494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0005982Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0008934Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0010542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0014361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0017081Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0021035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0024083Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0026690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0028773Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0031138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0035051Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0037774Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0040356Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0043021Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0045554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0048220Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0050668Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0053185Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0055541Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0057863Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0060177Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0062185Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0064198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0068004Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0071468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0074141Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0075720Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0442391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.0961500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.1381504Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.1850100Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.1856840Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7185935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7188645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7189843Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7190588Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7225480Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7226429Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7227067Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7636085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7639347Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7669654Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7695573Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Hook.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7697227Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Hook.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.7698275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8003577Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8393997Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8396816Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8398025Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8399378Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8400621Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8402361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8403523Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8405030Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8407860Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8409813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8412929Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8414848Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8418125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8420041Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8423237Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8425367Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8431512Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8434005Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\winarp.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8437384Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\winarp_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8439536Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8443194Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8445120Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8450050Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8452320Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8454761Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8457491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8460218Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8462323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8467309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8468160Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8472182Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8473157Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8476967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8478285Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8482132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8483308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8487070Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8488337Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8492095Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8493300Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.8826646Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:33.9598089Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:34.6068109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:34.7286662Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:34.8038142Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:34.9279900Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:34.9619844Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:34.9700597Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.1034464Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.1084847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.1103122Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.1511167Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.1513408Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.1556067Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2083995Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2420825Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2440317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2687656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2693977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2705049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.2720162Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.3128249Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.3479587Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.3530539Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:35.5826308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.1514188Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.1824556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.2246685Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.2288042Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.2292212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.2686560Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.2688078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3021831Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3396730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3397661Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3409769Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3449188Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3457139Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3461054Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3464189Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3754130Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.3760956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4126221Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4136642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4140903Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4541264Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4548201Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4551311Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4559538Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4563762Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4577212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4583663Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4588223Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4592796Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4599655Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4605439Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4608352Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4611953Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4623382Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4627624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:36.4632034Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1125798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1127097Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1133078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1136446Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1140723Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1143960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1857907Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.1872384Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2135231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2147676Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2160553Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2192940Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2194335Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2854636Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.2857064Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.4835290Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.4858646Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.5464552Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.5470089Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.5520348Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:37.5529905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2480175Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2482491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2486740Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2490496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2492750Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2495643Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2510689Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2531971Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2552352Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2890505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2898989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.2909899Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3330715Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3332373Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3336517Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3341295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3348673Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3406771Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3408642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3781711Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.3783627Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.4776497Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.4778093Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.4782508Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.4783532Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.4787188Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5192325Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5197389Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5226730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5230885Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5237241Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5239208Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5252278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5254572Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5259548Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5262280Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5273485Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5275557Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5713825Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5737421Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5738944Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5741129Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5743938Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5752019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5774015Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.5775078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6200902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6205358Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6208063Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6217254Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6219053Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6224902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6226355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6234481Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6242170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6249715Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6251428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6644655Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6645749Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.6714295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.8018257Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.8284885Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.8298102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.8649415Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.8661638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.8663174Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.9112309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.9122230Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.9567989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.9601072Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:38.9610635Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0004593Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0012961Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0031509Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0054166Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0082491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0534305Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.0537970Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1003611Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1015962Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1022014Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1026825Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1037287Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1052240Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1054306Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1090461Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1091307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.1522309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.2043412Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.2455568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.5956538Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.5989500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.5995712Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.5997737Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6008997Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6010491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6013462Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6014807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6595821Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6596917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6600479Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6938132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6939119Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6945075Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6946437Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6950678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6951986Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6954864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6963776Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6968567Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6970150Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6972736Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.6974615Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7002570Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7003912Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7029020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7030140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7035009Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7037028Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7395448Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7404072Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7406156Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7408239Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.7411945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8279584Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8280611Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8282764Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8284366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8287662Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8289952Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8291605Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8307754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8310359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8311214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8313491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8758918Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8760424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8761696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.8774055Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.9310460Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.9756233Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.9766719Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.9774327Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:39.9776385Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0197269Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0198423Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0201140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0212385Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0213558Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0215949Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0217820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0219656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0645945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0647184Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0649049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0655371Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0656869Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0660419Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0661952Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0665114Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0666594Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0668699Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0670554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0673521Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0675048Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0679071Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0693260Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0725954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.0730448Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.1111597Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.1112633Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.1175897Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3010773Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3049710Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3051702Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3053150Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3056513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3057628Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3061285Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3062955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3066751Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3068320Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3072182Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3073342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3077192Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3079142Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3082880Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3084459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3088080Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3089718Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3093363Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3095214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3098761Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3100215Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3103875Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3105601Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3109549Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3110774Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3114628Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3116034Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3119813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3121379Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3125134Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3501121Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3502592Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3505363Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3507334Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3508347Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3512471Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3514581Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3518480Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3520732Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3524654Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3526845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3530656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3532847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3536502Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3538828Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3542591Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3544763Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3548698Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3550882Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3554147Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3556433Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3560207Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3562419Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3566264Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3568539Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3572148Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3574303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3578121Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3580366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3583671Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3586076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3589866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3591916Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3595928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3598679Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3599724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3600551Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3601232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3607137Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3608222Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3611265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3612785Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3617086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3619515Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3623268Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3624756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3629748Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3630517Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3634212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3636458Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3640451Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3642329Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3646135Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3648495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3652286Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3654639Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3658087Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3660752Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3877758Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3879132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3882359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3884053Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3887119Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3888518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3891937Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3893074Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3916361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3918883Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3921322Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3924362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3926125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3929935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3931679Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3935442Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3937250Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3940915Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3942640Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3946817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3948361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3952135Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3953701Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3957794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3959436Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3963178Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3964835Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3968639Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3970260Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3974170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3975417Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3979127Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3980721Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3984581Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3985917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3989433Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3990924Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3994614Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.3996244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4000466Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4001908Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4201576Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4202715Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4206783Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4208459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4211007Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4212543Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4216084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4217961Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4221351Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4222910Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4226301Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4228236Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4231592Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4233237Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4236601Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4238151Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4241498Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4243145Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4246531Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4247740Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4250507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.4872944Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9750987Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9751598Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9751829Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9754352Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9755157Z Successful compile (9.062 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9755905Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:40.9839786Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:42.0862399Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:45.9954805Z consolidated folder: DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:46.1863178Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:46.1872018Z a7c9bbb509d5f59efa8c640bc48c7ef2e235db974307c8d53811f18ead1c7d1f  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T05:42:46.1873331Z e466a8a56b534e1e945980f41486b124fb138aae757f2dfd7c399162ca8ef151  WinTP-portable-x64.zip
verify	Verify consolidated layout still launches	﻿2026-12-31T05:42:46.2620336Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2621180Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2621788Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2622831Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2623820Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'Consolidated layout smoke test timed out' }^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2624230Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2624647Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2625154Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2625585Z ^[[36;1m  }^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2625856Z ^[[36;1m  throw "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2626155Z ^[[36;1m}^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2656360Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2656695Z env:
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2656918Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.2657160Z ##[endgroup]
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6203119Z Unhandled exception. System.TypeInitializationException: The type initializer for '<Module>' threw an exception.
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6206971Z  ---> System.DllNotFoundException: Unable to load DLL 'Microsoft.WindowsAppRuntime.dll' or one of its dependencies: The specified module could not be found. (0x8007007E)
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6208721Z    at Microsoft.Windows.Foundation.UndockedRegFreeWinRTCS.NativeMethods.WindowsAppRuntime_EnsureIsLoaded()
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6211252Z    at Microsoft.Windows.Foundation.UndockedRegFreeWinRTCS.AutoInitialize.AccessWindowsAppSDK() in C:\Users\runneradmin\.nuget\packages\microsoft.windowsappsdk.foundation\1.8.260803002\include\UndockedRegFreeWinRT-AutoInitializer.cs:line 42
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6213733Z    at Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Common.AutoInitialize.InitializeWindowsAppSDK() in C:\Users\runneradmin\.nuget\packages\microsoft.windowsappsdk.foundation\1.8.260803002\include\WindowsAppRuntimeAutoInitializer.cs:line 25
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6215138Z    at .cctor()
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.6215458Z    --- End of inner exception stack trace ---
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.7848531Z ^[[31;1mException: ^[[0mD:\a\_temp\a3b8a6d9-87ef-43da-a149-f744586702ab.ps1:10^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.7849159Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.7849786Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.7850415Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.7851060Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mConsolidated layout failed to start (-532462766)^[[0m
verify	Verify consolidated layout still launches	2026-12-31T05:42:46.8226821Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-31T05:42:46.8356920Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8357281Z with:
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8357528Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8357799Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8358084Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8358337Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8358550Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8358780Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8359016Z env:
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8359229Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.8359459Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.9899335Z (node:4260) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:46.9900331Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.0030438Z With the provided path, there will be 22 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.0035751Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.0037654Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.3477317Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.4096660Z (node:4260) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.8444078Z Uploaded bytes 636754
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.9035361Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.9036638Z SHA256 digest of uploaded artifact zip is dff3c0edd3e1896519c65a57fae0d864e9623074e93f7e7d3c043a46ae7a523a
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:47.9038160Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:48.2708275Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18307256979
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:48.2708990Z Artifact WinTP-verification has been successfully uploaded! Final size is 636754 bytes. Artifact ID is 18307256979
verify	Retain test logs and synthetic screenshots	2026-12-31T05:42:48.2718253Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52910108802/artifacts/18307256979
verify	Post Run actions/checkout@v4	﻿2026-12-31T05:42:48.3016705Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.4530124Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.4761627Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.4808202Z Temporarily overriding HOME='D:\a\_temp\d252c084-1a5d-469e-a883-b21bab63b1e3' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.4809211Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.4816434Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.5071912Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.5322443Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.9470479Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-31T05:42:48.9717933Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T05:42:49.4178563Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-31T05:42:49.4422974Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-31T05:42:49.9031644Z Cleaning up orphan processes
verify	Complete job	2026-12-31T05:42:49.9143046Z Terminate orphan process: pid (7564) (MSBuild)
verify	Complete job	2026-12-31T05:42:49.9288598Z Terminate orphan process: pid (5096) (conhost)
verify	Complete job	2026-12-31T05:42:49.9383309Z Terminate orphan process: pid (7812) (VBCSCompiler)
verify	Complete job	2026-12-31T05:42:49.9487986Z Terminate orphan process: pid (7384) (conhost)
verify	Complete job	2026-12-31T05:42:49.9545162Z Terminate orphan process: pid (3636) (vctip)
verify	Complete job	2026-12-31T05:42:49.9630902Z Terminate orphan process: pid (5764) (mspdbsrv)
verify	Complete job	2026-12-31T05:42:49.9766157Z Terminate orphan process: pid (3396) (VBCSCompiler)
verify	Complete job	2026-12-31T05:42:50.0050357Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
