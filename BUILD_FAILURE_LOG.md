# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52459458908
123ded3365155131a55dc6963c4b2f91e624ab2e
failure
verify	Set up job	﻿2026-12-29T05:49:51.2741308Z Current runner version: '2.338.2'
verify	Set up job	2026-12-29T05:49:51.2782116Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-29T05:49:51.2783102Z Hosted Compute Agent
verify	Set up job	2026-12-29T05:49:51.2783709Z Version: 20261207.648
verify	Set up job	2026-12-29T05:49:51.2784340Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-29T05:49:51.2785174Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-29T05:49:51.2785854Z Worker ID: {4d9ee20d-359f-4d76-a88b-f035121e4d0b}
verify	Set up job	2026-12-29T05:49:51.2786593Z Region: northcentralus
verify	Set up job	2026-12-29T05:49:51.2787131Z Cloud: Azure
verify	Set up job	2026-12-29T05:49:51.2787681Z ##[endgroup]
verify	Set up job	2026-12-29T05:49:51.2789250Z ##[group]Operating System
verify	Set up job	2026-12-29T05:49:51.2789979Z Microsoft Windows Server 2022
verify	Set up job	2026-12-29T05:49:51.2790633Z 10.0.20348
verify	Set up job	2026-12-29T05:49:51.2791144Z Datacenter
verify	Set up job	2026-12-29T05:49:51.2791682Z ##[endgroup]
verify	Set up job	2026-12-29T05:49:51.2792235Z ##[group]Runner Image
verify	Set up job	2026-12-29T05:49:51.2792846Z Image: windows-2022
verify	Set up job	2026-12-29T05:49:51.2793424Z Version: 20261213.394.1
verify	Set up job	2026-12-29T05:49:51.2794598Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-29T05:49:51.2796890Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-29T05:49:51.2798142Z ##[endgroup]
verify	Set up job	2026-12-29T05:49:51.2799368Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-29T05:49:51.2801335Z Contents: read
verify	Set up job	2026-12-29T05:49:51.2801988Z Metadata: read
verify	Set up job	2026-12-29T05:49:51.2802541Z ##[endgroup]
verify	Set up job	2026-12-29T05:49:51.2804564Z Secret source: Actions
verify	Set up job	2026-12-29T05:49:51.2805509Z Cache mode: write
verify	Set up job	2026-12-29T05:49:51.2806243Z Prepare workflow directory
verify	Set up job	2026-12-29T05:49:51.3105176Z Prepare all required actions
verify	Set up job	2026-12-29T05:49:51.3164131Z Getting action download info
verify	Set up job	2026-12-29T05:49:51.6651814Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-29T05:49:51.7636781Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-29T05:49:52.1282013Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-29T05:49:52.3034702Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-29T05:49:52.5816195Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-29T05:49:52.7250491Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7251472Z with:
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7251786Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7252171Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7255146Z   token: ***
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7255450Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7255757Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7256049Z   clean: true
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7256360Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7256731Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7257027Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7257334Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7257656Z   lfs: false
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7257941Z   submodules: false
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7258257Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7258640Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-29T05:49:52.7259170Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:52.8380020Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:49:52.8381420Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-29T05:49:52.8381856Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-29T05:49:52.8990993Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2263010Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2296215Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2314339Z Temporarily overriding HOME='D:\a\_temp\f95f82b5-8a19-4e6c-9735-05833cdd61ed' before making global git config changes
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2316163Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2324753Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2830821Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2834994Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-29T05:49:53.2842552Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-29T05:49:53.3462395Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-29T05:49:53.3497467Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4070285Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4071396Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4079096Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4311612Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4312562Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4382166Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-29T05:49:53.4563414Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:49:54.6419534Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:49:54.6650674Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:49:55.0468075Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-29T05:49:55.0691819Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-29T05:49:55.4674584Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-29T05:49:55.4900235Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:55.4900714Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-29T05:49:55.4909872Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +123ded3365155131a55dc6963c4b2f91e624ab2e:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-29T05:49:56.3860587Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-29T05:49:56.3861147Z  * [new ref]         123ded3365155131a55dc6963c4b2f91e624ab2e -> origin/main
verify	Run actions/checkout@v4	2026-12-29T05:49:56.3885334Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:56.3885935Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-29T05:49:56.3887448Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:56.3894940Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-29T05:49:56.4256717Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-29T05:49:56.4481155Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-29T05:49:56.4488326Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5095805Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5248849Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5278043Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5606977Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5818302Z 123ded3365155131a55dc6963c4b2f91e624ab2e
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5844181Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-29T05:49:56.5851178Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-29T05:49:56.6084534Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:49:57.0505118Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:49:57.0711551Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:49:57.0739104Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-29T05:49:57.0975104Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-29T05:49:57.5046848Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-29T05:49:57.5299913Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-29T05:49:57.9572275Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-29T05:49:57.9861064Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:57.9861362Z with:
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:57.9861519Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:57.9861707Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:57.9861853Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:58.1192970Z (node:4760) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:58.1193617Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:58.1809673Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:59.1482299Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:59.2435271Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-29T05:49:59.8294745Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-29T05:49:59.9044794Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:49:59.9045088Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:49:59.9045272Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:49:59.9045462Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:49:59.9045608Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:49:59.9045812Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:50:00.0006538Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-29T05:50:00.4540428Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-29T05:50:00.4788691Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.4789241Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.4789693Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.4790155Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.5127376Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.5127716Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.5127912Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:00.5128108Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5755397Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5757399Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5759752Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5761633Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5763224Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5765397Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5767030Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5768871Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5770262Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5772916Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5774959Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.5776519Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6322468Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6327147Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6389005Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6390712Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6392434Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6397441Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6401415Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6402096Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6402566Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6402932Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6404744Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6406788Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6408879Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6414202Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6414817Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6415363Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6415993Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6444717Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6447030Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6447986Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6449518Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6450718Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6495022Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6580503Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6622574Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.6624103Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7348247Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7832866Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7839665Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7841210Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7977532Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7979123Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.7998695Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8097051Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8098436Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8102323Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8104033Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8292068Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8332032Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8333547Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8430439Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8774335Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.8806469Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9011286Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9081798Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9086798Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9173902Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9174675Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9186931Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9188058Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9190108Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9191675Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9193037Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9194559Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9195924Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9197449Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9199052Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9459243Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9460471Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9462135Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9463374Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9464649Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9466839Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-29T05:50:18.9468761Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-29T05:50:19.0861438Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-29T05:50:19.0862336Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-29T05:50:19.0862908Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-29T05:50:19.0863439Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-29T05:50:19.0863953Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-29T05:50:19.0892902Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-29T05:50:19.0893166Z env:
verify	Portable native regression checks	2026-12-29T05:50:19.0893316Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-29T05:50:19.0893506Z ##[endgroup]
verify	Portable native regression checks	2026-12-29T05:50:22.4676450Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-29T05:50:23.4984662Z 
verify	Portable native regression checks	2026-12-29T05:50:27.0717592Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-29T05:50:31.7698003Z   lz4.c
verify	Portable native regression checks	2026-12-29T05:50:36.9146002Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-29T05:50:37.0859784Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-29T05:50:37.1148372Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1148816Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1149375Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1149940Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1150750Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1181918Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1182192Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1182374Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.1182574Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.4195080Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:37.4381637Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:50:41.5935564Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:09.1086271Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 26.55 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:09.4717017Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:11.9320984Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:12.9881881Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:13.2585003Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:33.1609603Z   WinTP -> D:\a\WKIC\WKIC\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\WinTP.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:34.1729237Z   WinTP -> D:\a\WKIC\WKIC\artifacts\publish\
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.2141404Z   Import dependency PRI: Microsoft.UI.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.2159384Z   Import dependency PRI: Microsoft.UI.Xaml.Controls.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.2169752Z   Import dependency PRI: Microsoft.WindowsAppRuntime.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.2189012Z   Import dependency PRI: WinTP.pri
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.3196216Z   '^@P^@l^@a^@t^@f^@o^@r^@m^@ ^@(^@p^@v^@)^@'^@ ^@n^@o^@t^@ ^@s^@p^@e^@c^@i^@f^@i^@e^@d^@.^@ ^@D^@e^@f^@a^@u^@l^@t^@ ^@i^@s^@ ^@W^@i^@n^@d^@o^@w^@s^@ ^@1^@0^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.3196760Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.3198345Z   ^@W^@r^@i^@t^@i^@n^@g^@ ^@P^@R^@I^@ ^@c^@o^@n^@f^@i^@g^@ ^@f^@i^@l^@e^@ ^@t^@o^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@e^@2^@8^@1^@9^@c^@6^@e^@f^@3^@3^@7^@4^@e^@3^@8^@b^@a^@7^@4^@b^@4^@8^@f^@3^@7^@5^@3^@3^@9^@c^@5^@\^@c^@o^@n^@f^@i^@g^@.^@x^@m^@l^@ ^@.^@.^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.3198930Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.3200297Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:38.3201559Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2371676Z   ^@I^@n^@d^@e^@x^@ ^@P^@a^@s^@s^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@.^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2372414Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2375916Z   ^@L^@a^@n^@g^@u^@a^@g^@e^@ ^@Q^@u^@a^@l^@i^@f^@i^@e^@r^@s^@:^@ ^@E^@N^@-^@U^@S^@,^@E^@N^@-^@G^@B^@,^@A^@F^@-^@Z^@A^@,^@A^@M^@-^@E^@T^@,^@A^@R^@-^@S^@A^@,^@A^@S^@-^@I^@N^@,^@A^@Z^@-^@L^@A^@T^@N^@-^@A^@Z^@,^@B^@G^@-^@B^@G^@,^@B^@N^@-^@I^@N^@,^@B^@S^@-^@L^@A^@T^@N^@-^@B^@A^@,^@C^@A^@-^@E^@S^@,^@C^@A^@-^@E^@S^@-^@V^@A^@L^@E^@N^@C^@I^@A^@,^@C^@S^@-^@C^@Z^@,^@C^@Y^@-^@G^@B^@,^@D^@A^@-^@D^@K^@,^@D^@E^@-^@D^@E^@,^@E^@L^@-^@G^@R^@,^@E^@S^@-^@E^@S^@,^@E^@S^@-^@M^@X^@,^@E^@T^@-^@E^@E^@,^@E^@U^@-^@E^@S^@,^@F^@A^@-^@I^@R^@,^@F^@I^@-^@F^@I^@,^@F^@I^@L^@-^@P^@H^@,^@F^@R^@-^@C^@A^@,^@F^@R^@-^@F^@R^@,^@G^@A^@-^@I^@E^@,^@G^@D^@-^@G^@B^@,^@G^@L^@-^@E^@S^@,^@G^@U^@-^@I^@N^@,^@H^@E^@-^@I^@L^@,^@H^@I^@-^@I^@N^@,^@H^@R^@-^@H^@R^@,^@H^@U^@-^@H^@U^@,^@H^@Y^@-^@A^@M^@,^@I^@D^@-^@I^@D^@,^@I^@S^@-^@I^@S^@,^@I^@T^@-^@I^@T^@,^@J^@A^@-^@J^@P^@,^@K^@A^@-^@G^@E^@,^@K^@K^@-^@K^@Z^@,^@K^@M^@-^@K^@H^@,^@K^@N^@-^@I^@N^@,^@K^@O^@-^@K^@R^@,^@K^@O^@K^@-^@I^@N^@,^@L^@B^@-^@L^@U^@,^@L^@O^@-^@L^@A^@,^@L^@T^@-^@L^@T^@,^@L^@V^@-^@L^@V^@,^@M^@I^@-^@N^@Z^@,^@M^@K^@-^@M^@K^@,^@M^@L^@-^@I^@N^@,^@M^@R^@-^@I^@N^@,^@M^@S^@-^@M^@Y^@,^@M^@T^@-^@M^@T^@,^@N^@B^@-^@N^@O^@,^@N^@E^@-^@N^@P^@,^@N^@L^@-^@N^@L^@,^@N^@N^@-^@N^@O^@,^@O^@R^@-^@I^@N^@,^@P^@A^@-^@I^@N^@,^@P^@L^@-^@P^@L^@,^@P^@T^@-^@B^@R^@,^@P^@T^@-^@P^@T^@,^@Q^@U^@Z^@-^@P^@E^@,^@R^@O^@-^@R^@O^@,^@R^@U^@-^@R^@U^@,^@S^@K^@-^@S^@K^@,^@S^@L^@-^@S^@I^@,^@S^@Q^@-^@A^@L^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@B^@A^@,^@S^@R^@-^@C^@Y^@R^@L^@-^@R^@S^@,^@S^@R^@-^@L^@A^@T^@N^@-^@R^@S^@,^@S^@V^@-^@S^@E^@,^@T^@A^@-^@I^@N^@,^@T^@E^@-^@I^@N^@,^@T^@H^@-^@T^@H^@,^@T^@R^@-^@T^@R^@,^@T^@T^@-^@R^@U^@,^@U^@G^@-^@C^@N^@,^@U^@K^@-^@U^@A^@,^@U^@R^@-^@P^@K^@,^@U^@Z^@-^@L^@A^@T^@N^@-^@U^@Z^@,^@V^@I^@-^@V^@N^@,^@Z^@H^@-^@C^@N^@,^@Z^@H^@-^@T^@W^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2378666Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2378915Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2379065Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2382310Z   ^@F^@i^@n^@i^@s^@h^@e^@d^@ ^@b^@u^@i^@l^@d^@i^@n^@g^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2382613Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2382881Z   ^@V^@e^@r^@s^@i^@o^@n^@:^@ ^@1^@.^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2383139Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2383486Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@M^@a^@p^@ ^@N^@a^@m^@e^@:^@ ^@A^@p^@p^@l^@i^@c^@a^@t^@i^@o^@n^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2383859Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2384146Z   ^@N^@a^@m^@e^@d^@ ^@R^@e^@s^@o^@u^@r^@c^@e^@s^@:^@ ^@2^@3^@0^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2384453Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2384772Z   ^@R^@e^@s^@o^@u^@r^@c^@e^@ ^@C^@a^@n^@d^@i^@d^@a^@t^@e^@s^@:^@ ^@1^@7^@9^@8^@8^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2385110Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2385406Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.2385732Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.4437986Z   ^@O^@u^@t^@p^@u^@t^@ ^@F^@i^@l^@e^@ ^@a^@t^@ ^@D^@:^@\^@a^@\^@W^@K^@I^@C^@\^@W^@K^@I^@C^@\^@a^@r^@t^@i^@f^@a^@c^@t^@s^@\^@p^@r^@i^@-^@d^@u^@m^@p^@.^@x^@m^@l^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.4438546Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.4438868Z   ^@S^@u^@c^@c^@e^@s^@s^@f^@u^@l^@l^@y^@ ^@C^@o^@m^@p^@l^@e^@t^@e^@d^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.4439293Z   ^@
verify	Build WinUI 3, C++ and LZ4	2026-12-29T05:51:39.4499935Z   ^@Published root resources.pri: 1352144 bytes
verify	Start WinUI and verify performance, inspection and keyboard pages	﻿2026-12-29T05:51:39.5623270Z ##[group]Run $out = Join-Path $pwd 'artifacts/ui-smoke'
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5623691Z ^[[36;1m$out = Join-Path $pwd 'artifacts/ui-smoke'^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5623978Z ^[[36;1mNew-Item $out -ItemType Directory -Force | Out-Null^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5624477Z ^[[36;1m$p = Start-Process -FilePath (Resolve-Path artifacts/publish/WinTP.exe).Path -ArgumentList "--smoke-test=$out" -PassThru^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5625020Z ^[[36;1mif (-not $p.WaitForExit(120000)) { $p.Kill(); throw 'WinUI smoke test timed out' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5625394Z ^[[36;1mif ($p.ExitCode -ne 0 -or !(Test-Path "$out/PASS.json")) {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5625740Z ^[[36;1m  foreach ($file in 'FAIL.txt','startup-error.txt','startup-phase.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5626149Z ^[[36;1m    if (Test-Path (Join-Path $out $file)) { Get-Content (Join-Path $out $file) -Tail 20 }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5626614Z ^[[36;1m  }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5626814Z ^[[36;1m  throw "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5627090Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5627379Z ^[[36;1mif ((Get-ChildItem -Path $out -Filter '*.png').Count -lt 5) { throw 'Missing UI evidence' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5628009Z ^[[36;1mforeach ($name in 'inspection.png','inspection-narrow.png','sequence-narrow.png','sequence-complete.png','mouse-rapid.png','inspection-report.txt') {^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5628804Z ^[[36;1m  if (!(Test-Path (Join-Path $out $name) -PathType Leaf) -or (Get-Item (Join-Path $out $name)).Length -eq 0) { throw "Missing inspection evidence: $name" }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5629263Z ^[[36;1m}^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5629659Z ^[[36;1mif ((Get-Content (Join-Path $out 'PASS.json') -Raw | ConvertFrom-Json).InspectionPages -ne 7) { throw 'Inspection checks incomplete' }^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5660314Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5660589Z env:
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5660767Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:39.5660986Z ##[endgroup]
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5764838Z System.IO.InvalidDataException: 验机汇总缺少：模拟鼠标复测 · synthetic
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5766455Z    at WinTP.MainWindow.VerifyInspectionExport() in D:\a\WKIC\WKIC\Controls\SequenceSmoke.cs:line 113
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5767748Z    at WinTP.MainWindow.SmokeTest() in D:\a\WKIC\WKIC\MainWindow.cs:line 454
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5780815Z 05:51:40.364 Load WinUI controls resources
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5781968Z 05:51:40.385 WinUI controls resources loaded
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5783169Z 05:51:40.439 Create native window shell
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5784502Z 05:51:40.483 Native window shell created
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5785556Z 05:51:40.524 MainWindow activated
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5786901Z 05:51:41.747 Start workload: CPU · 压缩与解压
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5788002Z 05:51:41.855 Start workload: GPU · 并行计算
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5789373Z 05:51:42.046 Start workload: 2D · 精灵绘制
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5790766Z 05:51:42.186 Start workload: 3D · 立方体阵列
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5792005Z 05:51:42.677 Inspection: tools and display patterns
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5793236Z 05:51:43.014 Inspection: Display
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5794437Z 05:51:43.023 Inspection: Audio
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5795623Z 05:51:43.038 Inspection: Mouse
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5796688Z 05:51:43.061 Inspection: Touch
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5797829Z 05:51:43.072 Inspection: Memory
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5799093Z 05:51:43.083 Inspection: Disk
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5800611Z 05:51:43.097 Inspection: Battery
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5801798Z 05:51:43.248 Inspection: interrupted operation
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5802972Z 05:51:43.854 Inspection: sequential memory and file round trip
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.5804080Z 05:51:44.410 Inspection: passed
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.7339968Z ^[[31;1mException: ^[[0mD:\a\_temp\f4b90040-1dd7-4f01-a68a-9be081f39cde.ps1:10^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.7340446Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.7340855Z ^[[31;1m^[[0m^[[36;1m^[[36;1m  10 | ^[[0m   ^[[36;1mthrow "WinUI validation failed ($($p.ExitCode))"^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.7341403Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.7344826Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinUI validation failed (3)^[[0m
verify	Start WinUI and verify performance, inspection and keyboard pages	2026-12-29T05:51:46.7732956Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-29T05:51:46.7876931Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7877219Z with:
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7877389Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7877648Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7877872Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7878047Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7878211Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7878375Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7878547Z env:
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7878697Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.7879058Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.9327127Z (node:4048) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.9327737Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.9428043Z With the provided path, there will be 19 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.9432000Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:46.9433337Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.1904319Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.2443441Z (node:4048) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.4240354Z Uploaded bytes 635687
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.4545500Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.4546230Z SHA256 digest of uploaded artifact zip is 06322a62cfbaa414d854e02c4b2af8af1b43cba66ab86056ad6761baf42aa697
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.4548283Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.7813770Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18118712570
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.7814574Z Artifact WinTP-verification has been successfully uploaded! Final size is 635687 bytes. Artifact ID is 18118712570
verify	Retain test logs and synthetic screenshots	2026-12-29T05:51:47.7824226Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52459458908/artifacts/18118712570
verify	Post Run actions/checkout@v4	﻿2026-12-29T05:51:47.8097553Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-29T05:51:47.9357810Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-29T05:51:47.9562262Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-29T05:51:47.9604840Z Temporarily overriding HOME='D:\a\_temp\99780e09-a3b9-42d1-ba59-636f7906a297' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-29T05:51:47.9605784Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-29T05:51:47.9613812Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-29T05:51:47.9837385Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-29T05:51:48.0067392Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-29T05:51:48.3953679Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-29T05:51:48.4175916Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-29T05:51:48.8491666Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-29T05:51:48.8723903Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-29T05:51:49.2928452Z Cleaning up orphan processes
verify	Complete job	2026-12-29T05:51:49.3067294Z Terminate orphan process: pid (5356) (MSBuild)
verify	Complete job	2026-12-29T05:51:49.3184930Z Terminate orphan process: pid (6368) (conhost)
verify	Complete job	2026-12-29T05:51:49.3275883Z Terminate orphan process: pid (196) (VBCSCompiler)
verify	Complete job	2026-12-29T05:51:49.3421259Z Terminate orphan process: pid (1492) (conhost)
verify	Complete job	2026-12-29T05:51:49.3499697Z Terminate orphan process: pid (1876) (vctip)
verify	Complete job	2026-12-29T05:51:49.3590757Z Terminate orphan process: pid (3436) (mspdbsrv)
verify	Complete job	2026-12-29T05:51:49.3707538Z Terminate orphan process: pid (6404) (VBCSCompiler)
verify	Complete job	2026-12-29T05:51:49.3871713Z Terminate orphan process: pid (1984) (conhost)
verify	Complete job	2026-12-29T05:51:49.3924183Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
