# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52903940927
1b52835614c1f88146fff8615ac666053dc31046
failure
verify	Set up job	﻿2026-12-31T04:48:39.2590291Z Current runner version: '2.338.2'
verify	Set up job	2026-12-31T04:48:39.2637378Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-31T04:48:39.2638216Z Hosted Compute Agent
verify	Set up job	2026-12-31T04:48:39.2638977Z Version: 20261207.648
verify	Set up job	2026-12-31T04:48:39.2639691Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-31T04:48:39.2640328Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-31T04:48:39.2640912Z Worker ID: {bffce357-ee54-4393-a186-e0001ee95b70}
verify	Set up job	2026-12-31T04:48:39.2641566Z Region: centralus
verify	Set up job	2026-12-31T04:48:39.2642192Z Cloud: Azure
verify	Set up job	2026-12-31T04:48:39.2642745Z ##[endgroup]
verify	Set up job	2026-12-31T04:48:39.2644366Z ##[group]Operating System
verify	Set up job	2026-12-31T04:48:39.2645038Z Microsoft Windows Server 2022
verify	Set up job	2026-12-31T04:48:39.2645628Z 10.0.20348
verify	Set up job	2026-12-31T04:48:39.2646115Z Datacenter
verify	Set up job	2026-12-31T04:48:39.2646555Z ##[endgroup]
verify	Set up job	2026-12-31T04:48:39.2647126Z ##[group]Runner Image
verify	Set up job	2026-12-31T04:48:39.2647929Z Image: windows-2022
verify	Set up job	2026-12-31T04:48:39.2648444Z Version: 20261213.394.1
verify	Set up job	2026-12-31T04:48:39.2649446Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-31T04:48:39.2651396Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-31T04:48:39.2652229Z ##[endgroup]
verify	Set up job	2026-12-31T04:48:39.2653198Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-31T04:48:39.2655185Z Contents: read
verify	Set up job	2026-12-31T04:48:39.2655660Z Metadata: read
verify	Set up job	2026-12-31T04:48:39.2656124Z ##[endgroup]
verify	Set up job	2026-12-31T04:48:39.2657959Z Secret source: Actions
verify	Set up job	2026-12-31T04:48:39.2658726Z Cache mode: write
verify	Set up job	2026-12-31T04:48:39.2659358Z Prepare workflow directory
verify	Set up job	2026-12-31T04:48:39.2964686Z Prepare all required actions
verify	Set up job	2026-12-31T04:48:39.3032808Z Getting action download info
verify	Set up job	2026-12-31T04:48:39.7219338Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-31T04:48:39.8275329Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-31T04:48:40.2525267Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-31T04:48:40.5656581Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-31T04:48:40.8749968Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-31T04:48:41.0590022Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0591793Z with:
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0592619Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0593488Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0599147Z   token: ***
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0599851Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0600562Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0601317Z   clean: true
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0602119Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0603010Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0603733Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0604445Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0605209Z   lfs: false
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0605891Z   submodules: false
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0607036Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0607937Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-31T04:48:41.0609097Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:41.1971763Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:48:41.1974145Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-31T04:48:41.1975088Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T04:48:41.2912164Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-31T04:48:41.6333047Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-31T04:48:41.6370750Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:41.6389943Z Temporarily overriding HOME='D:\a\_temp\d23717e6-6e25-41f5-a7e2-e40c4049f17a' before making global git config changes
verify	Run actions/checkout@v4	2026-12-31T04:48:41.6392006Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-31T04:48:41.6400036Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T04:48:41.7023150Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T04:48:41.7028478Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-31T04:48:41.7036593Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T04:48:41.7778423Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-31T04:48:41.7812992Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:48:41.8447474Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:41.8448759Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-31T04:48:41.8455339Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-31T04:48:41.8725576Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:41.8726722Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-31T04:48:41.8736693Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T04:48:41.9044030Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:48:43.3459359Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:48:43.3723913Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:48:43.8019991Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T04:48:43.8294751Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T04:48:44.2871129Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-31T04:48:44.3151304Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:44.3152307Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-31T04:48:44.3164274Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +1b52835614c1f88146fff8615ac666053dc31046:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T04:48:50.1964170Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:48:50.1965015Z  * [new ref]         1b52835614c1f88146fff8615ac666053dc31046 -> origin/main
verify	Run actions/checkout@v4	2026-12-31T04:48:50.1996679Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:50.1997627Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-31T04:48:50.1998382Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:50.2009413Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-31T04:48:50.2446600Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-31T04:48:50.2722690Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-31T04:48:50.2732271Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T04:48:51.1662259Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-31T04:48:51.1724085Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-31T04:48:51.1924226Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:48:51.2315655Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-31T04:48:51.2561883Z 1b52835614c1f88146fff8615ac666053dc31046
verify	Run actions/checkout@v4	2026-12-31T04:48:51.2595230Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-31T04:48:51.2603912Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T04:48:51.2878126Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:48:51.7516365Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:48:51.7759189Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:48:51.7790093Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:48:51.8060587Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:48:52.2527463Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T04:48:52.2801983Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T04:48:52.6922099Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-31T04:48:52.7272310Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.7272866Z with:
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.7273196Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.7273546Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.7273872Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.8937144Z (node:3900) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.8937974Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:52.9844421Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:54.3557308Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:54.4794537Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-31T04:48:55.4014978Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-31T04:48:55.4823234Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:55.4823659Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:55.4823976Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:55.4824271Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:55.4824539Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:55.4824875Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:55.6026575Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:48:56.0840635Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-31T04:48:56.1146015Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1146701Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1147312Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1147858Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1519150Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1519567Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1519903Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:48:56.1520212Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0525698Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0529420Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0533176Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0533744Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0536206Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0538182Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0540337Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0542409Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0549043Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0550533Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0551282Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.0551723Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1249675Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1254603Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1322171Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1323915Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1325300Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1327333Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1329145Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1330793Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1332619Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1334725Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1338924Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1340128Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1341521Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1342749Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1344405Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1346484Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1348030Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1390168Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1392085Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1393088Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1394484Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1395776Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1452541Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1542962Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1597102Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.1598766Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.2486656Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3008250Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3017172Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3019775Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3171290Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3173416Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3195347Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3320110Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3322443Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3324308Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3328603Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3493798Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3536135Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3537556Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.3640986Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4065961Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4110766Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4309426Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4403620Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4409640Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4504892Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4506821Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4523164Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4525174Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4527544Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4529832Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4531724Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4533487Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4535330Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4537291Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4539421Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4836336Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4838233Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4840836Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4843981Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4846809Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4848373Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:49:17.4852119Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-31T04:49:17.6216317Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-31T04:49:17.6217433Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-31T04:49:17.6218219Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-31T04:49:17.6218924Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-31T04:49:17.6219571Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-31T04:49:17.6253206Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-31T04:49:17.6253656Z env:
verify	Portable native regression checks	2026-12-31T04:49:17.6253930Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-31T04:49:17.6254236Z ##[endgroup]
verify	Portable native regression checks	2026-12-31T04:49:21.7553808Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-31T04:49:23.0569987Z 
verify	Portable native regression checks	2026-12-31T04:49:27.3846709Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-31T04:49:32.7169813Z   lz4.c
verify	Portable native regression checks	2026-12-31T04:49:48.9352849Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-31T04:49:49.1453983Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-31T04:49:49.1798787Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1800722Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1801477Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1802229Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1803265Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1836874Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1837340Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1837620Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.1837920Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.5363691Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:49.5579304Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:54.5846793Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:49:56.3069338Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 333 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:27.0221097Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 31.32 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:27.4077604Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:30.2659172Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:31.4982396Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:31.8498832Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:31.9186585Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:31.9660702Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0688802Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0701949Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0702621Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0703159Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0705144Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0707059Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0707655Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0708208Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0709819Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0711679Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0712368Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0712967Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0714369Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0716081Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0716790Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:32.0717342Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5057253Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(86,10): error C2632: 'bool' followed by 'char' is illegal [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5059404Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5059871Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5061072Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(86,16): error C2513: 'bool': no variable declared before '=' [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5064445Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5064774Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5065804Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(92,43): error C2513: 'char': no variable declared before '=' [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5067125Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5067413Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5098690Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(96,12): error C2062: type 'char' unexpected [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5100525Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.5101028Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.7790713Z ^[[31;1mException: ^[[0mD:\a\_temp\adbc7983-d48a-40b4-8927-464060971835.ps1:4^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.7791532Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.7792345Z ^[[31;1m^[[0m^[[36;1m^[[36;1m   4 | ^[[0m if ($LASTEXITCODE -ne 0) { ^[[36;1mthrow 'WinTP build failed'^[[0m }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.7793196Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m                            ~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.7794225Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinTP build failed^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:50:33.7989510Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-31T04:50:33.8182891Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8183338Z with:
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8183608Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8183962Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8184292Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8184583Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8184845Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8185109Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8185393Z env:
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8185643Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.8186122Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.9925442Z (node:948) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.9926175Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:33.9998343Z With the provided path, there will be 4 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.0002957Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.0004457Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.2656472Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.2910501Z (node:948) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.4343777Z Uploaded bytes 2902
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.4747003Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.4748033Z SHA256 digest of uploaded artifact zip is a689848f30125b9f6d9e515bc2f81f19948dee76cc4356bef530558bce919817
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.4750121Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.8203496Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18305007276
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.8204673Z Artifact WinTP-verification has been successfully uploaded! Final size is 2902 bytes. Artifact ID is 18305007276
verify	Retain test logs and synthetic screenshots	2026-12-31T04:50:34.8213112Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52903940927/artifacts/18305007276
verify	Post Run actions/checkout@v4	﻿2026-12-31T04:50:34.8537962Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.0257218Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.0516325Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.0567657Z Temporarily overriding HOME='D:\a\_temp\6808bc0d-a991-4c9f-964f-8a01192c74a8' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.0569040Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.0578099Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.0866240Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.1144465Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.6018294Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-31T04:50:35.6306669Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T04:50:36.1006295Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-31T04:50:36.1279241Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-31T04:50:36.5874372Z Cleaning up orphan processes
verify	Complete job	2026-12-31T04:50:36.6434702Z Terminate orphan process: pid (3516) (MSBuild)
verify	Complete job	2026-12-31T04:50:36.6565529Z Terminate orphan process: pid (7448) (conhost)
verify	Complete job	2026-12-31T04:50:36.6689789Z Terminate orphan process: pid (1248) (VBCSCompiler)
verify	Complete job	2026-12-31T04:50:36.6816696Z Terminate orphan process: pid (2892) (conhost)
verify	Complete job	2026-12-31T04:50:36.6879184Z Terminate orphan process: pid (4672) (vctip)
verify	Complete job	2026-12-31T04:50:36.7183667Z Terminate orphan process: pid (7936) (mspdbsrv)
verify	Complete job	2026-12-31T04:50:36.7238708Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
