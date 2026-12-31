# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52908755944
05d419c1f08b31078f6179ca649e70aeaed47376
failure
verify	Set up job	﻿2026-12-31T05:28:34.8790502Z Current runner version: '2.338.2'
verify	Set up job	2026-12-31T05:28:34.8836479Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-31T05:28:34.8837370Z Hosted Compute Agent
verify	Set up job	2026-12-31T05:28:34.8837909Z Version: 20261207.648
verify	Set up job	2026-12-31T05:28:34.8838458Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-31T05:28:34.8839108Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-31T05:28:34.8839689Z Worker ID: {6a630e76-6978-4f03-9929-310ccce79237}
verify	Set up job	2026-12-31T05:28:34.8840331Z Region: centralus
verify	Set up job	2026-12-31T05:28:34.8840796Z Cloud: Azure
verify	Set up job	2026-12-31T05:28:34.8841244Z ##[endgroup]
verify	Set up job	2026-12-31T05:28:34.8842354Z ##[group]Operating System
verify	Set up job	2026-12-31T05:28:34.8842921Z Microsoft Windows Server 2022
verify	Set up job	2026-12-31T05:28:34.8843459Z 10.0.20348
verify	Set up job	2026-12-31T05:28:34.8843940Z Datacenter
verify	Set up job	2026-12-31T05:28:34.8844379Z ##[endgroup]
verify	Set up job	2026-12-31T05:28:34.8844850Z ##[group]Runner Image
verify	Set up job	2026-12-31T05:28:34.8845354Z Image: windows-2022
verify	Set up job	2026-12-31T05:28:34.8845848Z Version: 20261213.394.1
verify	Set up job	2026-12-31T05:28:34.8846803Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-31T05:28:34.8848640Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-31T05:28:34.8849492Z ##[endgroup]
verify	Set up job	2026-12-31T05:28:34.8850490Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-31T05:28:34.8853194Z Contents: read
verify	Set up job	2026-12-31T05:28:34.8853697Z Metadata: read
verify	Set up job	2026-12-31T05:28:34.8854162Z ##[endgroup]
verify	Set up job	2026-12-31T05:28:34.8856053Z Secret source: Actions
verify	Set up job	2026-12-31T05:28:34.8856861Z Cache mode: write
verify	Set up job	2026-12-31T05:28:34.8857597Z Prepare workflow directory
verify	Set up job	2026-12-31T05:28:34.9229925Z Prepare all required actions
verify	Set up job	2026-12-31T05:28:34.9303621Z Getting action download info
verify	Set up job	2026-12-31T05:28:35.2932916Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-31T05:28:35.3925540Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-31T05:28:35.8542899Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-31T05:28:35.9678724Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-31T05:28:36.3063540Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-31T05:28:36.4981702Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4983285Z with:
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4983855Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4984499Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4988769Z   token: ***
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4989344Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4989866Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4990447Z   clean: true
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4990986Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4991594Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4992111Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4992629Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4993171Z   lfs: false
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4993630Z   submodules: false
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4994131Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4994754Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-31T05:28:36.4995569Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:36.6410590Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:28:36.6412519Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-31T05:28:36.6413169Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T05:28:36.7228724Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-31T05:28:37.0652300Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-31T05:28:37.0701310Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:37.0717822Z Temporarily overriding HOME='D:\a\_temp\4ac89f0e-2c85-4057-a8a0-2a20f0f47199' before making global git config changes
verify	Run actions/checkout@v4	2026-12-31T05:28:37.0719472Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-31T05:28:37.0728058Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T05:28:37.1356083Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T05:28:37.1361529Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-31T05:28:37.1371209Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T05:28:37.2124764Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-31T05:28:37.2163412Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:28:37.2816728Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:37.2817744Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-31T05:28:37.2825739Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-31T05:28:37.3099489Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:37.3100369Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-31T05:28:37.3110652Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T05:28:37.3387623Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:28:38.7883326Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:28:38.8165148Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:28:39.2613398Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T05:28:39.2897602Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T05:28:39.7310752Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-31T05:28:39.7600034Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:39.7600802Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-31T05:28:39.7612106Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +05d419c1f08b31078f6179ca649e70aeaed47376:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1219816Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1221201Z  * [new ref]         05d419c1f08b31078f6179ca649e70aeaed47376 -> origin/main
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1256265Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1257824Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1259391Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1268339Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-31T05:28:43.1732887Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-31T05:28:43.2024055Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-31T05:28:43.2031528Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T05:28:44.1445667Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-31T05:28:44.1515507Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-31T05:28:44.1720383Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T05:28:44.2121309Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-31T05:28:44.2380684Z 05d419c1f08b31078f6179ca649e70aeaed47376
verify	Run actions/checkout@v4	2026-12-31T05:28:44.2412911Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-31T05:28:44.2421601Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T05:28:44.2704268Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:28:44.7191570Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:28:44.7465734Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:28:44.7519017Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T05:28:44.7807545Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T05:28:45.2558526Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T05:28:45.2841412Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T05:28:45.7373483Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-31T05:28:45.7725937Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:45.7726364Z with:
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:45.7726640Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:45.7726981Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:45.7727271Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:45.9278094Z (node:5820) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:45.9279038Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:46.0200530Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:47.5909781Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:47.7174662Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-31T05:28:48.7288220Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-31T05:28:48.8134958Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:48.8135402Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:48.8135673Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:48.8136138Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:48.8136416Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:48.8136738Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:48.9484065Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-31T05:28:49.4686390Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-31T05:28:49.4999947Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5000692Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5001363Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5001934Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5402152Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5402629Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5402920Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:28:49.5403267Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5459416Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5463030Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5465462Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5467827Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5470204Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5471692Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5475490Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5477603Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5479016Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5481181Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5482646Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.5485208Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6141435Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6148998Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6218656Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6220754Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6222595Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6224451Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6226153Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6227633Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6229306Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6230520Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6234587Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6235881Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6237946Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6238823Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6240025Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6241408Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6242859Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6291990Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6293534Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6294953Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6296045Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6298294Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6349671Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6439352Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6485651Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.6487967Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.7352901Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.7908509Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.7925851Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.7927673Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8097412Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8100347Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8133897Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8275504Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8276389Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8282400Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8283812Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8530497Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8578327Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8579381Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.8696023Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9119921Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9155242Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9265612Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9345707Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9350271Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9450367Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9451502Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9465765Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9468333Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9470691Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9473374Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9474394Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9476998Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9479416Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9481503Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9483798Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9784625Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9786051Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9789928Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9791897Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9793777Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9795294Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-31T05:29:10.9798625Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-31T05:29:11.1173256Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-31T05:29:11.1174426Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-31T05:29:11.1175219Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-31T05:29:11.1175942Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-31T05:29:11.1176622Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-31T05:29:11.1209657Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-31T05:29:11.1210169Z env:
verify	Portable native regression checks	2026-12-31T05:29:11.1210442Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-31T05:29:11.1210740Z ##[endgroup]
verify	Portable native regression checks	2026-12-31T05:29:15.1978501Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-31T05:29:16.4327838Z 
verify	Portable native regression checks	2026-12-31T05:29:20.6488176Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-31T05:29:25.9432029Z   lz4.c
verify	Portable native regression checks	2026-12-31T05:29:31.8583676Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-31T05:29:32.0561402Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-31T05:29:32.0918118Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0918850Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0919747Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0920564Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0921745Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0958435Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0958871Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0959201Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.0959544Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.4676824Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:32.4901120Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:37.3631291Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:29:39.1461138Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 346 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:09.5926197Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 31.07 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:10.0049607Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:12.9277375Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.2069455Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.5543597Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.6193016Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.6689857Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7264048Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7276170Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7276913Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7277495Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7279294Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7281252Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7281879Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7282428Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7283891Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7285669Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7286328Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7287045Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7288318Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7290113Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7290738Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:14.7291287Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:18.7791220Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:18.7859588Z   \\?\C:\Users\RUNNER~1\AppData\Local\Temp\lnk{05AEB109-DA8E-4412-838D-262BE1E13AF1}.tmp : manifest authoring error c1010001: Values of attribute "level" not equal in different manifest snippets.
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:18.7860463Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:18.7976743Z LINK : fatal error LNK1327: failure during running mt.exe [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:19.0569225Z ^[[31;1mException: ^[[0mD:\a\_temp\bd648987-cc9b-4eeb-a744-dec94601980b.ps1:4^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:19.0569995Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:19.0570644Z ^[[31;1m^[[0m^[[36;1m^[[36;1m   4 | ^[[0m if ($LASTEXITCODE -ne 0) { ^[[36;1mthrow 'WinTP build failed'^[[0m }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:19.0571424Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m                            ~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:19.0572263Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinTP build failed^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T05:30:19.0773716Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-31T05:30:19.0977857Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0978297Z with:
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0978606Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0978985Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0979342Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0979672Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0979956Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0980247Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0980566Z env:
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0980871Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.0981209Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.2794659Z (node:8080) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.2795465Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.2866337Z With the provided path, there will be 4 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.2870990Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.2872707Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.5881624Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.6114681Z (node:8080) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.7421375Z Uploaded bytes 2937
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.7849915Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.7851015Z SHA256 digest of uploaded artifact zip is b3dc7759ff761b0a370e99731433186daa956d2cf116644b9c2094e78ac03d77
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:19.7853089Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:20.1314718Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18306172739
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:20.1315697Z Artifact WinTP-verification has been successfully uploaded! Final size is 2937 bytes. Artifact ID is 18306172739
verify	Retain test logs and synthetic screenshots	2026-12-31T05:30:20.1323905Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52908755944/artifacts/18306172739
verify	Post Run actions/checkout@v4	﻿2026-12-31T05:30:20.1653225Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.3346666Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.3609943Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.3671531Z Temporarily overriding HOME='D:\a\_temp\8bfdc3b8-db57-4604-be50-65039fdeddf2' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.3672830Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.3685784Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.3986171Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.4275785Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.8998321Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-31T05:30:20.9286647Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T05:30:21.3686248Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-31T05:30:21.3972672Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-31T05:30:21.8456646Z Cleaning up orphan processes
verify	Complete job	2026-12-31T05:30:21.8864479Z Terminate orphan process: pid (7896) (MSBuild)
verify	Complete job	2026-12-31T05:30:21.9096353Z Terminate orphan process: pid (1872) (VBCSCompiler)
verify	Complete job	2026-12-31T05:30:21.9245652Z Terminate orphan process: pid (2772) (conhost)
verify	Complete job	2026-12-31T05:30:21.9349361Z Terminate orphan process: pid (1440) (vctip)
verify	Complete job	2026-12-31T05:30:21.9419553Z Terminate orphan process: pid (4180) (mspdbsrv)
verify	Complete job	2026-12-31T05:30:21.9480865Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
