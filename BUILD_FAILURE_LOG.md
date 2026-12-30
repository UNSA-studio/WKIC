# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52861812443
65f9d9af0dafd0e5c3aa921a56e91d1ea7ac1e96
failure
verify	Set up job	﻿2026-12-30T23:26:15.2125921Z Current runner version: '2.338.2'
verify	Set up job	2026-12-30T23:26:15.2167681Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-30T23:26:15.2168326Z Hosted Compute Agent
verify	Set up job	2026-12-30T23:26:15.2168739Z Version: 20261207.648
verify	Set up job	2026-12-30T23:26:15.2169170Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-30T23:26:15.2169702Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-30T23:26:15.2170189Z Worker ID: {bd3647d2-8bbd-4766-a71b-a3b698e69297}
verify	Set up job	2026-12-30T23:26:15.2170688Z Region: westus3
verify	Set up job	2026-12-30T23:26:15.2171103Z Cloud: Azure
verify	Set up job	2026-12-30T23:26:15.2171472Z ##[endgroup]
verify	Set up job	2026-12-30T23:26:15.2172431Z ##[group]Operating System
verify	Set up job	2026-12-30T23:26:15.2172874Z Microsoft Windows Server 2022
verify	Set up job	2026-12-30T23:26:15.2173296Z 10.0.20348
verify	Set up job	2026-12-30T23:26:15.2173697Z Datacenter
verify	Set up job	2026-12-30T23:26:15.2174055Z ##[endgroup]
verify	Set up job	2026-12-30T23:26:15.2174432Z ##[group]Runner Image
verify	Set up job	2026-12-30T23:26:15.2174838Z Image: windows-2022
verify	Set up job	2026-12-30T23:26:15.2175221Z Version: 20261213.394.1
verify	Set up job	2026-12-30T23:26:15.2176046Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-30T23:26:15.2177969Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-30T23:26:15.2178664Z ##[endgroup]
verify	Set up job	2026-12-30T23:26:15.2179468Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-30T23:26:15.2180989Z Contents: read
verify	Set up job	2026-12-30T23:26:15.2181438Z Metadata: read
verify	Set up job	2026-12-30T23:26:15.2181828Z ##[endgroup]
verify	Set up job	2026-12-30T23:26:15.2183446Z Secret source: Actions
verify	Set up job	2026-12-30T23:26:15.2184083Z Cache mode: write
verify	Set up job	2026-12-30T23:26:15.2184587Z Prepare workflow directory
verify	Set up job	2026-12-30T23:26:15.2440269Z Prepare all required actions
verify	Set up job	2026-12-30T23:26:15.2497269Z Getting action download info
verify	Set up job	2026-12-30T23:26:15.7535107Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-30T23:26:15.8595341Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-30T23:26:16.5161869Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-30T23:26:16.9338937Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-30T23:26:17.2330666Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-30T23:26:17.4217599Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4218786Z with:
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4219332Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4219987Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4225652Z   token: ***
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4226176Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4226711Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4227236Z   clean: true
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4227794Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4228446Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4228967Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4229502Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4230048Z   lfs: false
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4230566Z   submodules: false
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4231109Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4231759Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-30T23:26:17.4232601Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:17.5408419Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:26:17.5410287Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-30T23:26:17.5411015Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T23:26:17.6102655Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-30T23:26:17.9456558Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-30T23:26:17.9487995Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:17.9503177Z Temporarily overriding HOME='D:\a\_temp\0ea0ca4a-bdc5-4570-ad78-1f327ec90f32' before making global git config changes
verify	Run actions/checkout@v4	2026-12-30T23:26:17.9503874Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-30T23:26:17.9511771Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T23:26:18.0042433Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T23:26:18.0046711Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-30T23:26:18.0054029Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T23:26:18.0738632Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-30T23:26:18.0770999Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1341471Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1342050Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1349152Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1576589Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1577095Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1586305Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T23:26:18.1864770Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:26:19.5139271Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:26:19.5371141Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:26:19.9716344Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T23:26:19.9952207Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T23:26:20.4413436Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-30T23:26:20.4658286Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:20.4658767Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-30T23:26:20.4670843Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +65f9d9af0dafd0e5c3aa921a56e91d1ea7ac1e96:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T23:26:25.1657290Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T23:26:25.1683396Z  * [new ref]         65f9d9af0dafd0e5c3aa921a56e91d1ea7ac1e96 -> origin/main
verify	Run actions/checkout@v4	2026-12-30T23:26:25.1687751Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:25.1688181Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-30T23:26:25.1688653Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:25.1695703Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-30T23:26:25.2088994Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-30T23:26:25.2331162Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-30T23:26:25.2342221Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9024179Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9079970Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9224178Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9576045Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9785674Z 65f9d9af0dafd0e5c3aa921a56e91d1ea7ac1e96
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9812338Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-30T23:26:25.9819259Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T23:26:26.0045752Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:26:26.4411233Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:26:26.4623803Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:26:26.4653502Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T23:26:26.4897387Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T23:26:26.9404553Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T23:26:26.9696362Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T23:26:27.3965131Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-30T23:26:27.4260175Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.4260470Z with:
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.4260636Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.4260827Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.4260979Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.5560595Z (node:3200) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.5561228Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:27.6191940Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:28.8950996Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:28.9935612Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-30T23:26:29.8752504Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-30T23:26:29.9485747Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:29.9486042Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:29.9486224Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:29.9486412Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:29.9486574Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:29.9486789Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:30.0435612Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-30T23:26:30.5116334Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-30T23:26:30.5362008Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.5362532Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.5362995Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.5363418Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.6210961Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.6211293Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.6211503Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:30.6211720Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6409985Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6412123Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6413848Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6415591Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6417216Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6418726Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6420284Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6421899Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6423495Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6425194Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6426877Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.6428441Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7022280Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7026501Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7090947Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7092406Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7094087Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7096134Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7097753Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7099043Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7100807Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7102506Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7106158Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7107602Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7109649Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7111219Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7113276Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7115290Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7117288Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7143741Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7145887Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7147323Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7148773Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7150519Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7201205Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7291617Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7335221Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.7336782Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8127626Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8635028Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8641518Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8643551Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8787086Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8788176Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8807633Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8900758Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8902456Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8906104Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.8908040Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9095766Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9133671Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9135037Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9239478Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9568514Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9598632Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9795227Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9869117Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9873362Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9967645Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9969071Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9979700Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9981050Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9983035Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9984594Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9985959Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9987454Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9988786Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9990326Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:50.9991917Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0264188Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0264980Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0267235Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0268495Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0270137Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0272369Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-30T23:26:51.0273684Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-30T23:26:51.1337195Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-30T23:26:51.1338137Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-30T23:26:51.1338743Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-30T23:26:51.1339275Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-30T23:26:51.1339773Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-30T23:26:51.1371110Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-30T23:26:51.1371381Z env:
verify	Portable native regression checks	2026-12-30T23:26:51.1371546Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-30T23:26:51.1371749Z ##[endgroup]
verify	Portable native regression checks	2026-12-30T23:26:54.9088267Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-30T23:26:56.0843051Z 
verify	Portable native regression checks	2026-12-30T23:27:00.0912605Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-30T23:27:05.1195528Z   lz4.c
verify	Portable native regression checks	2026-12-30T23:27:10.7102879Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-30T23:27:10.8875736Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-30T23:27:10.9167465Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9168120Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9169084Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9170079Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9171563Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9219534Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9219990Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9220264Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:10.9220606Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:11.2340699Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:11.2541958Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:15.7741575Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:17.3775283Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 292 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:43.0805157Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 26.26 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:43.4298699Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:46.0369731Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.1247972Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.3898527Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.4223822Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.4617620Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5133944Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5141767Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5142248Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5142622Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5143871Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5145217Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5145658Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5146023Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5147125Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5148558Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5149029Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5149443Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5150461Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5151740Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5152165Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:47.5152522Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:50.7174285Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:27:59.2975702Z   WinTP.Hook -> D:\a\WKIC\WKIC\Hook\bin\x64\Release\net8.0\WinTP.Hook.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:12.4199885Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:13.4857542Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.6357718Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.6370842Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.6383680Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.6399939Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.7593917Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.7594698Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.7595916Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@9^@3^@d^@d^@2^@0^@4^@5^@f^@4^@5^@d^@4^@e^@d^@a^@b^@b^@2^@7^@5^@8^@d^@7^@1^@f^@e^@f^@3^@b^@5^@e^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.7596848Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.7597133Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:17.7597349Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6819972Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6820855Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6824627Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6827987Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6828220Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6828449Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6828784Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6829084Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6829356Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6829609Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6829917Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6830223Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6830475Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6830731Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6830988Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@9^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6831262Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6831589Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.6831887Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.9323408Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.9324169Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.9324545Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.9324835Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T23:28:18.9391100Z   ^@Published root resources.pri: 1352200 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-30T23:28:19.0468960Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0469427Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0469735Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0470474Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0471229Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0471609Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0472037Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0472506Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0472813Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0473056Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0473292Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0473576Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0474200Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0474945Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0475392Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0475778Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0506075Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0506350Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0506525Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T23:28:19.0506728Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-30T23:28:26.1213884Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-30T23:28:26.1214941Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-30T23:28:26.1244782Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-30T23:28:26.1245056Z env:
verify	Locate installer compiler	2026-12-30T23:28:26.1245371Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-30T23:28:26.1245577Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-30T23:28:26.3931023Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3931482Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3960583Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3960864Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3961029Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3961244Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3961403Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.3961563Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.6963300Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.9727330Z Consolidated 202 managed assemblies into DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.9772257Z Microsoft.CSharp.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WinUI.dll, mscorlib.dll, netstandard.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WindowsBase.dll, WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:26.9793217Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.1684583Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=AE6F68E7FBE78EAB647A3B107477BD55989072F8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.1823309Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.2949908Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.3219270Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.3466231Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.3710925Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.5765626Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.5766723Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.5768286Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.5769892Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.5771306Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.5772757Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.6963476Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.6963995Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.6965700Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.7993008Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.7994184Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8042855Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8044714Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8046846Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8048525Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8049462Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8050604Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8051685Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8052665Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8055724Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8057445Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8058946Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8060554Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8062080Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8063374Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8064589Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8066325Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8067727Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8069041Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8070265Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8071508Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8072893Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8074044Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8075469Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8076627Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8077680Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8078776Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8079819Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8080889Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:28.8082019Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1554125Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1572789Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1647437Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1658135Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1659714Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1661179Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1665146Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1666294Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1714421Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1715658Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1718924Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1720186Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1723953Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1725458Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1726916Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1728233Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1729390Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1730933Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1732370Z Parsing [Icons] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1733634Z Parsing [Icons] section, line 41
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1734953Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1736244Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1737532Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1738832Z Parsing [UninstallDelete] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1739984Z Parsing [Run] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1741435Z Parsing [Run] section, line 47
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1742900Z Parsing [Files] section, line 38
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1796769Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.1840254Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.2580934Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.2586068Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.2610667Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.2647914Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.2710326Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.2919613Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.6242988Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.6691830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.6696935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:29.7146769Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.4117027Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.5436672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.6467918Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.7312848Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.7720339Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.7756656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.8064664Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9002184Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9064355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9066603Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9087927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9607283Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9609254Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9611471Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9612814Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9614866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9617826Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:30.9660232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0158745Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0161018Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0168105Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0179435Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0196789Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0889002Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0896291Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0900963Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.0963638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.1291925Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.1320610Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.3492511Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.4011647Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.9522317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.9604174Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:31.9895751Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.0278585Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.0283502Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.0681140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.0904861Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1198800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1199842Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1212291Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1214251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1216424Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1218438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1221509Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1317547Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1519166Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1600695Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1602757Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1916860Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1918934Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1921275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1930875Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1932093Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1934921Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1937726Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1952560Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1955428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1958769Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1961555Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1964727Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1967645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1970066Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1973542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1975513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1977269Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1981959Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1984232Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.1986279Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2318888Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2320084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2322747Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2324181Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2327422Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2329851Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2332031Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2333887Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2336115Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.2338871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3129331Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3131902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3182078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3197104Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3296607Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3297664Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.3334124Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.4093152Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.4094933Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.4096460Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.4124925Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.4739136Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.5189496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.5629393Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.5640570Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:32.5690070Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.2302935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.2305546Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.2309405Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.2667785Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.2674941Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.2679244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.3072857Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8120778Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8124019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8124704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8126472Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8147761Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8193588Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8672491Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8673572Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8677038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8733989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.8734607Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9118468Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9122176Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9446317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9474326Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Hook.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9475180Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Hook.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9476595Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9483086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9836970Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:33.9837669Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1125649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1126387Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1126956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1128356Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1130970Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1132879Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1135073Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1582165Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1584326Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1586521Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1589668Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1591844Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1595263Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1597713Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1601023Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1603177Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1606915Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1608869Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1612356Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1614552Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1618058Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1620235Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1623606Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1625844Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1629319Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1631542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1635000Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1637233Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1640706Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1642967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1646278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1648509Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1651959Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1654063Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1657417Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1659621Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1663026Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.1665231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.2031033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.2035721Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.2743747Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.2764092Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.2771838Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3097735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3098869Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3499035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3501638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3524827Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3526706Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3528180Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3537056Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3546670Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3549842Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3560784Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3564122Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3569927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3578282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3584480Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3590385Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3599576Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3606586Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3610086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3613978Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3930509Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3934050Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:34.3938881Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0021091Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0022633Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0030250Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0035172Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0040028Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0044143Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0065605Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.0068128Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2002487Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2006630Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2016988Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2018612Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2021267Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2038457Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2064343Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2247766Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2322229Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2611887Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2621218Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2640115Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2642452Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2646374Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2651512Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.2659638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.3070490Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.3071782Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.3088602Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.3091643Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4076051Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4076924Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4079814Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4082414Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4084856Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4464967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4469049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4500289Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4505394Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4512265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4514665Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4528440Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4530729Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4536243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4896645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4911405Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4913385Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4940746Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4967571Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4969999Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4971767Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4974750Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.4982970Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5007560Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5009956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5337060Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5337909Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5348517Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5350606Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5356651Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5358929Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5368042Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5377332Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5385532Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5387880Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5404177Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5406265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.5805031Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.6943948Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.7323699Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.7339171Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.7369408Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.7389933Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.7392631Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8142799Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8153974Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8202577Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8603071Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8614596Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8629127Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8638533Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.8659399Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9054066Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9084576Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9514862Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9518905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9567674Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9583733Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9590392Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9595059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9604764Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9982519Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:35.9983828Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.0023859Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.0025947Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.0034314Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.0880451Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.0903214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4078447Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4468681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4475143Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4477478Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4489717Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4491967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4494277Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4496516Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4979766Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4980773Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4985932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4988207Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4990465Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4995956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.4998286Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5001867Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5004261Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5006609Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5016184Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5021544Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5023604Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5026030Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5028311Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5382635Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5383810Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5412759Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5414923Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5419516Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5421978Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5443243Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5453139Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5455596Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5458088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.5460469Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6306856Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6307806Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6309434Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6312360Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6314811Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6317727Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6320214Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6343708Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6346144Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6348789Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6351323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6761069Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6762259Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6764059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.6776983Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.7694330Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8120364Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8131712Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8140144Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8142310Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8186858Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8189271Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8191715Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8204402Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8206805Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8209200Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8211571Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8214109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8642735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8645076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8646966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8653227Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8655507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8658817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8661482Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8664767Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8667451Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8670076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8672631Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8675459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8678093Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8682901Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.8685179Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9080329Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9081965Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9084311Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9087633Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9089735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9093198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9095125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9098925Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9101010Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9104489Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9106657Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9110133Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9112340Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9115815Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9117980Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9121345Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9123609Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9126960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9129190Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9132618Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9134822Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9138308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9140539Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9144016Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9146238Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9149731Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9151924Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9155421Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9157584Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9161054Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9163226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9166513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9168759Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9172019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9174156Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9177580Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9179703Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9183100Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9431879Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9434383Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9436897Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9439432Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9441143Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9444866Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9447096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9451064Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9453207Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9456732Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9458884Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9461887Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9464061Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9467492Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9469716Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9473099Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9475320Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9478685Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9480877Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9484254Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9486434Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9489486Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9491590Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9494951Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9497117Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9500928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9503625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9504301Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9505113Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9505917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9509220Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9511361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9514803Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9517084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9520485Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9522926Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9526317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9528511Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9532428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9533330Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9537569Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9539733Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9543791Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9546031Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9549747Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9551948Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9555660Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9557847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9561987Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9564271Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9567902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9570061Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9573787Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9575950Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9579794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9581993Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9585735Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9771403Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9797023Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9800143Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9802387Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9805629Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9807779Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9811324Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9813542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9816962Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9819162Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9822592Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9824786Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9828258Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9830551Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9833919Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9836137Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9840090Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9842309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9845782Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9848016Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9851465Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9853673Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9857094Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9859325Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9862902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9864845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9869007Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9871227Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9874648Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9877035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9880344Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9882554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9885983Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9888198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9891621Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9893855Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9897568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9899040Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9902977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9905046Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9908418Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:36.9910660Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0097245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0098886Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0102195Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0104438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0107734Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0109999Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0113521Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0115664Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0119027Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0121282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0124170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0126332Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0129225Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.0666342Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5021384Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5021838Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5022045Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5022482Z Warning: Line 109, Column 20: [Hint] Support function "FileCopy" has been renamed. Use "CopyFile" instead.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5025159Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5026178Z Successful compile (8.813 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5027037Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:37.5099546Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:38.5726409Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:42.4208831Z consolidated folder: DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:42.6018466Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:42.6028558Z f6b35e22fa32a3ee6d842ebbb4f623b7fea93fc8df066b1cd43666a97bee629a  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T23:28:42.6029146Z 51f2c6decfac45518cefed9de5ef2bc54e207345892384fe3f45b3e28801ebe9  WinTP-portable-x64.zip
verify	Verify consolidated layout still launches	﻿2026-12-30T23:28:42.6388655Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6389136Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6389460Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6390171Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6390982Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'Consolidated layout smoke test timed out' }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6391391Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6391801Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6392270Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6392624Z ^[[36;1m  }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6392850Z ^[[36;1m  throw "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6393113Z ^[[36;1m}^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6423472Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6423760Z env:
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6423919Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.6424129Z ##[endgroup]
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9670896Z Unhandled exception. System.TypeLoadException: Could not load type 'StartupHook' from assembly 'WinTP.Hook, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null'.
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9673110Z    at System.Reflection.RuntimeAssembly.GetTypeCore(String typeName, ReadOnlySpan`1 nestedTypeNames, Boolean throwOnError, Boolean ignoreCase)
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9675331Z    at System.Reflection.TypeNameParser.GetType(String typeName, ReadOnlySpan`1 nestedTypeNames, String assemblyNameIfAny)
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9676734Z    at System.Reflection.TypeNameParser.Parse()
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9678064Z    at System.Reflection.TypeNameParser.GetType(String typeName, Boolean throwOnError, Boolean ignoreCase, Assembly topLevelAssembly)
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9679430Z    at System.StartupHookProvider.CallStartupHook(StartupHookNameOrPath startupHook)
verify	Verify consolidated layout still launches	2026-12-30T23:28:42.9681063Z    at System.StartupHookProvider.ProcessStartupHooks(String diagnosticStartupHooks)
verify	Verify consolidated layout still launches	2026-12-30T23:28:43.1246870Z ^[[31;1mException: ^[[0mD:\a\_temp\0e12b394-43f5-4a1b-8efc-e8cab0ae0ba9.ps1:10^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:43.1247561Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:43.1248261Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:43.1249201Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:43.1250141Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mConsolidated layout failed to start (-532462766)^[[0m
verify	Verify consolidated layout still launches	2026-12-30T23:28:43.1649023Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-30T23:28:43.1766889Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1767199Z with:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1767360Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1767594Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1767821Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1768002Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1768159Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1768321Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1768497Z env:
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1768651Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.1768854Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.3196240Z (node:1152) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.3197252Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.3301757Z With the provided path, there will be 22 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.3305679Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.3307033Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.6632005Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:43.7183457Z (node:1152) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.2505034Z Uploaded bytes 637902
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.3148015Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.3148811Z SHA256 digest of uploaded artifact zip is 1255d49c99145eb5ef0b424c6c7f6d3b44623a34bc839b6cc2c5d26b7eb0ea8d
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.3150801Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.6964695Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18286758896
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.6965608Z Artifact WinTP-verification has been successfully uploaded! Final size is 637902 bytes. Artifact ID is 18286758896
verify	Retain test logs and synthetic screenshots	2026-12-30T23:28:44.6973652Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52861812443/artifacts/18286758896
verify	Post Run actions/checkout@v4	﻿2026-12-30T23:28:44.7239120Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.8509294Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.8722325Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.8767951Z Temporarily overriding HOME='D:\a\_temp\7d3f96db-24bf-4a8e-b68d-ca40b452769d' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.8768617Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.8776646Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.9003609Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-30T23:28:44.9226262Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:28:45.3006922Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-30T23:28:45.3228592Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T23:28:45.7069236Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-30T23:28:45.7293453Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-30T23:28:46.1133186Z Cleaning up orphan processes
verify	Complete job	2026-12-30T23:28:46.1292250Z Terminate orphan process: pid (7800) (MSBuild)
verify	Complete job	2026-12-30T23:28:46.1432977Z Terminate orphan process: pid (2320) (conhost)
verify	Complete job	2026-12-30T23:28:46.1523400Z Terminate orphan process: pid (4296) (VBCSCompiler)
verify	Complete job	2026-12-30T23:28:46.1678705Z Terminate orphan process: pid (1400) (conhost)
verify	Complete job	2026-12-30T23:28:46.1738103Z Terminate orphan process: pid (6744) (vctip)
verify	Complete job	2026-12-30T23:28:46.1829079Z Terminate orphan process: pid (972) (mspdbsrv)
verify	Complete job	2026-12-30T23:28:46.1960049Z Terminate orphan process: pid (4884) (VBCSCompiler)
verify	Complete job	2026-12-30T23:28:46.2105060Z Terminate orphan process: pid (6536) (conhost)
verify	Complete job	2026-12-30T23:28:46.2189525Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
