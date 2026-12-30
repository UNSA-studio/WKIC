# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52856909791
298a23a44d774192e8a9f1484d0bc9300b6ce699
failure
verify	Set up job	﻿2026-12-30T22:53:24.0715359Z Current runner version: '2.338.2'
verify	Set up job	2026-12-30T22:53:24.0750813Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-30T22:53:24.0751398Z Hosted Compute Agent
verify	Set up job	2026-12-30T22:53:24.0751730Z Version: 20261207.648
verify	Set up job	2026-12-30T22:53:24.0752162Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-30T22:53:24.0752620Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-30T22:53:24.0753028Z Worker ID: {33815036-5dd6-4dca-8541-f3fc88ed2130}
verify	Set up job	2026-12-30T22:53:24.0753448Z Region: westus3
verify	Set up job	2026-12-30T22:53:24.0753760Z Cloud: Azure
verify	Set up job	2026-12-30T22:53:24.0754060Z ##[endgroup]
verify	Set up job	2026-12-30T22:53:24.0754874Z ##[group]Operating System
verify	Set up job	2026-12-30T22:53:24.0755275Z Microsoft Windows Server 2022
verify	Set up job	2026-12-30T22:53:24.0755661Z 10.0.20348
verify	Set up job	2026-12-30T22:53:24.0755996Z Datacenter
verify	Set up job	2026-12-30T22:53:24.0756294Z ##[endgroup]
verify	Set up job	2026-12-30T22:53:24.0756616Z ##[group]Runner Image
verify	Set up job	2026-12-30T22:53:24.0756981Z Image: windows-2022
verify	Set up job	2026-12-30T22:53:24.0757319Z Version: 20261213.394.1
verify	Set up job	2026-12-30T22:53:24.0757993Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-30T22:53:24.0759118Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-30T22:53:24.0759708Z ##[endgroup]
verify	Set up job	2026-12-30T22:53:24.0760368Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-30T22:53:24.0761998Z Contents: read
verify	Set up job	2026-12-30T22:53:24.0762343Z Metadata: read
verify	Set up job	2026-12-30T22:53:24.0762700Z ##[endgroup]
verify	Set up job	2026-12-30T22:53:24.0764187Z Secret source: Actions
verify	Set up job	2026-12-30T22:53:24.0764737Z Cache mode: write
verify	Set up job	2026-12-30T22:53:24.0765223Z Prepare workflow directory
verify	Set up job	2026-12-30T22:53:24.0987669Z Prepare all required actions
verify	Set up job	2026-12-30T22:53:24.1043765Z Getting action download info
verify	Set up job	2026-12-30T22:53:24.5709665Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-30T22:53:24.6509111Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-30T22:53:25.2958103Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-30T22:53:25.7135516Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-30T22:53:25.9590572Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-30T22:53:26.1102212Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1103272Z with:
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1103759Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1104350Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1108472Z   token: ***
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1108956Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1109430Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1109893Z   clean: true
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1110378Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1110935Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1111417Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1111906Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1112387Z   lfs: false
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1112833Z   submodules: false
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1113320Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1113901Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-30T22:53:26.1114578Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:26.2268947Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:53:26.2270655Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-30T22:53:26.2271272Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T22:53:26.2818254Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-30T22:53:26.5843811Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-30T22:53:26.5874140Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:26.5888615Z Temporarily overriding HOME='D:\a\_temp\3500692e-07ca-4ab4-b2c5-7febc2973129' before making global git config changes
verify	Run actions/checkout@v4	2026-12-30T22:53:26.5950519Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-30T22:53:26.5952501Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T22:53:26.6405236Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-30T22:53:26.6408902Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-30T22:53:26.6415370Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-30T22:53:26.7206835Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-30T22:53:26.7237822Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:53:26.7789704Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:26.7791233Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-30T22:53:26.7797286Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-30T22:53:26.8030201Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:26.8039579Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-30T22:53:26.8040524Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T22:53:26.8273700Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:53:28.0903237Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:53:28.1130383Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:53:28.5201244Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T22:53:28.5436767Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T22:53:28.9577080Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-30T22:53:28.9815435Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:28.9815960Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-30T22:53:28.9825328Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +298a23a44d774192e8a9f1484d0bc9300b6ce699:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T22:53:32.2686363Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-30T22:53:32.2686870Z  * [new ref]         298a23a44d774192e8a9f1484d0bc9300b6ce699 -> origin/main
verify	Run actions/checkout@v4	2026-12-30T22:53:32.2713261Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:32.2714199Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-30T22:53:32.2715807Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:32.2723311Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-30T22:53:32.3088452Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-30T22:53:32.3308779Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-30T22:53:32.3315850Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-30T22:53:32.9353909Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-30T22:53:32.9405280Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-30T22:53:32.9585846Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-30T22:53:32.9915709Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-30T22:53:33.0120040Z 298a23a44d774192e8a9f1484d0bc9300b6ce699
verify	Run actions/checkout@v4	2026-12-30T22:53:33.0147625Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-30T22:53:33.0154138Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-30T22:53:33.0382706Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:53:33.4495641Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:53:33.4697520Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:53:33.4728210Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-30T22:53:33.4960690Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-30T22:53:33.9195281Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-30T22:53:33.9449278Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-30T22:53:34.3711158Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-30T22:53:34.4011620Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.4011867Z with:
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.4012001Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.4012166Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.4012290Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.5239078Z (node:2472) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.5239851Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:34.5790925Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:35.9514068Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:36.0451627Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-30T22:53:36.9706921Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-30T22:53:37.0452723Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.0452954Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.0453102Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.0453264Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.0453406Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.0453555Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.1292525Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-30T22:53:37.5768806Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-30T22:53:37.6013202Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6013646Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6014005Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6014368Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6352937Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6353198Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6353361Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:37.6353523Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9577669Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9580701Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9582380Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9583593Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9584629Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9591492Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9592031Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9592572Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9592949Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9593403Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9593783Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:55.9594078Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0146953Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0148977Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0213800Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0214391Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0215314Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0215987Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0217434Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0217987Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0218918Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0219719Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0222075Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0223045Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0225562Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0226336Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0227110Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0228328Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0229155Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0253981Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0254511Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0255650Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0257694Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0258441Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0306144Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0394332Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0435983Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.0437152Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1239963Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1729374Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1732353Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1733525Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1879627Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1880190Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1898605Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.1999098Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2000035Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2000514Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2001387Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2160292Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2199962Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2201081Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2302176Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2553297Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2582132Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2713064Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2782929Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2784020Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2873365Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2874294Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2882029Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2883018Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2885035Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2886205Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2887273Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2888297Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2889496Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2890798Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.2892157Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3152869Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3153720Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3154923Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3155869Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3157243Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3158891Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-30T22:53:56.3159724Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-30T22:53:56.4289141Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-30T22:53:56.4289908Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-30T22:53:56.4290376Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-30T22:53:56.4290820Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-30T22:53:56.4291222Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-30T22:53:56.4318190Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-30T22:53:56.4318408Z env:
verify	Portable native regression checks	2026-12-30T22:53:56.4318542Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-30T22:53:56.4318711Z ##[endgroup]
verify	Portable native regression checks	2026-12-30T22:54:00.0131049Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-30T22:54:01.1694666Z 
verify	Portable native regression checks	2026-12-30T22:54:04.8642576Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-30T22:54:09.6648165Z   lz4.c
verify	Portable native regression checks	2026-12-30T22:54:14.8625316Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-30T22:54:15.0372110Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-30T22:54:15.0656790Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0657155Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0657598Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0658060Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0658753Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0686065Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0686290Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0686452Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.0686616Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.3426980Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:15.3625933Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:19.6898441Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:46.7377658Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 26.04 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:47.0597449Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:49.5896333Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.5106829Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.7433754Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.7850677Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8471369Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8956617Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8963540Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8963932Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8964226Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8965411Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8966478Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8966811Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8967090Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8967902Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8968988Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8969364Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8969665Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8970390Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8971359Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8971688Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:50.8971977Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:54:53.8055414Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:15.1476281Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:15.9851190Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.0869019Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.0882747Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.0895317Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.0909901Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.2040166Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.2040771Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.2041417Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@8^@7^@f^@0^@f^@e^@f^@6^@9^@c^@0^@0^@4^@4^@9^@d^@a^@7^@a^@8^@c^@e^@b^@5^@9^@a^@e^@2^@d^@b^@b^@b^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.2041936Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.2042165Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.2042413Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9206055Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9206545Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9210193Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9213484Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9213678Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9213854Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9214108Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9214344Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9214562Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9214774Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9215059Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9215335Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9215542Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9215754Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9216001Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@9^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9216285Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9216516Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:20.9216779Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:21.0383637Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:21.0384118Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:21.0384392Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:21.0384615Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-30T22:55:21.0450262Z   ^@Published root resources.pri: 1352200 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-30T22:55:21.1561324Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1561690Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1561927Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1562330Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1562772Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1563108Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1563402Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1563745Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1564013Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1564188Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1564406Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1564641Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1565147Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1565756Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1566125Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1566438Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1593980Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1594213Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1594348Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-30T22:55:21.1594512Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-30T22:55:27.8670653Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-30T22:55:27.8671878Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-30T22:55:27.8701205Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-30T22:55:27.8701518Z env:
verify	Locate installer compiler	2026-12-30T22:55:27.8701706Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-30T22:55:27.8701937Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-30T22:55:28.0954994Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0955347Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0981085Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0981287Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0981421Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0981579Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0981703Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.0981830Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.3329352Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.5141774Z Consolidated 204 managed assemblies into DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.5196697Z Microsoft.CSharp.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WinUI.dll, mscorlib.dll, netstandard.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.CoreLib.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WindowsBase.dll, WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:28.5221295Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.5954794Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=4D4DA625306F7016331F1083DF78AABA17C38CBB
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.6097243Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.7343765Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.7698882Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.7887084Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.8166436Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.9449654Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.9450177Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.9451576Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.9452887Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.9453796Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:29.9454559Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.0543238Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.0544043Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.0544807Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1531645Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1532285Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1581363Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1582263Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1583266Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1584398Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1585395Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1587866Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1589023Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1590046Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1593408Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1595324Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1596050Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1597393Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1598767Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1599879Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1600912Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1602058Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1603002Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1604083Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1605181Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1606367Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1607458Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1608517Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1609550Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1610593Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1611774Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1612889Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1613926Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1614959Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.1616346Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4788753Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4808352Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4881932Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4893365Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4894594Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4945197Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4945502Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4945708Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4957239Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4958838Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4960010Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4961334Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4964900Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4966269Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4967845Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4968598Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4969969Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4971566Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4972528Z Parsing [Icons] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4973746Z Parsing [Icons] section, line 41
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4974719Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4976375Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4977322Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4978313Z Parsing [UninstallDelete] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4979315Z Parsing [Run] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4980255Z Parsing [Run] section, line 47
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.4981589Z Parsing [Files] section, line 38
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5026343Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5064599Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5785729Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5792096Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5813361Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5835789Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5875798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.5984392Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.8939247Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.9300185Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.9303180Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:30.9673253Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.5264818Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.6327317Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.7221239Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.7987756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.8339588Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.8363945Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.8635198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9389723Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9430632Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9431518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9449946Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9819753Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9821435Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9822309Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9823791Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9825022Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9825878Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:31.9864438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0253190Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0253715Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0258895Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0269132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0284550Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0905038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0909170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0912016Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.0945426Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.1236650Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.1253589Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.3072179Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.3425882Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.7874087Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.7929923Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.8162042Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.8491476Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.8492872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.8817994Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9005969Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9257807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9258556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9264057Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9265360Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9266548Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9267922Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9270238Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9314301Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9501123Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9553564Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9554787Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9833075Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9833756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9834473Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9841048Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9841910Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9843682Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9845408Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9858494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9860400Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9862507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9864871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9866839Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9868614Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9870010Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9871365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9873204Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9874392Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9878085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9879883Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:32.9880938Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0180109Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0180804Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0182136Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0183290Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0185038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0186638Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0188536Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0189731Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0191256Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0193494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0853126Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0853847Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0880942Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0890762Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0995062Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.0995713Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.1021324Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.1673098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.1673817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.1674315Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.1693701Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.2213827Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.2588405Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.2957572Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.2964862Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.3001036Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.8455019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.8455972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.8458748Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.8749257Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.8752984Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.8756249Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9081464Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9082009Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9082480Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9092001Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9307953Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9331238Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9332251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9335411Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9719927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9720379Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9786270Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:33.9788454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.0094681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.0112291Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.0116238Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.0415320Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.0415807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1462802Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1464217Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1465431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1466221Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1467135Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1467762Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1468662Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1856965Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1857545Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1858614Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1861386Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1862521Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1865630Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1866689Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1869616Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1870649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1873996Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1874905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1878098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1879233Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1882401Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1883390Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1886902Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1888039Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1891245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1892644Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1895923Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1896874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1900068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1901097Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1904358Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1905354Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1908681Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1910148Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1913013Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1914209Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1917268Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.1918836Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.2250624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.2251509Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.2864754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.2877981Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.2882541Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3134510Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3135310Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3468549Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3469287Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3476098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3478672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3480803Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3486193Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3491820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3493990Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3500365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3502439Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3505474Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3510037Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3513302Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3516285Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3520739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3791193Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3791920Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3793841Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3802107Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3805068Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.3808444Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8875636Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8876662Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8880145Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8883056Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8886125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8888246Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8898500Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:34.8900692Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0473008Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0474813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0481776Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0482803Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0484659Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0496998Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0640850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0655026Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0947690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0952777Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0959267Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0971020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0972641Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0975402Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0978617Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.0983759Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.1343879Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.1345306Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.1356138Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.1357544Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2502223Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2503085Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2504458Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2506363Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2507116Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2532202Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2535244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2555451Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2558828Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2563284Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2564819Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2894906Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2895718Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2898498Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2900323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2908618Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2910063Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2931845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2956128Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2957663Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2959525Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2961711Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.2968499Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3292648Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3293631Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3296365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3297911Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3304582Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3306352Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3309935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3311305Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3317132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3322857Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3328173Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3329691Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3339574Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3340767Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.3683871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.4646745Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.4940323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.4950302Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.4968550Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.4978094Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.4979786Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.5603209Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.5610558Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.5975739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6004245Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6011419Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6020542Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6026611Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6040704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6387563Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6406532Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6773490Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6775438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6806860Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6816934Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6821821Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6825558Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.6833732Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.7183590Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.7184507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.7209909Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.7210725Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:35.7216388Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.1538216Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.2354140Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.2367884Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5028113Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5390404Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5393765Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5396076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5403864Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5405281Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5407154Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5408904Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5801756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5802404Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5806021Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5807212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5809312Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5814024Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5816153Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5818953Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5822978Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5824937Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5826706Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5834933Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5839494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5841012Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5843049Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.5844822Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6158775Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6159504Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6177266Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6178441Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6181926Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6183000Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6197696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6204088Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6205877Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6207055Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6209350Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6912554Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6913538Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6914362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6915428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6917718Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6919859Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6921241Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6932741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6933813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6936231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.6937272Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.7282490Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.7283161Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.7283706Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.7295917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8065235Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8422813Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8429339Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8435078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8436390Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8464696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8466426Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8467663Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8476872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8478076Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8480074Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8481502Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8483484Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8850405Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8851156Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8851807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8856680Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8858545Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8860692Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8862251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8864582Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8865942Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8867996Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8869466Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8871687Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8872886Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8875785Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.8877031Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9205066Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9205759Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9206705Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9209308Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9210429Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9212913Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9214075Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9216664Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9217841Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9220382Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9221556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9223977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9225253Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9227848Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9229053Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9231529Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9232659Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9235306Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9236462Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9239061Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9240251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9242895Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9244094Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9247001Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9248102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9250769Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9252098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9254841Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9255929Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9258487Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9259719Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9262231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9263365Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9266006Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9267130Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9269692Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9270888Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9273498Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9274654Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9509624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9510234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9512189Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9513900Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9516133Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9517288Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9519850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9521035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9523650Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9524724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9527164Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9528198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9531760Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9532921Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9535572Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9536614Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9539263Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9540251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9542826Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9543898Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9546354Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9547364Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9549928Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9551015Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9553477Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9554716Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9555472Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9555968Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9556447Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9558898Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9560012Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9562738Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9563973Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9566460Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9567574Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9570178Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9572234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9574697Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9575447Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9577668Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9578923Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9581694Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9582599Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9585096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9586287Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9588880Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9590501Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9592843Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9594092Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9596616Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9597871Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9600521Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9601656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9604331Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9605567Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9608095Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9609254Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9789178Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9790446Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9792176Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9795265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9796247Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9799579Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9801034Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9803956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9805180Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9808174Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9809814Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9812625Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9814105Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9816837Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9818015Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9821240Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9822742Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9825699Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9826600Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9829719Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9831186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9834167Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9835216Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9838439Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9839420Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9842624Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9843704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9846999Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9848002Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9851170Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9852073Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9855748Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9857190Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9860096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9861305Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9864166Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9866460Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9869136Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9870741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9873354Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:36.9874540Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0048575Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0049840Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0052029Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0053416Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0055699Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0056933Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0059391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0060561Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0063078Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0064192Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0066342Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0067462Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0069724Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.0524135Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5630326Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5630768Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5631808Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5632132Z Warning: Line 109, Column 20: [Hint] Support function "FileCopy" has been renamed. Use "CopyFile" instead.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5633916Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5634317Z Successful compile (7.516 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5634777Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:37.5717262Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:38.5285772Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:41.8376634Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:41.8395822Z 2c0e34d477428d8791cabffbcf7962df559e77bd354c0924194e2f965fa350e9  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-30T22:55:41.8396885Z 0416746230407e8f2ccebff05732f6d3dfb4de8d44feebe02363953ef530f0a6  WinTP-portable-x64.zip
verify	Verify consolidated layout still launches	﻿2026-12-30T22:55:41.8776569Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8777161Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8777566Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8778217Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8778967Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'Consolidated layout smoke test timed out' }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8779493Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8779920Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt') {^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8780450Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8780856Z ^[[36;1m  }^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8781141Z ^[[36;1m  throw "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8781516Z ^[[36;1m}^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8819190Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8819417Z env:
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8819552Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify consolidated layout still launches	2026-12-30T22:55:41.8819710Z ##[endgroup]
verify	Verify consolidated layout still launches	2026-12-30T22:55:42.2983281Z ^[[31;1mException: ^[[0mD:\a\_temp\b2ae85b5-32af-4e72-9320-be078c836146.ps1:10^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:42.2983877Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:42.2984236Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:42.2984673Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:42.2985121Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mConsolidated layout failed to start (-2147450743)^[[0m
verify	Verify consolidated layout still launches	2026-12-30T22:55:42.3403400Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-30T22:55:42.3514861Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3515103Z with:
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3515229Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3515418Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3515603Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3515743Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3515868Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3516011Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3516153Z env:
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3516273Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.3516424Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.4792730Z (node:7332) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.4793205Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.4876648Z With the provided path, there will be 20 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.4880420Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.4881555Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.8214378Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:42.8705714Z (node:7332) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.3637207Z Uploaded bytes 637415
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.4197553Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.4198128Z SHA256 digest of uploaded artifact zip is e4e386f222b4311fdc8c79620e55f54776b5daad2a900131409d88d20d2c6192
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.4199906Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.7680285Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18284048697
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.7681154Z Artifact WinTP-verification has been successfully uploaded! Final size is 637415 bytes. Artifact ID is 18284048697
verify	Retain test logs and synthetic screenshots	2026-12-30T22:55:43.7689096Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52856909791/artifacts/18284048697
verify	Post Run actions/checkout@v4	﻿2026-12-30T22:55:43.7945787Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9074271Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9289556Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9331088Z Temporarily overriding HOME='D:\a\_temp\91c50f04-62c3-40fc-b67d-0c11a13c08e1' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9331619Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9339310Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9578976Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-30T22:55:43.9816422Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T22:55:44.3680155Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-30T22:55:44.3900443Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-30T22:55:44.7596740Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-30T22:55:44.7819935Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-30T22:55:45.1658731Z Cleaning up orphan processes
verify	Complete job	2026-12-30T22:55:45.1772448Z Terminate orphan process: pid (7296) (MSBuild)
verify	Complete job	2026-12-30T22:55:45.1867747Z Terminate orphan process: pid (2632) (conhost)
verify	Complete job	2026-12-30T22:55:45.1938211Z Terminate orphan process: pid (7944) (VBCSCompiler)
verify	Complete job	2026-12-30T22:55:45.2014741Z Terminate orphan process: pid (5076) (conhost)
verify	Complete job	2026-12-30T22:55:45.2089158Z Terminate orphan process: pid (6512) (vctip)
verify	Complete job	2026-12-30T22:55:45.2184593Z Terminate orphan process: pid (2860) (mspdbsrv)
verify	Complete job	2026-12-30T22:55:45.2352351Z Terminate orphan process: pid (4808) (VBCSCompiler)
verify	Complete job	2026-12-30T22:55:45.2483395Z Terminate orphan process: pid (4876) (conhost)
verify	Complete job	2026-12-30T22:55:45.2547494Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
