# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52904385367
a35e6038f99ac28087d8ec3dd4438fccdde48f9e
failure
verify	Set up job	﻿2026-12-31T04:52:22.8522570Z Current runner version: '2.338.2'
verify	Set up job	2026-12-31T04:52:22.8555437Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-31T04:52:22.8555956Z Hosted Compute Agent
verify	Set up job	2026-12-31T04:52:22.8556278Z Version: 20261207.648
verify	Set up job	2026-12-31T04:52:22.8556591Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-31T04:52:22.8556967Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-31T04:52:22.8557353Z Worker ID: {f6d418a2-c817-4719-a8cb-20ade00f37ea}
verify	Set up job	2026-12-31T04:52:22.8557702Z Region: eastus2
verify	Set up job	2026-12-31T04:52:22.8557982Z Cloud: Azure
verify	Set up job	2026-12-31T04:52:22.8558248Z ##[endgroup]
verify	Set up job	2026-12-31T04:52:22.8558883Z ##[group]Operating System
verify	Set up job	2026-12-31T04:52:22.8559221Z Microsoft Windows Server 2022
verify	Set up job	2026-12-31T04:52:22.8559535Z 10.0.20348
verify	Set up job	2026-12-31T04:52:22.8559804Z Datacenter
verify	Set up job	2026-12-31T04:52:22.8560063Z ##[endgroup]
verify	Set up job	2026-12-31T04:52:22.8560335Z ##[group]Runner Image
verify	Set up job	2026-12-31T04:52:22.8560635Z Image: windows-2022
verify	Set up job	2026-12-31T04:52:22.8560939Z Version: 20261213.394.1
verify	Set up job	2026-12-31T04:52:22.8561485Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-31T04:52:22.8563415Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-31T04:52:22.8564193Z ##[endgroup]
verify	Set up job	2026-12-31T04:52:22.8565058Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-31T04:52:22.8566472Z Contents: read
verify	Set up job	2026-12-31T04:52:22.8566915Z Metadata: read
verify	Set up job	2026-12-31T04:52:22.8567372Z ##[endgroup]
verify	Set up job	2026-12-31T04:52:22.8568753Z Secret source: Actions
verify	Set up job	2026-12-31T04:52:22.8569460Z Cache mode: write
verify	Set up job	2026-12-31T04:52:22.8569965Z Prepare workflow directory
verify	Set up job	2026-12-31T04:52:22.8774745Z Prepare all required actions
verify	Set up job	2026-12-31T04:52:22.8822413Z Getting action download info
verify	Set up job	2026-12-31T04:52:23.1693703Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-31T04:52:23.2389776Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-31T04:52:23.4269941Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-31T04:52:23.5239711Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-31T04:52:23.7700050Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-31T04:52:23.8948322Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8949054Z with:
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8949270Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8949523Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8951545Z   token: ***
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8951745Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8951952Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8952156Z   clean: true
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8952365Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8952619Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8952824Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8953036Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8953249Z   lfs: false
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8953441Z   submodules: false
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8953655Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8953921Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-31T04:52:23.8954258Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:23.9878570Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:52:23.9928676Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-31T04:52:23.9929200Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T04:52:24.0354992Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3125103Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3148499Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3160062Z Temporarily overriding HOME='D:\a\_temp\52af732d-8806-4bab-b99a-d66079efe18c' before making global git config changes
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3160810Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3167136Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3601956Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3605076Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-31T04:52:24.3610449Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4134582Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4155975Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4618164Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4618642Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4624017Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4801360Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4801779Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4808573Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T04:52:24.4986199Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:52:25.5718728Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:52:25.5901948Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:52:25.9295593Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T04:52:25.9477509Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T04:52:26.2581349Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-31T04:52:26.2784937Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:26.2785292Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-31T04:52:26.2792582Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +a35e6038f99ac28087d8ec3dd4438fccdde48f9e:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4326222Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4327010Z  * [new ref]         a35e6038f99ac28087d8ec3dd4438fccdde48f9e -> origin/main
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4347186Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4347637Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4349213Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4357591Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4674445Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4862608Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-31T04:52:31.4869612Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T04:52:32.0355546Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-31T04:52:32.0403847Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-31T04:52:32.0572554Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:52:32.0894394Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-31T04:52:32.1068389Z a35e6038f99ac28087d8ec3dd4438fccdde48f9e
verify	Run actions/checkout@v4	2026-12-31T04:52:32.1091023Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-31T04:52:32.1096104Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T04:52:32.1287087Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:52:32.4482804Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:52:32.4652145Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:52:32.4671998Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:52:32.4853863Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:52:32.8081445Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T04:52:32.8263843Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T04:52:33.1530424Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-31T04:52:33.1763586Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.1763800Z with:
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.1763911Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.1764029Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.1764128Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.2727444Z (node:7236) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.2728004Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:33.3186232Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:34.3209455Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:34.4005437Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-31T04:52:35.0259655Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-31T04:52:35.0993977Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.0994227Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.0994360Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.0994494Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.0994605Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.0994741Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.1716916Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:52:35.5382096Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-31T04:52:35.5601222Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5601587Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5601891Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5602182Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5900072Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5900274Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5900406Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:35.5900540Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3356268Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3357781Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3358926Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3359989Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3361096Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3361845Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3362668Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3363172Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3364384Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3366068Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3367081Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3368045Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3843614Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3849899Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3895776Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3896995Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3897922Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3898829Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3899795Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3900523Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3901246Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3901955Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3903993Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3904708Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3906129Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3906766Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3907497Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3908206Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3908877Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3937087Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3937956Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3938762Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3939428Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3940169Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.3978691Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.4054232Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.4094342Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.4095322Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.4773630Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5178573Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5185586Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5186415Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5348875Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5349708Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5363374Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5493457Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5494061Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5497257Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5498024Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5647215Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5683764Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5684674Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5766494Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.5990790Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6012545Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6080818Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6143967Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6148287Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6222678Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6224076Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6232915Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6233895Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6235805Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6237388Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6238594Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6239973Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6241158Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6242127Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6243129Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6470838Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6471812Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6473860Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6474625Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6475546Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6477286Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:52:51.6477970Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-31T04:52:51.7674570Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-31T04:52:51.7675201Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-31T04:52:51.7675611Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-31T04:52:51.7675992Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-31T04:52:51.7676338Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-31T04:52:51.7698760Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-31T04:52:51.7698936Z env:
verify	Portable native regression checks	2026-12-31T04:52:51.7699045Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-31T04:52:51.7699179Z ##[endgroup]
verify	Portable native regression checks	2026-12-31T04:52:54.8174098Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-31T04:52:55.7587906Z 
verify	Portable native regression checks	2026-12-31T04:52:58.8285686Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-31T04:53:02.9100198Z   lz4.c
verify	Portable native regression checks	2026-12-31T04:53:07.3541483Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-31T04:53:07.4975961Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-31T04:53:07.5224764Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5225068Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5225451Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5225848Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5226435Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5248796Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5248975Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5249097Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.5249230Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.7502219Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:07.7655303Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:11.3271421Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:12.5938173Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 228 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:45.7842561Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 33.62 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:46.3328042Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:48.4142481Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.1736483Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.3680009Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4051645Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4380808Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4774540Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4780855Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4781211Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4781464Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4782431Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4783365Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4783671Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4783919Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4784750Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4785760Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4786088Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4786370Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4787155Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4788055Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4788344Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:49.4788590Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:52.0420170Z   WinARP.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinARP.exe
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:53:58.9202605Z   WinTP.Hook -> D:\a\WKIC\WKIC\Hook\bin\x64\Release\net8.0\WinTP.Hook.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:09.9255178Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:10.6534837Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.2278643Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.2292588Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.2307467Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.2321033Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.3236144Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.3236589Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.3237155Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@0^@3^@d^@3^@5^@f^@7^@a^@8^@7^@c^@c^@4^@3^@9^@e^@8^@9^@9^@0^@6^@9^@5^@1^@0^@5^@0^@0^@5^@c^@8^@8^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.3237637Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.3237856Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.3238083Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9613472Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9613893Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9618819Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9620663Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9620755Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9620840Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9620978Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9621190Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9621370Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9621540Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9621693Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9621858Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9621987Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@1^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9622120Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9622262Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@9^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9622407Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9622542Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:14.9622677Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:15.1125793Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:15.1126284Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:15.1126507Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:15.1126726Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:54:15.1185415Z   ^@Published root resources.pri: 1352200 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-31T04:54:15.2210397Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2210695Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2210894Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2211394Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2211923Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2212194Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2212498Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2212829Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2213046Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2213218Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2213385Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2213581Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2214022Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2214544Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2214859Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2215131Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2237930Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2238119Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2238237Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-31T04:54:15.2238376Z ##[endgroup]
verify	Locate installer compiler	﻿2026-12-31T04:54:21.6224639Z ##[group]Run if (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }
verify	Locate installer compiler	2026-12-31T04:54:21.6225372Z ^[[36;1mif (!(Test-Path "${env:ProgramFiles(x86)}/Inno Setup 6/ISCC.exe")) { choco install innosetup --yes --no-progress; if ($LASTEXITCODE -ne 0) { throw 'Inno Setup installation failed' } }^[[0m
verify	Locate installer compiler	2026-12-31T04:54:21.6249680Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Locate installer compiler	2026-12-31T04:54:21.6249871Z env:
verify	Locate installer compiler	2026-12-31T04:54:21.6250129Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Locate installer compiler	2026-12-31T04:54:21.6250269Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	﻿2026-12-31T04:54:21.8498841Z ##[group]Run ./packaging/Package.ps1 -PublishPath artifacts/publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8499166Z ^[[36;1m./packaging/Package.ps1 -PublishPath artifacts/publish^[[0m
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8521597Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8521772Z env:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8521890Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8522030Z   SIGNING_PFX: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8522139Z   SIGNING_PASSWORD: 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:21.8522249Z ##[endgroup]
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:22.0640903Z payload=D:\a\WKIC\WKIC\artifacts\publish
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:22.2469434Z Consolidated 202 managed assemblies into DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:22.2501543Z Microsoft.CSharp.dll, Microsoft.Graphics.Imaging.Projection.dll, Microsoft.InteractiveExperiences.Projection.dll, Microsoft.ML.OnnxRuntime.dll, Microsoft.Security.Authentication.OAuth.Projection.dll, Microsoft.VisualBasic.Core.dll, Microsoft.VisualBasic.dll, Microsoft.Web.WebView2.Core.Projection.dll, Microsoft.Win32.Primitives.dll, Microsoft.Win32.Registry.dll, Microsoft.Windows.AI.ContentSafety.Projection.dll, Microsoft.Windows.AI.Foundation.Projection.dll, Microsoft.Windows.AI.Imaging.Projection.dll, Microsoft.Windows.AI.MachineLearning.Projection.dll, Microsoft.Windows.AI.Projection.dll, Microsoft.Windows.AI.Text.Projection.dll, Microsoft.Windows.ApplicationModel.Background.Projection.dll, Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll, Microsoft.Windows.ApplicationModel.Resources.Projection.dll, Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll, Microsoft.Windows.AppLifecycle.Projection.dll, Microsoft.Windows.AppNotifications.Builder.Projection.dll, Microsoft.Windows.AppNotifications.Projection.dll, Microsoft.Windows.BadgeNotifications.Projection.dll, Microsoft.Windows.Foundation.Projection.dll, Microsoft.Windows.Management.Deployment.Projection.dll, Microsoft.Windows.Media.Capture.Projection.dll, Microsoft.Windows.PushNotifications.Projection.dll, Microsoft.Windows.SDK.NET.dll, Microsoft.Windows.Security.AccessControl.Projection.dll, Microsoft.Windows.Storage.Pickers.Projection.dll, Microsoft.Windows.Storage.Projection.dll, Microsoft.Windows.System.Power.Projection.dll, Microsoft.Windows.System.Projection.dll, Microsoft.Windows.Widgets.Projection.dll, Microsoft.WindowsAppRuntime.Bootstrap.Net.dll, Microsoft.WinUI.dll, mscorlib.dll, netstandard.dll, System.AppContext.dll, System.Buffers.dll, System.CodeDom.dll, System.Collections.Concurrent.dll, System.Collections.dll, System.Collections.Immutable.dll, System.Collections.NonGeneric.dll, System.Collections.Specialized.dll, System.ComponentModel.Annotations.dll, System.ComponentModel.DataAnnotations.dll, System.ComponentModel.dll, System.ComponentModel.EventBasedAsync.dll, System.ComponentModel.Primitives.dll, System.ComponentModel.TypeConverter.dll, System.Configuration.dll, System.Console.dll, System.Core.dll, System.Data.Common.dll, System.Data.DataSetExtensions.dll, System.Data.dll, System.Diagnostics.Contracts.dll, System.Diagnostics.Debug.dll, System.Diagnostics.DiagnosticSource.dll, System.Diagnostics.FileVersionInfo.dll, System.Diagnostics.Process.dll, System.Diagnostics.StackTrace.dll, System.Diagnostics.TextWriterTraceListener.dll, System.Diagnostics.Tools.dll, System.Diagnostics.TraceSource.dll, System.Diagnostics.Tracing.dll, System.dll, System.Drawing.dll, System.Drawing.Primitives.dll, System.Dynamic.Runtime.dll, System.Formats.Asn1.dll, System.Formats.Tar.dll, System.Globalization.Calendars.dll, System.Globalization.dll, System.Globalization.Extensions.dll, System.IO.Compression.Brotli.dll, System.IO.Compression.dll, System.IO.Compression.FileSystem.dll, System.IO.Compression.ZipFile.dll, System.IO.dll, System.IO.FileSystem.AccessControl.dll, System.IO.FileSystem.dll, System.IO.FileSystem.DriveInfo.dll, System.IO.FileSystem.Primitives.dll, System.IO.FileSystem.Watcher.dll, System.IO.IsolatedStorage.dll, System.IO.MemoryMappedFiles.dll, System.IO.Pipes.AccessControl.dll, System.IO.Pipes.dll, System.IO.UnmanagedMemoryStream.dll, System.Linq.dll, System.Linq.Expressions.dll, System.Linq.Parallel.dll, System.Linq.Queryable.dll, System.Management.dll, System.Memory.dll, System.Net.dll, System.Net.Http.dll, System.Net.Http.Json.dll, System.Net.HttpListener.dll, System.Net.Mail.dll, System.Net.NameResolution.dll, System.Net.NetworkInformation.dll, System.Net.Ping.dll, System.Net.Primitives.dll, System.Net.Quic.dll, System.Net.Requests.dll, System.Net.Security.dll, System.Net.ServicePoint.dll, System.Net.Sockets.dll, System.Net.WebClient.dll, System.Net.WebHeaderCollection.dll, System.Net.WebProxy.dll, System.Net.WebSockets.Client.dll, System.Net.WebSockets.dll, System.Numerics.dll, System.Numerics.Tensors.dll, System.Numerics.Vectors.dll, System.ObjectModel.dll, System.Private.DataContractSerialization.dll, System.Private.Uri.dll, System.Private.Xml.dll, System.Private.Xml.Linq.dll, System.Reflection.DispatchProxy.dll, System.Reflection.dll, System.Reflection.Emit.dll, System.Reflection.Emit.ILGeneration.dll, System.Reflection.Emit.Lightweight.dll, System.Reflection.Extensions.dll, System.Reflection.Metadata.dll, System.Reflection.Primitives.dll, System.Reflection.TypeExtensions.dll, System.Resources.Reader.dll, System.Resources.ResourceManager.dll, System.Resources.Writer.dll, System.Runtime.CompilerServices.Unsafe.dll, System.Runtime.CompilerServices.VisualC.dll, System.Runtime.Extensions.dll, System.Runtime.Handles.dll, System.Runtime.InteropServices.dll, System.Runtime.InteropServices.JavaScript.dll, System.Runtime.InteropServices.RuntimeInformation.dll, System.Runtime.Intrinsics.dll, System.Runtime.Loader.dll, System.Runtime.Numerics.dll, System.Runtime.Serialization.dll, System.Runtime.Serialization.Formatters.dll, System.Runtime.Serialization.Json.dll, System.Runtime.Serialization.Primitives.dll, System.Runtime.Serialization.Xml.dll, System.Security.AccessControl.dll, System.Security.Claims.dll, System.Security.Cryptography.Algorithms.dll, System.Security.Cryptography.Cng.dll, System.Security.Cryptography.Csp.dll, System.Security.Cryptography.dll, System.Security.Cryptography.Encoding.dll, System.Security.Cryptography.OpenSsl.dll, System.Security.Cryptography.Primitives.dll, System.Security.Cryptography.X509Certificates.dll, System.Security.dll, System.Security.Principal.dll, System.Security.Principal.Windows.dll, System.Security.SecureString.dll, System.ServiceModel.Web.dll, System.ServiceProcess.dll, System.Text.Encoding.CodePages.dll, System.Text.Encoding.dll, System.Text.Encoding.Extensions.dll, System.Text.Encodings.Web.dll, System.Text.Json.dll, System.Text.RegularExpressions.dll, System.Threading.Channels.dll, System.Threading.dll, System.Threading.Overlapped.dll, System.Threading.Tasks.Dataflow.dll, System.Threading.Tasks.dll, System.Threading.Tasks.Extensions.dll, System.Threading.Tasks.Parallel.dll, System.Threading.Thread.dll, System.Threading.ThreadPool.dll, System.Threading.Timer.dll, System.Transactions.dll, System.Transactions.Local.dll, System.ValueTuple.dll, System.Web.dll, System.Web.HttpUtility.dll, System.Windows.dll, System.Xml.dll, System.Xml.Linq.dll, System.Xml.ReaderWriter.dll, System.Xml.Serialization.dll, System.Xml.XDocument.dll, System.Xml.XmlDocument.dll, System.Xml.XmlSerializer.dll, System.Xml.XPath.dll, System.Xml.XPath.XDocument.dll, WindowsBase.dll, WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:22.2516635Z creating free self-signed code-signing certificate
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.0672612Z certificate=CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN thumbprint=B517E115CBBCDEC16EA0483B72308098395DE1EA
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.0785325Z signing WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.1777917Z signing WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.2166886Z signing WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.2607600Z signing WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.2826235Z building Inno Setup installer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4075604Z Inno Setup 6 Command-Line Compiler
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4076135Z Copyright (C) 1997-2026 Jordan Russell. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4077896Z Portions Copyright (C) 2000-2026 Martijn Laan. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4078995Z Portions Copyright (C) 2001-2004 Alex Yackimoff. All rights reserved.
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4079379Z https://www.innosetup.com
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4080586Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4954387Z Compiler engine version: Inno Setup 6.7.1
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4955099Z Non-commercial use only
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.4956132Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5690658Z Preprocessing
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5693264Z    Reading file: C:\Program Files (x86)\Inno Setup 6\ISPPBuiltins.iss
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5735479Z Parsing [Setup] section, line 6
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5736182Z Parsing [Setup] section, line 7
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5737229Z Parsing [Setup] section, line 8
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5738070Z Parsing [Setup] section, line 9
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5738958Z Parsing [Setup] section, line 10
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5739781Z Parsing [Setup] section, line 11
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5740665Z Parsing [Setup] section, line 12
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5741513Z Parsing [Setup] section, line 13
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5743193Z Parsing [Setup] section, line 14
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5744035Z Parsing [Setup] section, line 15
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5744838Z Parsing [Setup] section, line 16
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5745660Z Parsing [Setup] section, line 17
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5746996Z Parsing [Setup] section, line 18
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5748229Z Parsing [Setup] section, line 19
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5749053Z Parsing [Setup] section, line 20
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5749605Z Parsing [Setup] section, line 21
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5750590Z Parsing [Setup] section, line 22
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5751348Z Parsing [Setup] section, line 23
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5752100Z Parsing [Setup] section, line 24
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5752770Z Parsing [Setup] section, line 25
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5753561Z Parsing [Setup] section, line 26
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5754287Z Parsing [Setup] section, line 27
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5755054Z Parsing [Setup] section, line 28
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5764362Z Parsing [Setup] section, line 29
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5764598Z Parsing [Setup] section, line 30
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5764805Z Parsing [Setup] section, line 31
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5765013Z Reading file (WizardImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5765215Z Reading file (WizardSmallImageFile)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.5765371Z Preparing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8263214Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8282326Z    Updating icons (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8350260Z    Updating version info (Setup.e32)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8361286Z Determining language code pages
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8362174Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8363132Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8367560Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8368512Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8410093Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8411009Z Reading default messages from Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8413425Z Parsing [Languages] section, line 33
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8414339Z    Reading file: D:\a\WKIC\WKIC\packaging\Languages\ChineseSimplified.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8417397Z Parsing [Languages] section, line 34
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8418309Z    Reading file: C:\Program Files (x86)\Inno Setup 6\Default.isl
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8419292Z Parsing [LangOptions], [Messages], and [CustomMessages] sections
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8419890Z    Messages in script file
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8421337Z Reading [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8422277Z Parsing [Tasks] section, line 36
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8423718Z Parsing [Tasks] section, line 37
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8424523Z Parsing [Icons] section, line 42
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8425391Z Parsing [Icons] section, line 43
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8426261Z Parsing [Icons] section, line 44
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8427136Z Parsing [Icons] section, line 45
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8428025Z Parsing [Icons] section, line 46
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8428855Z Parsing [UninstallDelete] section, line 51
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8429813Z Parsing [Run] section, line 48
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8430653Z Parsing [Run] section, line 49
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8431508Z Parsing [Files] section, line 39
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8475767Z Parsing [Files] section, line 40
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8476639Z Compiling [Code] section
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.8508610Z Creating setup files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.9116300Z    Verification successful
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.9121690Z    Updating icons (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.9140186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clretwrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.9157841Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrgc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.9194393Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\clrjit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:23.9291649Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\coreclr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.1840967Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\CoreMessagingXP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.2209033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\createdump.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.2212777Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dcompi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.2640815Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DirectML.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.7806043Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\dwmcorei.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.8768820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DwmSceneI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:24.9569645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DWriteCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.0299568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostfxr.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.0604891Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hostpolicy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.0627495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\marshal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.0859988Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DiaSymReader.Native.amd64.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1528541Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.DirectManipulation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1563428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1564146Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Display.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1580527Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1896518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1899610Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.ImageObjectRemover.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1901327Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.ImagingInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1903627Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.Internal.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1904800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Graphics.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1905645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.InputStateManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.1936656Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Internal.FrameworkUdk.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2262396Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Security.Authentication.OAuth.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2264261Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Composition.OSSupport.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2269428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Designer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2278141Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2291020Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Input.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2837698Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2842844Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2845538Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.2874884Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Windowing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.3125395Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.3142880Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.4784574Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Controls.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.5162166Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.9256275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Internal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.9316571Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.Phone.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.9524146Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.19h1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.9840910Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.ui.xaml.resources.common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:25.9844478Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0132751Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Web.WebView2.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0303373Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.AICapabilities.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0531454Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentModerationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0532960Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0539209Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.ContentSafety.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0540742Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0542313Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.FoundationInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0543819Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.GenerativeInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0545160Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0586296Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Imaging.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0755325Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0802858Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.MachineLearning.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.0804560Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1046330Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.Text.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1047634Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AI.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1048957Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1054806Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.UniversalBGTask.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1055799Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Background.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1056924Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.DynamicDependency.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1058820Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1067556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.Resources.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1069165Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1070743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppLifecycle.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1072792Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.Builder.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1074430Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.AppNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1075977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.BadgeNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1078496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Foundation.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1079391Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Globalization.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1080648Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Internal.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1081828Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Management.Deployment.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1084159Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Media.Capture.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1085755Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Private.Workloads.SessionManager.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1087081Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PrivateCommon.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1358645Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.PushNotifications.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1359282Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Security.AccessControl.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1359785Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.SemanticSearch.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1360992Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.Pickers.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1362659Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Storage.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1363959Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.Power.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1365642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.System.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1366496Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Vision.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1367684Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.VisionInternal.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1368935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1959899Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Widgets.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1961125Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1985918Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.1994495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.Resources_ec.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2084249Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.Windows.Workloads.winmd
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2085174Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Bootstrap.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2106273Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2678432Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.Insights.Resource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2680795Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.WindowsAppRuntime.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2681401Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\MRM.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.2698672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.3178092Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordaccore_amd64_amd64_8.0.3426.52217.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.3516599Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscordbi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.3845700Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mscorrc.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.3852790Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\msquic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.3881253Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.8942141Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\onnxruntime_providers_shared.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.8943118Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\PushNotificationsLongRunningTask.ProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.8945891Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\resources.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.9207523Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\RestartAgent.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.9212274Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\SessionHandleIPCProxyStub.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.9214952Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.IO.Compression.Native.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:26.9515850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Private.CoreLib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3368277Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\System.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3369696Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Theme.xaml
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3370362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\THIRD_PARTY_NOTICES.md
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3370926Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WebView2Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3381323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinARP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3410750Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.DeploymentExtensions.OneCore.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3802073Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppRuntime.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3802998Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop-EventLog-Instrumentation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3805954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WindowsAppSdk.AppxDeploymentExtensions.Desktop.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3840798Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP-signer.cer
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.3841329Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Bench.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4144362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.deps.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4146977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4419559Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4437091Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Hook.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4437750Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.Hook.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4438835Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pdb
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4443002Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.pri
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4710687Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinTP.runtimeconfig.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.4711132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\WinUIEdit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5724448Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.365.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5725111Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.j32.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5725995Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5727260Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.lnl.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5728654Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.qnn.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5730265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\workloads.stx.json
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.5731699Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\wuceffectsi.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6085845Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6087870Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\af-ZA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6089267Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6091231Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\am-ET\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6092587Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6094756Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ar-SA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6096107Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6098272Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\as-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6099431Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app.ico
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6101872Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\assets\app_256.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6103277Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6105726Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\az-Latn-AZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6106802Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6109040Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bg-BG\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6110164Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6112279Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6113464Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6115607Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\bs-Latn-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6116705Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6118937Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6120128Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6122802Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ca-Es-VALENCIA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6124255Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6126626Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cs-CZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6128032Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6130524Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\cy-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6131944Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6134275Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\da-DK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6135713Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6138095Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\de-DE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6139541Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.CSharp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6433601Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Graphics.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6435409Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.InteractiveExperiences.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6985411Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.ML.OnnxRuntime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.6997851Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Security.Authentication.OAuth.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7002535Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7247679Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.VisualBasic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7249156Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Web.WebView2.Core.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7547843Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7549346Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Win32.Registry.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7556220Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.ContentSafety.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7558666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7560540Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Imaging.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7565419Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.MachineLearning.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7570234Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7572226Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AI.Text.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7577874Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Background.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7579832Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.DynamicDependency.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7582629Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.Resources.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7586773Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.ApplicationModel.WindowsAppRuntime.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7589730Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppLifecycle.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7592459Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Builder.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7596483Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.AppNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7600201Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.BadgeNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7602038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Foundation.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7604215Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Management.Deployment.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7852837Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Media.Capture.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7855456Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.PushNotifications.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:27.7859690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.SDK.NET.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2364104Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Security.AccessControl.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2365133Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Pickers.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2368203Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Storage.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2371484Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Power.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2374476Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.System.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2377280Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.Windows.Widgets.Projection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2386429Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WindowsAppRuntime.Bootstrap.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.2387758Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\Microsoft.WinUI.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3784923Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\mscorlib.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3787605Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\netstandard.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3793903Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.AppContext.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3794779Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Buffers.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3796089Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.CodeDom.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3806421Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Concurrent.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3820954Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.3968921Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Immutable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4014349Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.NonGeneric.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4260794Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Collections.Specialized.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4267278Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Annotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4278826Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.DataAnnotations.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4280348Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4282956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.EventBasedAsync.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4286386Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4291426Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ComponentModel.TypeConverter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4632568Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Configuration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4634128Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Console.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4644518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Core.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.4646392Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.Common.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5413038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.DataSetExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5414702Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Data.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5416348Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Contracts.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5417719Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Debug.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5419257Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.DiagnosticSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5731348Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.FileVersionInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5734084Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Process.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5752191Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.StackTrace.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5755241Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TextWriterTraceListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5759283Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tools.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5760384Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.TraceSource.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5768679Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Diagnostics.Tracing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.5769898Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6054772Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6056017Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Drawing.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6064301Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Dynamic.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6065943Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Asn1.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6079483Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Formats.Tar.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6094654Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Calendars.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6095750Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6097265Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Globalization.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6098932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.Brotli.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6103974Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6117885Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6389610Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Compression.ZipFile.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6392834Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6394644Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6400505Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6401782Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.DriveInfo.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6405467Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6406513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.FileSystem.Watcher.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6411920Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.IsolatedStorage.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6417206Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.MemoryMappedFiles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6422083Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6423429Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.Pipes.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6433546Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.IO.UnmanagedMemoryStream.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6434120Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.6746707Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Expressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.7609244Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.7901303Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Linq.Queryable.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.7910780Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Management.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.7927899Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Memory.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.7937362Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.7938570Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8496498Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Http.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8503667Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.HttpListener.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8532808Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Mail.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8847495Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NameResolution.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8854006Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.NetworkInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8862744Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Ping.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8868463Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.8882905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Quic.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9199666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Requests.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9217858Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9554667Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.ServicePoint.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9557556Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.Sockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9586407Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebClient.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9595666Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebHeaderCollection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9599743Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9602652Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.Client.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9608672Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Net.WebSockets.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9912959Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9914447Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Tensors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9938709Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Numerics.Vectors.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9940092Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ObjectModel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:28.9945201Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.DataContractSerialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.0585642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Uri.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.0601955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3027272Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Private.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3328738Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.DispatchProxy.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3332875Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3334690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3341966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.ILGeneration.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3343447Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Emit.Lightweight.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3344710Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3346494Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Metadata.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3710255Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3711513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Reflection.TypeExtensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3714650Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Reader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3715754Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.ResourceManager.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3717333Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Resources.Writer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3720800Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.Unsafe.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3722029Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.CompilerServices.VisualC.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3724512Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3726513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Handles.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3728013Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3734613Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.JavaScript.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3737739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.InteropServices.RuntimeInformation.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3738884Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Intrinsics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3740251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Loader.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.3741690Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Numerics.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4024038Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4025271Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Formatters.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4042537Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4043503Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4047218Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Runtime.Serialization.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4048594Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.AccessControl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4061186Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Claims.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4066929Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Algorithms.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4068307Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Cng.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4069739Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Csp.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4071655Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4712507Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4713277Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.OpenSsl.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4714463Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.Primitives.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4715955Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Cryptography.X509Certificates.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4717610Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4719516Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4720783Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.Principal.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4731089Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Security.SecureString.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4732540Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceModel.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4734413Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ServiceProcess.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.4735745Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.CodePages.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.5060764Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.5062100Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encoding.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.5064007Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Encodings.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.5071917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.Json.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.5771943Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Text.RegularExpressions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6111256Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Channels.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6118733Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6123822Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Overlapped.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6124958Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Dataflow.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6151059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6152176Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Extensions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6154319Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Tasks.Parallel.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6161704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Thread.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6162830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.ThreadPool.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6164390Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Threading.Timer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6165917Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6167718Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Transactions.Local.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6499671Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.ValueTuple.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6501540Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6502697Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Web.HttpUtility.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6506721Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Windows.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6507677Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6509971Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Linq.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6511187Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.ReaderWriter.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6513198Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.Serialization.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6514255Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6516067Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6517251Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XmlSerializer.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6519113Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6520380Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\System.Xml.XPath.XDocument.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6522741Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WindowsBase.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6524134Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\DLL Code files\WinRT.Runtime.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6810432Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6812450Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\el-GR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6813458Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6815636Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-GB\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6816640Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6818846Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\en-us\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6820059Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6822311Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6823323Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6825628Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\es-MX\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6826587Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6828885Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\et-EE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6829877Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6832218Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\eu-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6833185Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6835469Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fa-IR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6836475Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6838742Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fi-FI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6839755Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6842077Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fil-PH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6843083Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6845403Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-CA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6846387Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6848675Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\fr-FR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6849670Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6851956Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ga-IE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6852974Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6855293Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gd-gb\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6856268Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6858602Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gl-ES\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6859663Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6861830Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\gu-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6862826Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6865035Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\he-IL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6866096Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6869102Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hi-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.6870279Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7079959Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hr-HR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7080989Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7083017Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hu-HU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7084167Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7086486Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\hy-AM\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7087355Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7089704Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\id-ID\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7090842Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7093001Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\is-IS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7094086Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7096513Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\it-IT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7097404Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7099629Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ja-JP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7100678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7102957Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ka-GE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7103961Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7106377Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kk-KZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7107402Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7109547Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\km-KH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7110577Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7112801Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kn-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7113932Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7116033Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ko-KR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7116968Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7119191Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\kok-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7120379Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7122451Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lb-LU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7123905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\DirectX-SDK-Samples.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7124751Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\LZ4.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7125475Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\LICENSES\raylib.txt
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7126029Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7128273Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lo-LA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7129223Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7131526Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lt-LT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7132726Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7134935Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\lv-LV\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7135991Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7138270Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mi-NZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7139266Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\map.html
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7141972Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\Microsoft.UI.Xaml\Assets\NoiseAsset_256x256_PNG.png
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7142546Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7144705Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mk-MK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7145695Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7148526Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ml-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7150132Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7152463Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mr-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7153400Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7156149Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ms-MY\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7157103Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7159859Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\mt-MT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7161181Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7163580Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nb-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7164540Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7167315Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ne-NP\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7168182Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7171074Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nl-NL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7172089Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7323103Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\nn-NO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7324224Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\NpuDetect\NPUDetect.dll
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7340333Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7342037Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\or-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7343200Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7345272Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pa-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7346327Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7348533Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pl-PL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7349630Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7351854Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-BR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7352977Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7355169Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\pt-PT\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7356277Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7358518Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\quz-PE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7359618Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7361817Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ro-RO\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7362850Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7365126Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ru-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7366178Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7368463Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sk-SK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7370438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7371683Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sl-SI\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7373263Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7375212Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sq-AL\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7376439Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7379019Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-BA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7380055Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7382324Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Cyrl-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7383380Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7385614Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sr-Latn-RS\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7386678Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7388857Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\sv-SE\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7389948Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7392188Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ta-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7393295Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7395728Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\te-IN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7396807Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7398927Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\th-TH\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7400001Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7402098Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tr-TR\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7403151Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7405363Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\tt-RU\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7554642Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7556488Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ug-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7557582Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7559683Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uk-UA\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7560725Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7562905Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\ur-PK\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7563966Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7566213Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\uz-Latn-UZ\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7567287Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7569458Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\vi-VN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7570559Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7572428Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-CN\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7573438Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.ui.xaml.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7575384Z    Compressing: D:\a\WKIC\WKIC\artifacts\publish\zh-TW\Microsoft.UI.Xaml.Phone.dll.mui
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:29.7980636Z    Compressing Setup program executable
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1453089Z    Updating version info (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1453483Z    Updating manifest (Setup.exe)
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1453642Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1456307Z 
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1456944Z Successful compile (6.656 sec). Resulting Setup program filename is:
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1457477Z D:\a\WKIC\WKIC\artifacts\installer\WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:30.1562875Z signing WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:31.0423531Z creating portable ZIP
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:33.9663855Z consolidated folder: DLL Code files
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:34.1209213Z packaging completed
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:34.1216800Z 2e1a34b46bf2e91dada3ffab2fc41eb74ee271e6018084689cc37abf42d39826  WinTP-Setup-x64.exe
verify	Sign Windows binaries, create installer and verify ZIP contents	2026-12-31T04:54:34.1217354Z 4885e543ee7dabb084dcf21684d2017eeb7c832fc705e94e396bc33e8a8b145b  WinTP-portable-x64.zip
verify	Verify consolidated layout still launches	﻿2026-12-31T04:54:34.1566364Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1566728Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke-consolidated'^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1566955Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1567449Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru -RedirectStandardError "$out/stderr.txt" -RedirectStandardOutput "$out/stdout.txt"^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1567987Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'Consolidated layout smoke test timed out' }^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1568269Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1568554Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt','stderr.txt','stdout.txt') {^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1568880Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1569139Z ^[[36;1m  }^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1569292Z ^[[36;1m  throw "Consolidated layout failed to start ($($p.ExitCode))"^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1569469Z ^[[36;1m}^[[0m
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1593141Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1593323Z env:
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1593437Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify consolidated layout still launches	2026-12-31T04:54:34.1593572Z ##[endgroup]
verify	Verify installed payload in isolated runner	﻿2026-12-31T04:54:39.6630038Z ##[group]Run $installed = Join-Path $env:RUNNER_TEMP '安装测试 空格/UNSA-Studio/Windows Test Program'
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6630523Z ^[[36;1m$installed = Join-Path $env:RUNNER_TEMP '安装测试 空格/UNSA-Studio/Windows Test Program'^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6630754Z ^[[36;1m# 模拟旧版安装目录，用于验证迁移^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6630928Z ^[[36;1m$oldDir = Join-Path $env:RUNNER_TEMP '安装测试 空格/UNSA-Studio/WinTP'^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6631175Z ^[[36;1mNew-Item -ItemType Directory -Force -Path $oldDir | Out-Null^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6631470Z ^[[36;1mSet-Content -LiteralPath (Join-Path $oldDir 'WinTP.exe') -Value 'legacy-marker'^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6632140Z ^[[36;1m$proc = Start-Process artifacts/installer/WinTP-Setup-x64.exe -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR="{0}"' -f $installed), '/LANG=chinesesimplified', '/TASKS=desktopicon,winarp', ('/LOG="{0}"' -f (Join-Path $pwd 'artifacts/installer-paths.txt'))) -Wait -PassThru^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6632766Z ^[[36;1mif ($proc.ExitCode -ne 0) { throw "Setup failed with $($proc.ExitCode)" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6633406Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinTP.dll','WinARP.exe','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/DirectX-SDK-Samples.txt','LICENSES/raylib.txt','DLL Code files/System.IO.Compression.dll','System.Private.CoreLib.dll','System.Runtime.dll') {^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6634134Z ^[[36;1m  if ((Get-FileHash (Join-Path $installed $name)).Hash -ne (Get-FileHash (Join-Path 'artifacts/publish' $name)).Hash) { throw "Installation mismatch: $name" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6634601Z ^[[36;1m}^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6634791Z ^[[36;1mif (!(Test-Path (Join-Path $installed 'WinTP.deps.json'))) { throw 'Missing deps.json' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6635080Z ^[[36;1m$desktop = [Environment]::GetFolderPath('CommonDesktopDirectory')^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6635342Z ^[[36;1mforeach ($lnk in 'WinTP.lnk','Windows Automatic Repair Program-WinARP.lnk') {^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6635631Z ^[[36;1m  if (!(Test-Path (Join-Path $desktop $lnk))) { throw "Missing desktop shortcut: $lnk" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6635844Z ^[[36;1m}^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6636010Z ^[[36;1m$rootDlls = @(Get-ChildItem -LiteralPath $installed -Filter *.dll -File)^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6636324Z ^[[36;1m$movedDlls = @(Get-ChildItem -LiteralPath (Join-Path $installed 'DLL Code files') -Filter *.dll -File)^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6636705Z ^[[36;1mif (Test-Path (Join-Path $installed 'System.IO.Compression.dll')) { throw 'Managed DLLs were not consolidated' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6637066Z ^[[36;1mif ($rootDlls.Count -gt 90) { throw "Too many DLLs left in app root ($($rootDlls.Count))" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6637375Z ^[[36;1mWrite-Output "app root DLLs: $($rootDlls.Count), consolidated DLLs: $($movedDlls.Count)"^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6637683Z ^[[36;1mif ($movedDlls.Count -lt 50) { throw "DLL consolidation incomplete ($($movedDlls.Count))" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6637946Z ^[[36;1m$selfOut = Join-Path $pwd 'artifacts/winarp-selftest.txt'^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6638335Z ^[[36;1m$sp = Start-Process -FilePath (Join-Path $installed 'WinARP.exe') -ArgumentList '--self-test' -Wait -PassThru -NoNewWindow -RedirectStandardOutput $selfOut^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6638714Z ^[[36;1mif (Test-Path $selfOut) { Get-Content $selfOut }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6638918Z ^[[36;1mif ($sp.ExitCode -ne 0) { throw 'WinARP self-test failed' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6639090Z ^[[36;1m# 迁移测试：旧目录内容应被搬走并清理^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6639341Z ^[[36;1mif ((Test-Path $oldDir) -and (Test-Path (Join-Path $oldDir 'WinTP.exe'))) { throw 'Legacy directory was not migrated' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6639620Z ^[[36;1m# 卸载应把 WinARP 移到 ProgramData 下^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6639783Z ^[[36;1m$uninst = Join-Path $installed 'unins000.exe'^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6639982Z ^[[36;1mif (!(Test-Path $uninst)) { throw 'Missing uninstaller' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6640278Z ^[[36;1m$up = Start-Process $uninst -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART') -Wait -PassThru^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6641423Z ^[[36;1mif ($up.ExitCode -ne 0) { throw "Uninstall failed with $($up.ExitCode)" }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6641718Z ^[[36;1mif (Test-Path (Join-Path $installed 'WinARP.exe')) { throw 'WinARP remained after uninstall' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6642043Z ^[[36;1mif (Test-Path (Join-Path $installed 'WinTP.exe')) { throw 'App files remained after uninstall' }^[[0m
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6665478Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6665669Z env:
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6665779Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify installed payload in isolated runner	2026-12-31T04:54:39.6665911Z ##[endgroup]
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9078666Z app root DLLs: 68, consolidated DLLs: 202
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9274876Z PASS: sha256 known vector
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9275186Z PASS: backup files
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9275667Z PASS: verify detects mismatch
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9276484Z PASS: restore fixes file
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9276795Z removable drives: 0
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9277736Z PASS: enumerate drives
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9278797Z ACP=1252
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9279155Z PASS: read ACP
verify	Verify installed payload in isolated runner	2026-12-31T04:54:45.9280077Z WINARP SELFTEST PASS
verify	Verify WinARP is optional during install	﻿2026-12-31T04:54:46.8459179Z ##[group]Run $dir = Join-Path $env:RUNNER_TEMP '可选测试/UNSA-Studio/Windows Test Program'
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8459555Z ^[[36;1m$dir = Join-Path $env:RUNNER_TEMP '可选测试/UNSA-Studio/Windows Test Program'^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8460189Z ^[[36;1m$proc = Start-Process artifacts/installer/WinTP-Setup-x64.exe -ArgumentList @('/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/SP-',('/DIR="{0}"' -f $dir), '/LANG=chinesesimplified', '/TASKS=desktopicon', '/LOG="{0}"' -f (Join-Path $pwd 'artifacts/installer-optional.txt')) -Wait -PassThru^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8460972Z ^[[36;1mif ($proc.ExitCode -ne 0) { throw "Optional setup failed with $($proc.ExitCode)" }^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8461298Z ^[[36;1mif (Test-Path (Join-Path $dir 'WinTP.exe')) { } else { throw 'WinTP.exe missing in optional install' }^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8461656Z ^[[36;1mif (Test-Path (Join-Path $dir 'WinARP.exe')) { throw 'WinARP should not be installed when option unchecked' }^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8484892Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8485097Z env:
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8485203Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Verify WinARP is optional during install	2026-12-31T04:54:46.8485340Z ##[endgroup]
verify	Verify WinARP is optional during install	2026-12-31T04:54:51.6233145Z ^[[31;1mException: ^[[0mD:\a\_temp\020b0074-36df-4360-bb14-1d5622c81e0e.ps1:6^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:51.6233607Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:51.6233995Z ^[[31;1m^[[0m^[[36;1m^[[36;1m   6 | ^[[0m … RP.exe')) { ^[[36;1mthrow 'WinARP should not be installed when option uncheck^[[0m …^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:51.6234408Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m               ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:51.6234982Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinARP should not be installed when option unchecked^[[0m
verify	Verify WinARP is optional during install	2026-12-31T04:54:51.6610066Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-31T04:54:51.6757588Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6757800Z with:
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6757910Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758073Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758225Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758347Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758458Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758566Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758706Z env:
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758810Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.6758940Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.7934488Z (node:2440) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.7934941Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.8016820Z With the provided path, there will be 25 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.8020740Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:51.8021895Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.0022611Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.0531446Z (node:2440) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.1209485Z Uploaded bytes 658489
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.1316834Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.1317390Z SHA256 digest of uploaded artifact zip is 2197ed44ce3e01eee66f3ca1e4458a3d3b1df2777f496cd83fe83c9e0dab8f09
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.1318924Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.4626863Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18304992403
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.4627622Z Artifact WinTP-verification has been successfully uploaded! Final size is 658489 bytes. Artifact ID is 18304992403
verify	Retain test logs and synthetic screenshots	2026-12-31T04:54:52.4634347Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52904385367/artifacts/18304992403
verify	Post Run actions/checkout@v4	﻿2026-12-31T04:54:52.4886191Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6019357Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6207408Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6246297Z Temporarily overriding HOME='D:\a\_temp\7cf18d77-c647-496c-a801-cfbdd300fe8d' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6246965Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6253038Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6455568Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-31T04:54:52.6656617Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T04:54:53.0338554Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-31T04:54:53.0562490Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T04:54:53.3796569Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-31T04:54:53.4033848Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-31T04:54:53.7364928Z Cleaning up orphan processes
verify	Complete job	2026-12-31T04:54:53.7484767Z Terminate orphan process: pid (4640) (MSBuild)
verify	Complete job	2026-12-31T04:54:53.7574832Z Terminate orphan process: pid (4688) (conhost)
verify	Complete job	2026-12-31T04:54:53.7634865Z Terminate orphan process: pid (6416) (VBCSCompiler)
verify	Complete job	2026-12-31T04:54:53.7733501Z Terminate orphan process: pid (6588) (conhost)
verify	Complete job	2026-12-31T04:54:53.7786231Z Terminate orphan process: pid (1456) (vctip)
verify	Complete job	2026-12-31T04:54:53.7847781Z Terminate orphan process: pid (2640) (mspdbsrv)
verify	Complete job	2026-12-31T04:54:53.7939574Z Terminate orphan process: pid (5664) (VBCSCompiler)
verify	Complete job	2026-12-31T04:54:53.8084624Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
