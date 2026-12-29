# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52460481040
7a64e75af52dca8646e2d7779d848e89bec7a5ef
failure
verify	Set up job	﻿2026-12-29T05:57:52.6566131Z Current runner version: '2.338.2'
verify	Set up job	2026-12-29T05:57:52.6635147Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-29T05:57:52.6636401Z Hosted Compute Agent
verify	Set up job	2026-12-29T05:57:52.6637335Z Version: 20261207.648
verify	Set up job	2026-12-29T05:57:52.6638377Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-29T05:57:52.6639435Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-29T05:57:52.6640075Z Worker ID: {bc74dc29-a805-4827-a969-66a014c6bd68}
verify	Set up job	2026-12-29T05:57:52.6640807Z Region: eastus
verify	Set up job	2026-12-29T05:57:52.6641329Z Cloud: Azure
verify	Set up job	2026-12-29T05:57:52.6641845Z ##[endgroup]
verify	Set up job	2026-12-29T05:57:52.6643234Z ##[group]Operating System
verify	Set up job	2026-12-29T05:57:52.6643900Z Microsoft Windows Server 2022
verify	Set up job	2026-12-29T05:57:52.6644544Z 10.0.20348
verify	Set up job	2026-12-29T05:57:52.6645012Z Datacenter
verify	Set up job	2026-12-29T05:57:52.6645473Z ##[endgroup]
verify	Set up job	2026-12-29T05:57:52.6645977Z ##[group]Runner Image
verify	Set up job	2026-12-29T05:57:52.6646513Z Image: windows-2022
verify	Set up job	2026-12-29T05:57:52.6647042Z Version: 20261213.394.1
verify	Set up job	2026-12-29T05:57:52.6648078Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-29T05:57:52.6649866Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-29T05:57:52.6650762Z ##[endgroup]
verify	Set up job	2026-12-29T05:57:52.6651788Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-29T05:57:52.6653706Z Contents: read
verify	Set up job	2026-12-29T05:57:52.6654370Z Metadata: read
verify	Set up job	2026-12-29T05:57:52.6654859Z ##[endgroup]
verify	Set up job	2026-12-29T05:57:52.6656955Z Secret source: Actions
verify	Set up job	2026-12-29T05:57:52.6657840Z Cache mode: write
verify	Set up job	2026-12-29T05:57:52.6658491Z Prepare workflow directory
verify	Set up job	2026-12-29T05:57:52.6966803Z Prepare all required actions
verify	Set up job	2026-12-29T05:57:52.7034921Z Getting action download info
verify	Set up job	2026-12-29T05:57:52.9907129Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-29T05:57:53.1329937Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-29T05:57:53.3344589Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-29T05:57:53.4197685Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-29T05:57:53.7665663Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-29T05:57:53.9989280Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9990661Z with:
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9991233Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9991909Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9996279Z   token: ***
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9996735Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9997174Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9997603Z   clean: true
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9998044Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9998574Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9999012Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9999457Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-29T05:57:53.9999903Z   lfs: false
verify	Run actions/checkout@v4	2026-12-29T05:57:54.0000312Z   submodules: false
verify	Run actions/checkout@v4	2026-12-29T05:57:54.0000763Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-29T05:57:54.0001300Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-29T05:57:54.0002039Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:54.1425904Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:57:54.1427823Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-29T05:57:54.1428514Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-29T05:57:54.2460014Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-29T05:57:54.5813866Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-29T05:57:54.5854526Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:54.5872711Z Temporarily overriding HOME='D:\a\_temp\32c95096-e9cc-4bd1-a9cc-919835e10a28' before making global git config changes
verify	Run actions/checkout@v4	2026-12-29T05:57:54.5874686Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-29T05:57:54.5883958Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-29T05:57:54.6529518Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-29T05:57:54.6537630Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-29T05:57:54.6547397Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-29T05:57:54.7328324Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-29T05:57:54.7369310Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8069588Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8143589Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8146486Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8360637Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8362413Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8372719Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-29T05:57:54.8648899Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:57:56.2572857Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:57:56.2851078Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:57:56.7333598Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-29T05:57:56.7608979Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-29T05:57:57.2036249Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-29T05:57:57.2330794Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:57.2331684Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-29T05:57:57.2343785Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +7a64e75af52dca8646e2d7779d848e89bec7a5ef:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-29T05:57:58.2915811Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:57:58.2916798Z  * [new ref]         7a64e75af52dca8646e2d7779d848e89bec7a5ef -> origin/main
verify	Run actions/checkout@v4	2026-12-29T05:57:58.2945977Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:58.2946749Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-29T05:57:58.2949449Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:58.2959206Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-29T05:57:58.3390082Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-29T05:57:58.3655240Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-29T05:57:58.3663596Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-29T05:57:58.4413833Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-29T05:57:58.4476447Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-29T05:57:58.4506588Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:57:58.4900731Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-29T05:57:58.5148922Z 7a64e75af52dca8646e2d7779d848e89bec7a5ef
verify	Run actions/checkout@v4	2026-12-29T05:57:58.5176868Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-29T05:57:58.5184462Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-29T05:57:58.5450851Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:57:59.0245657Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:57:59.0488398Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:57:59.0517938Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:57:59.0800660Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:57:59.5550732Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-29T05:57:59.5826331Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-29T05:58:00.0134118Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-29T05:58:00.0488352Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.0488735Z with:
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.0488943Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.0489195Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.0489384Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.2152618Z (node:7388) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.2153608Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:00.3291424Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:01.5056947Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:01.6533891Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-29T05:58:02.3608145Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-29T05:58:02.4496913Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:02.4497280Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:02.4497498Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:02.4497743Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:02.4497949Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:02.4498208Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:02.5916732Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:58:03.1020779Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-29T05:58:03.1319649Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1320488Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1321177Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1321837Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1765090Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1765610Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1765898Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:03.1766270Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1421431Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1426431Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1427845Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1431188Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1433754Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1436298Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1438956Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1441942Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1444771Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1447412Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1450147Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.1452534Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2290577Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2297781Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2366525Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2369644Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2372560Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2383432Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2385086Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2385831Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2388044Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2396115Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2397889Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2398918Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2399519Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2401230Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2401810Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2406301Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2407864Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2440780Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2443449Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2446201Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2448930Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2452147Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2507593Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2594929Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2641852Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.2644496Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.3475997Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4017189Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4028957Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4031397Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4194556Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4196891Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4221894Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4330089Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4332896Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4337507Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4339951Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4532693Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4580599Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4582980Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4690191Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.4999863Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5038769Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5155136Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5256050Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5263226Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5388200Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5390543Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5406507Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5408852Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5412882Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5415981Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5418637Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5421208Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5424031Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5427101Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5430289Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5760045Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5762925Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5765644Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5769423Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5770780Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5773137Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:58:25.5776471Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-29T05:58:25.7243756Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-29T05:58:25.7245008Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-29T05:58:25.7245815Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-29T05:58:25.7246549Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-29T05:58:25.7247260Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-29T05:58:25.7287126Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-29T05:58:25.7287484Z env:
verify	Portable native regression checks	2026-12-29T05:58:25.7287678Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-29T05:58:25.7287952Z ##[endgroup]
verify	Portable native regression checks	2026-12-29T05:58:29.7948860Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-29T05:58:31.0028290Z 
verify	Portable native regression checks	2026-12-29T05:58:35.3035549Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-29T05:58:40.7080979Z   lz4.c
verify	Portable native regression checks	2026-12-29T05:58:47.0080520Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-29T05:58:47.2172042Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-29T05:58:47.2513164Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2513769Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2514563Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2515365Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2516509Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2559508Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2559886Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2560095Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.2560388Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.6402144Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:47.6687700Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:58:52.5658391Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:59:28.5649099Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 34.72 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:59:29.0369964Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:59:32.2750035Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:59:33.5286031Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:59:33.8740467Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:59:59.2035373Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:00.4723922Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.7181267Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.7205331Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.7225500Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.7253455Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.9481050Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.9482029Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.9485242Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@a^@7^@5^@b^@0^@0^@1^@5^@0^@5^@b^@a^@4^@3^@f^@1^@9^@d^@d^@9^@a^@3^@4^@7^@5^@9^@b^@7^@2^@7^@e^@c^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.9486429Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.9488576Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:05.9490710Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1190721Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1191288Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1196154Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1200452Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1200740Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1201008Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1204480Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1204900Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1205303Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1205665Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1206122Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1206593Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1206998Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1207424Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1207876Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@8^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1208487Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1210752Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.1211251Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.2893730Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.2894569Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.2897012Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.2898416Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T06:00:07.2976624Z   ^@Published root resources.pri: 1352144 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-29T06:00:07.4284972Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4285528Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4286338Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4287035Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4287816Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4288354Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4288835Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4289399Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4289827Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4290320Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4290669Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4291059Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4291930Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4292981Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4293687Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4294208Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4335601Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4335961Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4336180Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:07.4336447Z ##[endgroup]
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8333450Z System.IO.InvalidDataException: 验机汇总缺少：模拟鼠标复测 · synthetic
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8336527Z    at WinTP.MainWindow.VerifyInspectionExport() in D:\a\WKIC\WKIC\Controls\SequenceSmoke.cs:line 113
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8338470Z    at WinTP.MainWindow.SmokeTest() in D:\a\WKIC\WKIC\MainWindow.cs:line 454
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8356510Z 06:00:08.106 Load WinUI controls resources
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8358505Z 06:00:08.133 WinUI controls resources loaded
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8360476Z 06:00:08.179 Create native window shell
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8362632Z 06:00:08.226 Native window shell created
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8364427Z 06:00:08.283 MainWindow activated
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8366484Z 06:00:09.570 Start workload: CPU · 压缩与解压
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8368214Z 06:00:09.682 Start workload: GPU · 并行计算
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8370738Z 06:00:09.868 Start workload: 2D · 精灵绘制
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8372859Z 06:00:10.048 Start workload: 3D · 立方体阵列
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8374793Z 06:00:10.533 Inspection: tools and display patterns
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8376775Z 06:00:10.970 Inspection: Display
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8378768Z 06:00:10.982 Inspection: Audio
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8380607Z 06:00:11.002 Inspection: Mouse
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8382498Z 06:00:11.027 Inspection: Touch
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8384346Z 06:00:11.043 Inspection: Memory
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8386170Z 06:00:11.060 Inspection: Disk
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8388060Z 06:00:11.080 Inspection: Battery
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8389964Z 06:00:11.279 Inspection: interrupted operation
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8391831Z 06:00:11.888 Inspection: sequential memory and file round trip
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:14.8393721Z 06:00:12.522 Inspection: passed
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:15.0458337Z ^[[31;1mException: ^[[0mD:\a\_temp\5fd8e7d8-3f48-4399-939a-60c2bb70596f.ps1:10^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:15.0460557Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:15.0461619Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:15.0462996Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:15.0468499Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinUI validation failed (3)^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T06:00:15.0929607Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-29T06:00:15.1119067Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1119453Z with:
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1119659Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1119958Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1120258Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1120489Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1120699Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1120907Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1121130Z env:
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1121322Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.1121574Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.3052694Z (node:1124) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.3053653Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.3209111Z With the provided path, there will be 19 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.3215719Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.3217894Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.5187537Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.5904031Z (node:1124) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.6847467Z Uploaded bytes 630012
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.7055625Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.7056996Z SHA256 digest of uploaded artifact zip is acdd39581de922a5659908bd0d4988787ec2d2f2e4bd2228bb0b4d6ec40daf3b
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:15.7059542Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:16.0126957Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18119321825
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:16.0128028Z Artifact WinTP-verification has been successfully uploaded! Final size is 630012 bytes. Artifact ID is 18119321825
verify	Retain test logs and synthetic screenshots	2026-12-29T06:00:16.0137305Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52460481040/artifacts/18119321825
verify	Post Run actions/checkout@v4	﻿2026-12-29T06:00:16.0464187Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.2355455Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.2613269Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.2681168Z Temporarily overriding HOME='D:\a\_temp\ec2e1345-a523-435b-9fd7-d960057db9bb' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.2683218Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.2696950Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.3073522Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.3378624Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.8114044Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-29T06:00:16.8407906Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-29T06:00:17.2965633Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-29T06:00:17.3239139Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-29T06:00:17.7814542Z Cleaning up orphan processes
verify	Complete job	2026-12-29T06:00:17.7917068Z Terminate orphan process: pid (5916) (MSBuild)
verify	Complete job	2026-12-29T06:00:17.8193454Z Terminate orphan process: pid (6348) (VBCSCompiler)
verify	Complete job	2026-12-29T06:00:17.8314211Z Terminate orphan process: pid (6712) (conhost)
verify	Complete job	2026-12-29T06:00:17.8384846Z Terminate orphan process: pid (6592) (vctip)
verify	Complete job	2026-12-29T06:00:17.8474765Z Terminate orphan process: pid (4696) (mspdbsrv)
verify	Complete job	2026-12-29T06:00:17.8587898Z Terminate orphan process: pid (6652) (VBCSCompiler)
verify	Complete job	2026-12-29T06:00:17.8758741Z Terminate orphan process: pid (1112) (conhost)
verify	Complete job	2026-12-29T06:00:17.8827637Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
