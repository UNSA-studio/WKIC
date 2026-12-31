# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52909551696
dd5bf5758344fd93bb807ec1ceec4e0eeca0143d
failure
verify	Set up job	﻿2026-12-31T05:35:11.4898573Z Current runner version: '2.338.2'
verify	Set up job	2026-12-31T05:35:11.4997766Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-31T05:35:11.4998300Z Hosted Compute Agent
verify	Set up job	2026-12-31T05:35:11.4998638Z Version: 20261207.648
verify	Set up job	2026-12-31T05:35:11.4998977Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-31T05:35:11.4999368Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-31T05:35:11.4999727Z Worker ID: {585f6915-176d-409d-874b-99339d3e1089}
verify	Set up job	2026-12-31T05:35:11.5000098Z Region: westus3
verify	Set up job	2026-12-31T05:35:11.5000376Z Cloud: Azure
verify	Set up job	2026-12-31T05:35:11.5000668Z ##[endgroup]
verify	Set up job	2026-12-31T05:35:11.5001406Z ##[group]Operating System
verify	Set up job	2026-12-31T05:35:11.5001736Z Microsoft Windows Server 2022
verify	Set up job	2026-12-31T05:35:11.5002070Z 10.0.20348
verify	Set up job	2026-12-31T05:35:11.5002354Z Datacenter
verify	Set up job	2026-12-31T05:35:11.5002641Z ##[endgroup]
verify	Set up job	2026-12-31T05:35:11.5002931Z ##[group]Runner Image
verify	Set up job	2026-12-31T05:35:11.5003238Z Image: windows-2022
verify	Set up job	2026-12-31T05:35:11.5003540Z Version: 20261213.394.1
verify	Set up job	2026-12-31T05:35:11.5004105Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-31T05:35:11.5005329Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-31T05:35:11.5005837Z ##[endgroup]
verify	Set up job	2026-12-31T05:35:11.5006457Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-31T05:35:11.5007681Z Contents: read
verify	Set up job	2026-12-31T05:35:11.5007988Z Metadata: read
verify	Set up job	2026-12-31T05:35:11.5008277Z ##[endgroup]
verify	Set up job	2026-12-31T05:35:11.5009634Z Secret source: Actions
verify	Set up job	2026-12-31T05:35:11.5010115Z Cache mode: write
verify	Set up job	2026-12-31T05:35:11.5010515Z Prepare workflow directory
verify	Set up job	2026-12-31T05:35:11.5219548Z Prepare all required actions
verify	Set up job	2026-12-31T05:35:11.5267497Z Getting action download info
verify	Set up job	2026-12-31T05:35:12.0204885Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-31T05:35:12.1097140Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-31T05:35:12.7895653Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-31T05:35:13.2229436Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-31T05:35:13.4808780Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-31T05:35:13.6586549Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6587583Z with:
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6588037Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6588552Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6593530Z   token: ***
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6594164Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6594788Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6595376Z   clean: true
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6595991Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6596714Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6597275Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6597699Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6598231Z   lfs: false
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6598636Z   submodules: false
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6599090Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6599641Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-31T05:35:13.6600438Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:13.7696542Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:35:13.7698158Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-31T05:35:13.7703411Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T05:35:13.8397640Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-31T05:35:14.1641476Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-31T05:35:14.1672568Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:14.1687080Z Temporarily overriding HOME='D:\a\_temp\3cc51e11-78d3-43e5-8628-db3e09ee9cf4' before making global git config changes
verify	Run actions/checkout@v4	2026-12-31T05:35:14.1688523Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-31T05:35:14.1695547Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T05:35:14.2218166Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T05:35:14.2221980Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-31T05:35:14.2228306Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T05:35:14.2859730Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-31T05:35:14.2895616Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3481490Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3482472Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3489734Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3729780Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3730686Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3731777Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T05:35:14.3959154Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:35:15.7213109Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:35:15.7435650Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:35:16.1228394Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T05:35:16.1456387Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T05:35:16.5172645Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-31T05:35:16.5389267Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:16.5389714Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-31T05:35:16.5398536Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +dd5bf5758344fd93bb807ec1ceec4e0eeca0143d:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8437777Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8438355Z  * [new ref]         dd5bf5758344fd93bb807ec1ceec4e0eeca0143d -> origin/main
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8462359Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8462762Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8464815Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8472546Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-31T05:35:19.8846731Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-31T05:35:19.9066271Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-31T05:35:19.9076735Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T05:35:20.4931164Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-31T05:35:20.4986434Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-31T05:35:20.5165890Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:35:20.5490418Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-31T05:35:20.5696149Z dd5bf5758344fd93bb807ec1ceec4e0eeca0143d
verify	Run actions/checkout@v4	2026-12-31T05:35:20.5725982Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-31T05:35:20.5732748Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T05:35:20.5978732Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:35:20.9595621Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:35:20.9803747Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:35:20.9834120Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:35:21.0060938Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:35:21.3669283Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T05:35:21.3897562Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T05:35:21.7573645Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-31T05:35:21.7852858Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.7853075Z with:
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.7853197Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.7853337Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.7853460Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.8953123Z (node:6996) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.8953621Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:21.9476477Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:22.9931709Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:23.0800750Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-31T05:35:23.6612166Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-31T05:35:23.7336772Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:23.7336982Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:23.7337122Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:23.7337264Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:23.7337392Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:23.7337543Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:23.8156622Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:35:24.3146460Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-31T05:35:24.3387647Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3388028Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3388384Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3388699Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3817635Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3817878Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3818030Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:24.3818179Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3663152Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3665459Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3666501Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3667894Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3668919Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3669815Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3670930Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3671984Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3672953Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3674070Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3675161Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.3676066Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4306581Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4308197Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4370880Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4371846Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4373036Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4373697Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4374612Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4375916Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4376902Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4377853Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4380319Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4381356Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4382202Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4383044Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4383841Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4384720Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4385544Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4418995Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4419905Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4420630Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4421337Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4421992Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4474168Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4579781Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4626300Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.4626857Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.5526180Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6071876Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6076118Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6077399Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6236185Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6237432Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6253578Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6351839Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6352894Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6355315Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6356910Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6488810Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6537759Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6539560Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6652132Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.6977682Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7006719Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7102946Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7176404Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7180012Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7270742Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7271279Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7280929Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7281878Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7283509Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7284602Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7285605Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7286677Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7287854Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7289006Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7290327Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7607100Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7609848Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7610473Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7611922Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7612915Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7613876Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:35:44.7615816Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-31T05:35:44.8774600Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-31T05:35:44.8775283Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-31T05:35:44.8775714Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-31T05:35:44.8776116Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-31T05:35:44.8776488Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-31T05:35:44.8802163Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-31T05:35:44.8802362Z env:
verify	Portable native regression checks	2026-12-31T05:35:44.8802491Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-31T05:35:44.8802644Z ##[endgroup]
verify	Portable native regression checks	2026-12-31T05:35:48.8967417Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-31T05:35:50.1851241Z 
verify	Portable native regression checks	2026-12-31T05:35:54.3215148Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-31T05:35:59.3464706Z   lz4.c
verify	Portable native regression checks	2026-12-31T05:36:04.9946960Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-31T05:36:05.1878686Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-31T05:36:05.2199679Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2200088Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2200530Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2201016Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2201698Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2228694Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2228915Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2229059Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.2229217Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.5007192Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:05.5198835Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:10.3751008Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:11.9422707Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 264 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:39.8761093Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 28.48 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:40.1896319Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:42.6511745Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.5178103Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.7393155Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.7973254Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8332453Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8794419Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8801479Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8801875Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8802156Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8803371Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8804488Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8804800Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8805054Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8805840Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8806829Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8807177Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8807475Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8808160Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8809056Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8809385Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:43.8809662Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:46.8043099Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:46.8097607Z   \\?\C:\Users\RUNNER~1\AppData\Local\Temp\lnk{365B975E-5F33-4A6F-8FF7-4B5697E88230}.tmp : manifest authoring error c1010001: Values of attribute "level" not equal in different manifest snippets.
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:46.8098185Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:46.8117100Z LINK : fatal error LNK1327: failure during running mt.exe [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:47.0297309Z ^[[31;1mException: ^[[0mD:\a\_temp\9a4940f9-1bd2-47b3-8a08-a703c0965282.ps1:4^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:47.0297747Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:47.0298215Z ^[[31;1m^[[0m^[[36;1m^[[36;1m   4 | ^[[0m if ($LASTEXITCODE -ne 0) { ^[[36;1mthrow 'WinTP build failed'^[[0m }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:47.0298803Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m                            ~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:47.0299280Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinTP build failed^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:36:47.0469380Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-31T05:36:47.0602459Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0602678Z with:
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0602806Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0602987Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0603179Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0603323Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0603453Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0603585Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0603724Z env:
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0603853Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.0604015Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.1848310Z (node:4308) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.1848801Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.1898405Z With the provided path, there will be 4 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.1902016Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.1902907Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.5482198Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.5642361Z (node:4308) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.7696373Z Uploaded bytes 2939
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.8293368Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.8293874Z SHA256 digest of uploaded artifact zip is 928b28685c995b6d26c4700cf9bf9239d6f24df0e0b53618ad9ccdb9ccdaa2b6
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:47.8295341Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:48.1937527Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18306887375
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:48.1938263Z Artifact WinTP-verification has been successfully uploaded! Final size is 2939 bytes. Artifact ID is 18306887375
verify	Retain test logs and synthetic screenshots	2026-12-31T05:36:48.1945911Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52909551696/artifacts/18306887375
verify	Post Run actions/checkout@v4	﻿2026-12-31T05:36:48.2198566Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.3356553Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.3566647Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.3612708Z Temporarily overriding HOME='D:\a\_temp\e569ebec-5e5b-448d-9eb6-95964e8e1da3' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.3613246Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.3621071Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.3852407Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.4082715Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.7814828Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-31T05:36:48.8033197Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T05:36:49.1733221Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-31T05:36:49.1948154Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-31T05:36:49.5944183Z Cleaning up orphan processes
verify	Complete job	2026-12-31T05:36:49.6129045Z Terminate orphan process: pid (1300) (MSBuild)
verify	Complete job	2026-12-31T05:36:49.6241080Z Terminate orphan process: pid (6276) (conhost)
verify	Complete job	2026-12-31T05:36:49.6378579Z Terminate orphan process: pid (1352) (VBCSCompiler)
verify	Complete job	2026-12-31T05:36:49.6497578Z Terminate orphan process: pid (2152) (conhost)
verify	Complete job	2026-12-31T05:36:49.6569362Z Terminate orphan process: pid (936) (vctip)
verify	Complete job	2026-12-31T05:36:49.6632639Z Terminate orphan process: pid (4892) (mspdbsrv)
verify	Complete job	2026-12-31T05:36:49.6677012Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
