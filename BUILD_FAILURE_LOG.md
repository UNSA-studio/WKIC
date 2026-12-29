# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52561913483
6635e41ece44becac68185428cfd24c1d55026bf
failure
verify	Set up job	﻿2026-12-29T16:17:51.4664416Z Current runner version: '2.338.2'
verify	Set up job	2026-12-29T16:17:51.4700527Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-29T16:17:51.4701174Z Hosted Compute Agent
verify	Set up job	2026-12-29T16:17:51.4701585Z Version: 20261207.648
verify	Set up job	2026-12-29T16:17:51.4702096Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-29T16:17:51.4702636Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-29T16:17:51.4703133Z Worker ID: {7aa215ed-124e-4458-80f7-9c06b2e66f47}
verify	Set up job	2026-12-29T16:17:51.4703642Z Region: westus2
verify	Set up job	2026-12-29T16:17:51.4704015Z Cloud: Azure
verify	Set up job	2026-12-29T16:17:51.4704401Z ##[endgroup]
verify	Set up job	2026-12-29T16:17:51.4705359Z ##[group]Operating System
verify	Set up job	2026-12-29T16:17:51.4705821Z Microsoft Windows Server 2022
verify	Set up job	2026-12-29T16:17:51.4706265Z 10.0.20348
verify	Set up job	2026-12-29T16:17:51.4706621Z Datacenter
verify	Set up job	2026-12-29T16:17:51.4707017Z ##[endgroup]
verify	Set up job	2026-12-29T16:17:51.4707389Z ##[group]Runner Image
verify	Set up job	2026-12-29T16:17:51.4707797Z Image: windows-2022
verify	Set up job	2026-12-29T16:17:51.4708197Z Version: 20261213.394.1
verify	Set up job	2026-12-29T16:17:51.4708988Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-29T16:17:51.4710496Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-29T16:17:51.4711193Z ##[endgroup]
verify	Set up job	2026-12-29T16:17:51.4712000Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-29T16:17:51.4713535Z Contents: read
verify	Set up job	2026-12-29T16:17:51.4713971Z Metadata: read
verify	Set up job	2026-12-29T16:17:51.4714354Z ##[endgroup]
verify	Set up job	2026-12-29T16:17:51.4716027Z Secret source: Actions
verify	Set up job	2026-12-29T16:17:51.4716705Z Cache mode: write
verify	Set up job	2026-12-29T16:17:51.4717226Z Prepare workflow directory
verify	Set up job	2026-12-29T16:17:51.4986797Z Prepare all required actions
verify	Set up job	2026-12-29T16:17:51.5073669Z Getting action download info
verify	Set up job	2026-12-29T16:17:52.0165121Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-29T16:17:52.1121160Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-29T16:17:52.3798528Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-29T16:17:52.5695028Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-29T16:17:52.8677191Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-29T16:17:53.0208792Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0209875Z with:
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0210194Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0210566Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0213802Z   token: ***
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0214099Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0214397Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0214688Z   clean: true
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0214998Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0215369Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0215659Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0215976Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0216283Z   lfs: false
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0216559Z   submodules: false
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0216863Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0217312Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-29T16:17:53.0217860Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:53.1405231Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T16:17:53.1406703Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-29T16:17:53.1407132Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-29T16:17:53.2056653Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-29T16:17:53.6579423Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-29T16:17:53.6612342Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:53.6628311Z Temporarily overriding HOME='D:\a\_temp\decf9457-5085-4072-ae50-15738f30bb7e' before making global git config changes
verify	Run actions/checkout@v4	2026-12-29T16:17:53.6629461Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-29T16:17:53.6637073Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-29T16:17:53.7184013Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-29T16:17:53.7188446Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-29T16:17:53.7196116Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-29T16:17:53.7884656Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-29T16:17:53.7923629Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T16:17:53.8499294Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:53.8575036Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-29T16:17:53.8576442Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-29T16:17:53.8760628Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:53.8761369Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-29T16:17:53.8770906Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-29T16:17:53.9013371Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-29T16:17:55.5601205Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-29T16:17:55.5843693Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-29T16:17:56.0069983Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-29T16:17:56.0329758Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-29T16:17:56.4764715Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-29T16:17:56.5012462Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:56.5012935Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-29T16:17:56.5022955Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +6635e41ece44becac68185428cfd24c1d55026bf:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-29T16:17:57.4671342Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T16:17:57.4672365Z  * [new ref]         6635e41ece44becac68185428cfd24c1d55026bf -> origin/main
verify	Run actions/checkout@v4	2026-12-29T16:17:57.4700005Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:57.4700464Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-29T16:17:57.4701763Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:57.4709976Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-29T16:17:57.5093466Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-29T16:17:57.5331868Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-29T16:17:57.5339521Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-29T16:17:57.6020732Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-29T16:17:57.6068813Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-29T16:17:57.7902668Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T16:17:57.7909994Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-29T16:17:57.8179251Z 6635e41ece44becac68185428cfd24c1d55026bf
verify	Run actions/checkout@v4	2026-12-29T16:17:57.8208795Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-29T16:17:57.8216149Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-29T16:17:57.8470994Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-29T16:17:58.3075695Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-29T16:17:58.3313573Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-29T16:17:58.3351314Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-29T16:17:58.3666192Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-29T16:17:58.7752685Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-29T16:17:58.8027101Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-29T16:17:59.5260375Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-29T16:17:59.5617472Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.5617817Z with:
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.5617980Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.5618179Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.5618331Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.7037693Z (node:4908) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.7038744Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-29T16:17:59.7929618Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-29T16:18:01.1844918Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-29T16:18:01.2825798Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-29T16:18:02.1954291Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-29T16:18:02.2746353Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.2746673Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.2746866Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.2747067Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.2747211Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.2747406Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.3736794Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-29T16:18:02.8475129Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-29T16:18:02.8724591Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.8725132Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.8725596Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.8726064Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.9098685Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.9099026Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.9099227Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:02.9099432Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3096503Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3098556Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3100178Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3101530Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3102819Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3103955Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3105128Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3106281Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3107458Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3108863Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3110061Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.3111250Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4628244Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4631916Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4683591Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4685499Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4686814Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4688853Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4690873Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4692459Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4694610Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4696226Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4698598Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4700136Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4701951Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4703497Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4704917Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4706484Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4708000Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4735714Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4736898Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4738421Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4740108Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4740885Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4784027Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4861542Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4904268Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.4905541Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.5664266Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6080659Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6087107Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6089253Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6236004Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6237593Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6257211Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6351474Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6353111Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6355868Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6357672Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6546304Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6590975Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6592247Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6705683Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.6993323Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7027066Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7190567Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7259527Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7263201Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7350579Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7351745Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7362381Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7363297Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7365520Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7367133Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7368403Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7369964Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7371381Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7373205Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7374648Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7660691Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7662023Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7663972Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7666486Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7667300Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7669024Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-29T16:18:28.7671296Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-29T16:18:28.9468604Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-29T16:18:28.9469539Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-29T16:18:28.9470137Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-29T16:18:28.9470694Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-29T16:18:28.9471200Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-29T16:18:28.9501897Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-29T16:18:28.9502167Z env:
verify	Portable native regression checks	2026-12-29T16:18:28.9502324Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-29T16:18:28.9502523Z ##[endgroup]
verify	Portable native regression checks	2026-12-29T16:18:32.7915106Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-29T16:18:33.9154788Z 
verify	Portable native regression checks	2026-12-29T16:18:38.0992421Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-29T16:18:43.1027775Z   lz4.c
verify	Portable native regression checks	2026-12-29T16:18:51.1925097Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-29T16:18:52.1304186Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-29T16:18:52.1610642Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1611078Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1611645Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1612376Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1613401Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1645154Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1645428Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1645592Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.1645812Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.4720122Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:52.4910659Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:18:59.9721694Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:19:37.4505193Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 35.35 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:19:37.9637906Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:19:42.2823990Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:19:43.3929046Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:19:43.7039953Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:15.8030975Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:16.8401189Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.5187803Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.5203646Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.5215899Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.5234179Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.6582098Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.6582501Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.6583062Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@4^@7^@3^@8^@7^@f^@6^@f^@1^@4^@1^@0^@4^@a^@1^@d^@a^@4^@0^@c^@1^@f^@4^@0^@b^@e^@3^@c^@f^@0^@f^@b^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.6584675Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.6586102Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:21.6586883Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6619808Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6620811Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6624216Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6626924Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6627072Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6627192Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6630833Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6631169Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6631436Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6631687Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6632043Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6632444Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6632738Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6633082Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6633414Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@8^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6633746Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6634190Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.6634490Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.8032014Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.8032663Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.8032962Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.8033211Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T16:20:22.8104109Z   ^@Published root resources.pri: 1352144 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-29T16:20:22.9214876Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9215326Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9215629Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9216138Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9216710Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9217094Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9217457Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9217883Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9218196Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9218589Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9218865Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9219150Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9219776Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9220530Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9220975Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9221364Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9253524Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9253814Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9253996Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T16:20:22.9254201Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-29T16:20:30.5582733Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-29T16:20:30.5583827Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-29T16:20:30.5615193Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-29T16:20:30.5615479Z env:
verify	Locate installer compiler	2026-12-29T16:20:30.5615647Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-29T16:20:30.5615892Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-29T16:20:30.8522332Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8522812Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8553920Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8554217Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8554386Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8554592Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8554760Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:30.8554924Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:31.1755819Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:31.1776947Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.4218911Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=874D0043761AF07D6DF5D426E3D1F1FFB932F7D1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.4401980Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.5640443Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.6036890Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.6333413Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.7667936Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.7668966Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.7670488Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.7672354Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.7674174Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.7675590Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.8773904Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.8774424Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:32.8776018Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0527408Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0587553Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0636186Z Parsing [Setup] section, line 5
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0637329Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0638921Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0640677Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0642029Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0643779Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0645301Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0646658Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0649531Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0651480Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0652739Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0654183Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0655714Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0657276Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0658682Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0660464Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0661954Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0665363Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0666848Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0668271Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0669666Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0671216Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0672716Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0674031Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0675294Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.0676718Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4521410Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4538945Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4617569Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4628279Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4630139Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4678504Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4679714Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4682699Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4683739Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4684931Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4688199Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4688491Z Parsing [Icons] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4689129Z Parsing [Icons] section, line 32
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4690914Z Parsing [Files] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.4747716Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.5539640Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.5544442Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.5570416Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.5609236Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.5689406Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.5880458Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.9009850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.9455111Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.9459187Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:33.9911665Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:34.6869865Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:34.8223581Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:34.9317313Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.0165596Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.0547775Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.0592275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.0888966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.0979244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2248474Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2308449Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2311036Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2336972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2722514Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2724558Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2727690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2729148Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2731905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2734540Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2737816Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.2792267Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3268690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3615454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3636160Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3853366Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3854435Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3862429Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3874489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.3891950Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.4361766Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.4371743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.4373813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.4705677Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.4758138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.5154424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.7352244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:35.7826553Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.2936833Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.3384049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.3740024Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.4093803Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.4097892Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.4474330Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.4780123Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.4780933Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5158602Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5538825Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5539694Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5554255Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5616180Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5617806Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5628764Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5633467Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5635717Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5639396Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5640915Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5643482Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5646135Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5922967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5929756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.5932350Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6278543Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6284900Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6287606Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6291800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6646278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6653048Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6655945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6658382Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6662418Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6671188Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6672872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6675474Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6680308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6682845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6697882Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6706295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6709213Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6714270Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6716863Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6721365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6723891Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6731266Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.6734550Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7060045Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7060918Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7063697Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7065964Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7069482Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7072082Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7073819Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7076696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7089709Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7093932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7098440Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7100862Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7102825Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7105560Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7110695Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:36.7112969Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3292839Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3294454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3296612Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3298776Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3306283Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3308913Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3313927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3316395Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3321355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3323964Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3327931Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3330114Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3332100Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.3579364Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4272140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4287016Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4290769Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4333463Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4348554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4445088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4445793Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4482297Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.4483511Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.5288743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.5290222Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.5291467Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.7271448Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.7298649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.7597229Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.8076754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.8517453Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.8857461Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.8868192Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.8918273Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:37.8928294Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.5801391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.5803763Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.5808414Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6154059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6160665Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6165144Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6167549Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6169942Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6187641Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6522212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6544502Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6892112Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6900422Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6911101Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6930459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6932904Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6936928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6942075Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.6949988Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.7367794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.7368560Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.7385038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.7387874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8721971Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8722837Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8725731Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8728132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8730481Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8768784Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8773127Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8804136Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8809099Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8815845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.8818174Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9186785Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9187345Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9192212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9194985Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9207672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9209928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9233299Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9260511Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9262869Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9265232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9267575Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9275888Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9641414Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9642263Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9717638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9722771Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9725202Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:38.9735794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0087833Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0091735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0093821Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0102405Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0111476Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0119858Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0122371Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0138151Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0140214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.0189591Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.1679488Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.1751736Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2071568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2098647Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2112946Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2115359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2917596Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2929245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.2980020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3396694Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3405460Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3420510Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3429842Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3451440Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3478672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3880956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3941307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.3946990Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4385688Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4399591Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4406303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4411941Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4421551Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4439519Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4441698Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4840372Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4841112Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:39.4848456Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.0049568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.0938916Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.0960730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4100046Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4148468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4157543Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4160057Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4647849Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4648993Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4649864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.4652524Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5059340Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5060438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5066031Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5068230Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5070484Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5077292Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5079666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5083781Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5089637Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5092248Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5094651Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5107249Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5114080Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5116322Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5118819Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5121229Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5161957Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5164467Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5541734Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5542858Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5546147Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5548240Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5569638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5579340Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5581696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5583957Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.5586127Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6451944Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6452957Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6454446Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6457440Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6459711Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6462530Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6464901Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6488604Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6491019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6493485Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6495978Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6917813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6919126Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6920205Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.6932793Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.7482173Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.7948203Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.7958617Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8316597Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8317986Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8362085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8363165Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8365743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8378289Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8380461Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8382825Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8385055Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8388068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8812754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8814221Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8815849Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8823380Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8825621Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8829315Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8831768Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8835177Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8837579Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8840084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8842513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8845257Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8847817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8852197Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8853691Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8855265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.8874454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9233089Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9233744Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9236754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9304004Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9306071Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9660801Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9661485Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9734947Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:40.9738322Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.0069160Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.0099212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.0104103Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.0461973Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.0463910Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1700773Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1701513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1702085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1703489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1705977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1708224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.1710274Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2167758Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2168872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2170610Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2174090Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2176119Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2179509Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2181719Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2185047Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2187339Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2191268Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2192707Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2196492Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2198557Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2202153Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2204222Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2207526Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2209790Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2213248Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2215424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2218949Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2221072Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2224763Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2226941Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2230314Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2232518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2235809Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2238033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2242161Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2244410Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2247896Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2249923Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2253616Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2255853Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2563990Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2564865Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2568088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2569913Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2573676Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2575683Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2580242Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2581535Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2585391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2587608Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2591367Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2593702Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2597267Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2599571Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2603120Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2605426Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2608795Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2610926Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2614456Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2616597Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2620087Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2622276Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2626388Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2628815Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2632210Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2634499Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2637972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2640189Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2643486Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2645675Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2648942Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2651259Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2654688Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2656955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2660359Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2662538Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2665994Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2668212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2671601Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2673849Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2677164Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2679424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2682857Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2685076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2688519Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2690759Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2693820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2696034Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2699496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2701672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2705118Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2707334Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2711849Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2713922Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2939574Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2940365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2943569Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2946082Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2949556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2951348Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2955308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2957808Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2958787Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2959292Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2959850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2963531Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2965563Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2969651Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2971853Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2975811Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2978026Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2981819Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2983995Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2988496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2989295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2993105Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2995222Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.2999184Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3001446Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3005342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3007488Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3011416Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3013478Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3017380Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3019624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3023355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3027045Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3030665Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3033114Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3037047Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3039203Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3043354Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3045575Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3081056Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3084930Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3087079Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3090775Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3093063Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3271116Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3272524Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3275993Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3278158Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3281443Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3283692Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3287234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3289391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3292882Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3295035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3298646Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3300751Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3304327Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3306520Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3309911Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3312155Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3315545Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3317830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3321542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3323635Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3327465Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3329593Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3333088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3335263Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3338607Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3340769Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3344158Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3347496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3350942Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3353125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3356454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3358669Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3361935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3364216Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3367649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3369874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3373416Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3375547Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3379206Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3381235Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3384774Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3386928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3390514Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3392626Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3396068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3398379Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3401150Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3403315Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.3406159Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.4103333Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9407497Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9407955Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9408133Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9410255Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9411717Z Successful compile (9.063 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9412306Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:41.9486260Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:43.0227566Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:47.0707898Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:47.0728846Z b9889fa8601699761dbc3aa8fa2e9a46c7343f84645eb6159d4d400a6119bde5  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-29T16:20:47.0730043Z 69ed7eef5c0eeefcacbf4b694708f0ee40eff1c93dd067051b58eea2ebac0146  WinTP-portable-x64.zip
verify	Verify installed payload in isolated runner	﻿2026-12-29T16:20:47.1376944Z ##[group]Run $installed = Join-Path $env:RUNNER_TEMP 'WinTP-check'
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1377405Z ^[[36;1m$installed = Join-Path $env:RUNNER_TEMP 'WinTP-check'^[[0m
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1378027Z ^[[36;1m$proc = Start-Process artifacts/installer/WinTP-Setup-x64.exe -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',"/DIR=$installed") -Wait -PassThru^[[0m
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1378649Z ^[[36;1mif ($proc.ExitCode -ne 0) { throw "Setup failed with $($proc.ExitCode)" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1379572Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinTP.dll','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/DirectX-SDK-Samples.txt','LICENSES/raylib.txt') { if ((Get-FileHash "$installed/$name").Hash -ne (Get-FileHash "artifacts/publish/$name").Hash) { throw "Installation mismatch: $name" } }^[[0m
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1411495Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1411774Z env:
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1411929Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify installed payload in isolated runner	2026-12-29T16:20:47.1412168Z ##[endgroup]
verify	Run actions/upload-artifact@v4	﻿2026-12-29T16:20:54.6988224Z ##[group]Run actions/upload-artifact@v4
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6988538Z with:
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6988716Z   name: WinTP
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6988880Z   path: artifacts/installer/*
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6989076Z   if-no-files-found: error
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6989248Z   compression-level: 0
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6989411Z   overwrite: false
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6989567Z   include-hidden-files: false
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6989735Z env:
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6989905Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.6990108Z ##[endgroup]
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.8525868Z (node:7484) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.8526482Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.8591946Z With the provided path, there will be 5 files uploaded
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.8596161Z Artifact name is valid!
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:54.8598032Z Root directory input is valid!
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:55.2068708Z Beginning upload of artifact content to blob storage
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:55.2545878Z (node:7484) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:56.6192969Z Uploaded bytes 8388608
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:56.6563453Z Uploaded bytes 16777216
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:56.6876583Z Uploaded bytes 25165824
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:56.7803361Z Uploaded bytes 33554432
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:56.8869084Z Uploaded bytes 41943040
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:56.9643445Z Uploaded bytes 50331648
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.0621614Z Uploaded bytes 58720256
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.0983161Z Uploaded bytes 67108864
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.1296892Z Uploaded bytes 75497472
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.3478885Z Uploaded bytes 83886080
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.3556701Z Uploaded bytes 92274688
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.3766474Z Uploaded bytes 100663296
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.4660398Z Uploaded bytes 109051904
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.5925977Z Uploaded bytes 117440512
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.5976668Z Uploaded bytes 125829120
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.7174979Z Uploaded bytes 134217728
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.7548671Z Uploaded bytes 142606336
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.8352971Z Uploaded bytes 150994944
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:57.9493546Z Uploaded bytes 159383552
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.1079585Z Uploaded bytes 161640693
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.1973155Z Finished uploading artifact content to blob storage!
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.1976582Z SHA256 digest of uploaded artifact zip is 5bd22adfb20fdda752a233ff4c2f1ca58b0829a4e3ef2943e9b606da3fb44a77
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.1978687Z Finalizing artifact upload
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.5823630Z Artifact WinTP.zip successfully finalized. Artifact ID 18160898330
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.5824499Z Artifact WinTP has been successfully uploaded! Final size is 161640693 bytes. Artifact ID is 18160898330
verify	Run actions/upload-artifact@v4	2026-12-29T16:20:58.5835437Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52561913483/artifacts/18160898330
verify	Retain test logs and synthetic screenshots	﻿2026-12-29T16:20:58.6130762Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6131093Z with:
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6131325Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6131662Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6132020Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6132290Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6132526Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6132773Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6133206Z env:
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6133376Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.6133578Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.7853378Z (node:772) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.7853996Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.7955517Z With the provided path, there will be 20 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.7959539Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:58.7960994Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:59.1532745Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:59.2193117Z (node:772) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:59.9117508Z Uploaded bytes 635981
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:59.9899956Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:59.9900577Z SHA256 digest of uploaded artifact zip is 82ed5df54515208e71e89917524c36a7442111a9385236721af622b6551f8057
verify	Retain test logs and synthetic screenshots	2026-12-29T16:20:59.9902123Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-29T16:21:00.3547051Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18160733619
verify	Retain test logs and synthetic screenshots	2026-12-29T16:21:00.3547816Z Artifact WinTP-verification has been successfully uploaded! Final size is 635981 bytes. Artifact ID is 18160733619
verify	Retain test logs and synthetic screenshots	2026-12-29T16:21:00.3555903Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52561913483/artifacts/18160733619
verify	Post Run actions/setup-dotnet@v4	﻿2026-12-29T16:21:00.3810074Z Post job cleanup.
verify	Post Run actions/setup-dotnet@v4	2026-12-29T16:21:00.4966614Z (node:7260) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Post Run actions/setup-dotnet@v4	2026-12-29T16:21:00.4967244Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Post Run actions/checkout@v4	﻿2026-12-29T16:21:00.5193603Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.6591566Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.6808564Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.6856058Z Temporarily overriding HOME='D:\a\_temp\bb6d5ae0-c959-4039-bb63-53df93d3dcbc' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.6856680Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.6865121Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.7110090Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-29T16:21:00.7394231Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-29T16:21:01.1575957Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-29T16:21:01.1827408Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-29T16:21:01.6294395Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-29T16:21:01.6544461Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-29T16:21:02.1025730Z Cleaning up orphan processes
verify	Complete job	2026-12-29T16:21:02.1162853Z Terminate orphan process: pid (3904) (MSBuild)
verify	Complete job	2026-12-29T16:21:02.1314935Z Terminate orphan process: pid (3068) (conhost)
verify	Complete job	2026-12-29T16:21:02.1446001Z Terminate orphan process: pid (2028) (VBCSCompiler)
verify	Complete job	2026-12-29T16:21:02.1594701Z Terminate orphan process: pid (5504) (conhost)
verify	Complete job	2026-12-29T16:21:02.1676037Z Terminate orphan process: pid (4024) (vctip)
verify	Complete job	2026-12-29T16:21:02.1780419Z Terminate orphan process: pid (1084) (mspdbsrv)
verify	Complete job	2026-12-29T16:21:02.1890868Z Terminate orphan process: pid (1448) (VBCSCompiler)
verify	Complete job	2026-12-29T16:21:02.2077609Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
publish	Set up job	﻿2026-12-29T16:21:23.9075775Z Current runner version: '2.338.2'
publish	Set up job	2026-12-29T16:21:23.9095157Z ##[group]Runner Image Provisioner
publish	Set up job	2026-12-29T16:21:23.9095886Z Hosted Compute Agent
publish	Set up job	2026-12-29T16:21:23.9096291Z Version: 20261207.648
publish	Set up job	2026-12-29T16:21:23.9096776Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
publish	Set up job	2026-12-29T16:21:23.9097707Z Build Date: 2026-12-07T12:11:09Z
publish	Set up job	2026-12-29T16:21:23.9098208Z Worker ID: {a085b73e-824b-46c2-8a49-39de76dea664}
publish	Set up job	2026-12-29T16:21:23.9098750Z Region: us-west-2
publish	Set up job	2026-12-29T16:21:23.9099137Z Cloud: AWS
publish	Set up job	2026-12-29T16:21:23.9099517Z ##[endgroup]
publish	Set up job	2026-12-29T16:21:23.9100573Z ##[group]Operating System
publish	Set up job	2026-12-29T16:21:23.9101004Z Ubuntu
publish	Set up job	2026-12-29T16:21:23.9101381Z 26.04.1
publish	Set up job	2026-12-29T16:21:23.9101738Z LTS
publish	Set up job	2026-12-29T16:21:23.9102085Z ##[endgroup]
publish	Set up job	2026-12-29T16:21:23.9102529Z ##[group]Runner Image
publish	Set up job	2026-12-29T16:21:23.9102944Z Image: ubuntu-26.04
publish	Set up job	2026-12-29T16:21:23.9103345Z Version: 20261214.36.1
publish	Set up job	2026-12-29T16:21:23.9104080Z Included Software: https://github.com/actions/runner-images/blob/ubuntu26/20261214.36/images/ubuntu/Ubuntu2604-Readme.md
publish	Set up job	2026-12-29T16:21:23.9105333Z Image Release: https://github.com/actions/runner-images/releases/tag/ubuntu26%2F20261214.36
publish	Set up job	2026-12-29T16:21:23.9106002Z ##[endgroup]
publish	Set up job	2026-12-29T16:21:23.9106772Z ##[group]GITHUB_TOKEN Permissions
publish	Set up job	2026-12-29T16:21:23.9108786Z Contents: write
publish	Set up job	2026-12-29T16:21:23.9109390Z Metadata: read
publish	Set up job	2026-12-29T16:21:23.9109776Z ##[endgroup]
publish	Set up job	2026-12-29T16:21:23.9111268Z Secret source: Actions
publish	Set up job	2026-12-29T16:21:23.9111933Z Cache mode: write
publish	Set up job	2026-12-29T16:21:23.9112396Z Prepare workflow directory
publish	Set up job	2026-12-29T16:21:23.9340415Z Prepare all required actions
publish	Set up job	2026-12-29T16:21:23.9391884Z Getting action download info
publish	Set up job	2026-12-29T16:21:24.3914080Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
publish	Set up job	2026-12-29T16:21:25.8201469Z Download action repository 'actions/download-artifact@v4' (SHA:d3f86a106a0bac45b974a628896c90dbdf5c8093)
publish	Set up job	2026-12-29T16:21:26.2185095Z Complete job name: publish
publish	Run actions/checkout@v4	﻿2026-12-29T16:21:26.2766423Z ##[group]Run actions/checkout@v4
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2767204Z with:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2767547Z   ref: main
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2767816Z   fetch-depth: 0
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2768092Z   repository: UNSA-studio/WKIC
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2770104Z   token: ***
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2770381Z   ssh-strict: true
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2770658Z   ssh-user: git
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2770931Z   persist-credentials: true
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2771208Z   clean: true
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2771512Z   sparse-checkout-cone-mode: true
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2771834Z   fetch-tags: false
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2772160Z   show-progress: true
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2772425Z   lfs: false
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2772664Z   submodules: false
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2772955Z   set-safe-directory: true
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2773282Z   allow-unsafe-pr-checkout: false
publish	Run actions/checkout@v4	2026-12-29T16:21:26.2773721Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3532082Z Syncing repository: UNSA-studio/WKIC
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3533314Z ##[group]Getting Git version info
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3533742Z Working directory is '/home/runner/work/WKIC/WKIC'
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3534449Z [command]/usr/bin/git version
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3534802Z git version 2.56.1
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3536497Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3550711Z Temporarily overriding HOME='/home/runner/work/_temp/131ad901-5327-492a-b264-12dedab2e514' before making global git config changes
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3551765Z Adding repository directory to the temporary git global config as a safe directory
publish	Run actions/checkout@v4	2026-12-29T16:21:26.3554994Z [command]/usr/bin/git config --global --add safe.directory /home/runner/work/WKIC/WKIC
publish	Run actions/checkout@v4	2026-12-29T16:21:26.4004355Z Deleting the contents of '/home/runner/work/WKIC/WKIC'
publish	Run actions/checkout@v4	2026-12-29T16:21:26.4005629Z ##[group]Initializing the repository
publish	Run actions/checkout@v4	2026-12-29T16:21:26.4006161Z [command]/usr/bin/git init /home/runner/work/WKIC/WKIC
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5152461Z hint: Using 'master' as the name for the initial branch. This default branch name
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5153271Z hint: will change to "main" in Git 3.0. To configure the initial branch name
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5154058Z hint: to use in all of your new repositories, which will suppress this warning,
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5154506Z hint: call:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5154788Z hint:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5155196Z hint: 	git config --global init.defaultBranch <name>
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5155666Z hint:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5156060Z hint: Names commonly chosen instead of 'master' are 'main', 'trunk' and
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5156595Z hint: 'development'. The just-created branch can be renamed via this command:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5157209Z hint:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5157488Z hint: 	git branch -m <name>
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5157800Z hint:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5158167Z hint: Disable this message with "git config set advice.defaultBranchName false"
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5178827Z Initialized empty Git repository in /home/runner/work/WKIC/WKIC/.git/
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5187332Z [command]/usr/bin/git remote add origin https://github.com/UNSA-studio/WKIC
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5253009Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5253947Z ##[group]Disabling automatic garbage collection
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5254641Z [command]/usr/bin/git config --local gc.auto 0
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5274277Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5275159Z ##[group]Setting up auth
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5279925Z [command]/usr/bin/git config --local --name-only --get-regexp core\.sshCommand
publish	Run actions/checkout@v4	2026-12-29T16:21:26.5301363Z [command]/usr/bin/git submodule foreach --recursive sh -c "git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :"
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9005539Z [command]/usr/bin/git config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9028083Z [command]/usr/bin/git submodule foreach --recursive sh -c "git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :"
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9206219Z [command]/usr/bin/git config --local --name-only --get-regexp ^includeIf\.gitdir:
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9228767Z [command]/usr/bin/git submodule foreach --recursive git config --local --show-origin --name-only --get-regexp remote.origin.url
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9400802Z [command]/usr/bin/git config --local http.https://github.com/.extraheader AUTHORIZATION: basic ***
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9427077Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9427713Z ##[group]Fetching the repository
publish	Run actions/checkout@v4	2026-12-29T16:21:26.9437284Z [command]/usr/bin/git -c protocol.version=2 fetch --prune --no-recurse-submodules origin +refs/heads/*:refs/remotes/origin/* +refs/tags/*:refs/tags/*
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5179733Z From https://github.com/UNSA-studio/WKIC
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5180454Z  * [new branch]      main       -> origin/main
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5185026Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5185715Z ##[group]Determining the checkout info
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5190490Z [command]/usr/bin/git branch --list --remote origin/main
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5210057Z   origin/main
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5212806Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5216026Z [command]/usr/bin/git sparse-checkout disable
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5290972Z [command]/usr/bin/git config --local --unset-all extensions.worktreeConfig
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5339509Z ##[group]Checking out the ref
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5342113Z [command]/usr/bin/git checkout --progress --force -B main refs/remotes/origin/main
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5459322Z Switched to a new branch 'main'
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5467003Z branch 'main' set up to track 'origin/main'.
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5470437Z ##[endgroup]
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5508839Z [command]/usr/bin/git log -1 --format=%H
publish	Run actions/checkout@v4	2026-12-29T16:21:27.5525089Z 6635e41ece44becac68185428cfd24c1d55026bf
publish	Run actions/download-artifact@v4	﻿2026-12-29T16:21:27.5699373Z ##[group]Run actions/download-artifact@v4
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5699731Z with:
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5699982Z   name: WinTP
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5700228Z   path: staging
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5700510Z   merge-multiple: false
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5700770Z   repository: UNSA-studio/WKIC
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5701077Z   run-id: 52561913483
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.5701425Z ##[endgroup]
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.6825850Z Downloading single artifact
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.6935555Z (node:2290) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
publish	Run actions/download-artifact@v4	2026-12-29T16:21:27.6936648Z (Use `node --trace-deprecation ...` to show where the warning was created)
publish	Run actions/download-artifact@v4	2026-12-29T16:21:28.0179121Z Preparing to download the following artifacts:
publish	Run actions/download-artifact@v4	2026-12-29T16:21:28.0180288Z - WinTP (ID: 18160898330, Size: 161640693, Expected Digest: sha256:5bd22adfb20fdda752a233ff4c2f1ca58b0829a4e3ef2943e9b606da3fb44a77)
publish	Run actions/download-artifact@v4	2026-12-29T16:21:28.3072407Z Redirecting to blob download url: https://productionresultssa7.blob.core.windows.net/actions-results/a7ffbeac-e36a-826b-9097-15326f0e7252/workflow-job-run-b0894044-7863-5d21-96c5-9bdeda8240f5/artifacts/68c5e05f9ae564a3223b923f1c81ba40ae4b5c145815a64949508f5dcadb30df.zip
publish	Run actions/download-artifact@v4	2026-12-29T16:21:28.3073530Z Starting download of artifact to: /home/runner/work/WKIC/WKIC/staging
publish	Run actions/download-artifact@v4	2026-12-29T16:21:28.6938714Z (node:2290) [DEP0005] DeprecationWarning: Buffer() is deprecated due to security and usability issues. Please use the Buffer.alloc(), Buffer.allocUnsafe(), or Buffer.from() methods instead.
publish	Run actions/download-artifact@v4	2026-12-29T16:21:54.9115419Z SHA256 digest of downloaded artifact is 5bd22adfb20fdda752a233ff4c2f1ca58b0829a4e3ef2943e9b606da3fb44a77
publish	Run actions/download-artifact@v4	2026-12-29T16:21:54.9116682Z Artifact download completed successfully.
publish	Run actions/download-artifact@v4	2026-12-29T16:21:54.9117270Z Total of 1 artifact(s) downloaded
publish	Run actions/download-artifact@v4	2026-12-29T16:21:54.9122645Z Download artifact has finished successfully
publish	Publish verified packages to dist/	﻿2026-12-29T16:21:54.9241386Z ##[group]Run set -euo pipefail
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9241904Z ^[[36;1mset -euo pipefail^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9242195Z ^[[36;1m(cd staging && sha256sum -c SHA256.txt)^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9242496Z ^[[36;1mmkdir -p dist^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9242842Z ^[[36;1mgit rm -q --ignore-unmatch dist/WindowsKeyboardIntegrityCheck.exe^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9243317Z ^[[36;1mrm -f dist/WinTP-Setup-x64.exe dist/WinTP-portable-x64.zip dist/SHA256.txt^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9243904Z ^[[36;1mcp staging/SHA256.txt staging/WinTP-Setup-x64.exe staging/WinTP-portable-x64.zip dist/^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9244334Z ^[[36;1m(cd dist && sha256sum -c SHA256.txt)^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9244695Z ^[[36;1mgit config user.name "github-actions[bot]"^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9245083Z ^[[36;1mgit config user.email "41898282+github-actions[bot]@users.noreply.github.com"^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9245747Z ^[[36;1mgit add -f dist/WinTP-Setup-x64.exe dist/WinTP-portable-x64.zip dist/SHA256.txt^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9246369Z ^[[36;1mif git diff --cached --quiet; then echo "dist unchanged"; exit 0; fi^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9247069Z ^[[36;1mgit commit -m "chore: publish WinTP packages [skip ci]"^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9247426Z ^[[36;1mfor attempt in 1 2 3; do^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9247721Z ^[[36;1m  git pull --rebase origin main^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9248061Z ^[[36;1m  if git push origin HEAD:main; then exit 0; fi^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9248384Z ^[[36;1m  sleep 3^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9248631Z ^[[36;1mdone^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:54.9249108Z ^[[36;1mexit 1^[[0m
publish	Publish verified packages to dist/	2026-12-29T16:21:55.4564024Z shell: /usr/bin/bash --noprofile --norc -e -o pipefail {0}
publish	Publish verified packages to dist/	2026-12-29T16:21:55.4564581Z ##[endgroup]
publish	Publish verified packages to dist/	2026-12-29T16:21:55.5152939Z WinTP-Setup-x64.exe: OK
publish	Publish verified packages to dist/	2026-12-29T16:21:55.5734282Z WinTP-portable-x64.zip: OK
publish	Publish verified packages to dist/	2026-12-29T16:21:55.5819295Z cp: target 'dist/': No such file or directory
publish	Publish verified packages to dist/	2026-12-29T16:21:55.5831378Z ##[error]Process completed with exit code 1.
publish	Post Run actions/checkout@v4	﻿2026-12-29T16:21:55.5940759Z Post job cleanup.
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6571826Z [command]/usr/bin/git version
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6604230Z git version 2.56.1
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6633642Z Temporarily overriding HOME='/home/runner/work/_temp/ff4f7ce9-6890-4bab-8e10-a7722dc7eb41' before making global git config changes
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6634523Z Adding repository directory to the temporary git global config as a safe directory
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6638209Z [command]/usr/bin/git config --global --add safe.directory /home/runner/work/WKIC/WKIC
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6671120Z [command]/usr/bin/git config --local --name-only --get-regexp core\.sshCommand
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6694783Z [command]/usr/bin/git submodule foreach --recursive sh -c "git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :"
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6878647Z [command]/usr/bin/git config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6904036Z http.https://github.com/.extraheader
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6907910Z [command]/usr/bin/git config --local --unset-all http.https://github.com/.extraheader
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.6927610Z [command]/usr/bin/git submodule foreach --recursive sh -c "git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :"
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.7130946Z [command]/usr/bin/git config --local --name-only --get-regexp ^includeIf\.gitdir:
publish	Post Run actions/checkout@v4	2026-12-29T16:21:55.7151727Z [command]/usr/bin/git submodule foreach --recursive git config --local --show-origin --name-only --get-regexp remote.origin.url
publish	Complete job	﻿2026-12-29T16:21:55.7440063Z Cleaning up orphan processes
publish	Complete job	2026-12-29T16:21:55.7717613Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/download-artifact@v4. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
