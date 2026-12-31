# WinTP CI failure log
https://github.com/UNSA-studio/WKIC/actions/runs/52903435316
30e462de1b8354b02b4e448fbfc4c68b0da692df
failure
verify	Set up job	﻿2026-12-31T04:44:27.8794009Z Current runner version: '2.338.2'
verify	Set up job	2026-12-31T04:44:27.8835233Z ##[group]Runner Image Provisioner
verify	Set up job	2026-12-31T04:44:27.8835858Z Hosted Compute Agent
verify	Set up job	2026-12-31T04:44:27.8836314Z Version: 20261207.648
verify	Set up job	2026-12-31T04:44:27.8836748Z Commit: 28fb6ac5947595b6550f32bd231881ac121b6eb5
verify	Set up job	2026-12-31T04:44:27.8837255Z Build Date: 2026-12-07T12:11:09Z
verify	Set up job	2026-12-31T04:44:27.8837733Z Worker ID: {04403697-7777-4768-b769-f045f7583c0a}
verify	Set up job	2026-12-31T04:44:27.8838219Z Region: westus2
verify	Set up job	2026-12-31T04:44:27.8838586Z Cloud: Azure
verify	Set up job	2026-12-31T04:44:27.8838952Z ##[endgroup]
verify	Set up job	2026-12-31T04:44:27.8839881Z ##[group]Operating System
verify	Set up job	2026-12-31T04:44:27.8840334Z Microsoft Windows Server 2022
verify	Set up job	2026-12-31T04:44:27.8840759Z 10.0.20348
verify	Set up job	2026-12-31T04:44:27.8841131Z Datacenter
verify	Set up job	2026-12-31T04:44:27.8841488Z ##[endgroup]
verify	Set up job	2026-12-31T04:44:27.8841861Z ##[group]Runner Image
verify	Set up job	2026-12-31T04:44:27.8842270Z Image: windows-2022
verify	Set up job	2026-12-31T04:44:27.8842663Z Version: 20261213.394.1
verify	Set up job	2026-12-31T04:44:27.8843426Z Included Software: https://github.com/actions/runner-images/blob/win22/20261213.394/images/windows/Windows2022-Readme.md
verify	Set up job	2026-12-31T04:44:27.8845051Z Image Release: https://github.com/actions/runner-images/releases/tag/win22%2F20261213.394
verify	Set up job	2026-12-31T04:44:27.8845752Z ##[endgroup]
verify	Set up job	2026-12-31T04:44:27.8846546Z ##[group]GITHUB_TOKEN Permissions
verify	Set up job	2026-12-31T04:44:27.8848043Z Contents: read
verify	Set up job	2026-12-31T04:44:27.8848464Z Metadata: read
verify	Set up job	2026-12-31T04:44:27.8848833Z ##[endgroup]
verify	Set up job	2026-12-31T04:44:27.8850465Z Secret source: Actions
verify	Set up job	2026-12-31T04:44:27.8851111Z Cache mode: write
verify	Set up job	2026-12-31T04:44:27.8851626Z Prepare workflow directory
verify	Set up job	2026-12-31T04:44:27.9115320Z Prepare all required actions
verify	Set up job	2026-12-31T04:44:27.9184069Z Getting action download info
verify	Set up job	2026-12-31T04:44:28.4501154Z Download action repository 'actions/checkout@v4' (SHA:11d5960a326750d5838078e36cf38b85af677262)
verify	Set up job	2026-12-31T04:44:28.6196741Z Download action repository 'actions/setup-dotnet@v4' (SHA:67a3573c9a986a3f9c594539f4ab511d57bb3ce9)
verify	Set up job	2026-12-31T04:44:28.9467419Z Download action repository 'microsoft/setup-msbuild@v2' (SHA:6fb02220983dee41ce7ae257b6f4d8f9bf5ed4ce)
verify	Set up job	2026-12-31T04:44:29.0989140Z Download action repository 'actions/upload-artifact@v4' (SHA:ea165f8d65b6e75b540449e92b4886f43607fa02)
verify	Set up job	2026-12-31T04:44:30.0164813Z Complete job name: verify
verify	Run actions/checkout@v4	﻿2026-12-31T04:44:30.1773143Z ##[group]Run actions/checkout@v4
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1774712Z with:
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1775485Z   persist-credentials: false
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1776324Z   repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1783515Z   token: ***
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1784187Z   ssh-strict: true
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1784891Z   ssh-user: git
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1785570Z   clean: true
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1786291Z   sparse-checkout-cone-mode: true
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1787121Z   fetch-depth: 1
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1787814Z   fetch-tags: false
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1788521Z   show-progress: true
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1789242Z   lfs: false
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1789912Z   submodules: false
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1790650Z   set-safe-directory: true
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1791497Z   allow-unsafe-pr-checkout: false
verify	Run actions/checkout@v4	2026-12-31T04:44:30.1792510Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:30.2991789Z Syncing repository: UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:44:30.2995606Z ##[group]Getting Git version info
verify	Run actions/checkout@v4	2026-12-31T04:44:30.2996607Z Working directory is 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T04:44:30.3629085Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1297961Z git version 2.56.1.windows.2
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1373566Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1381081Z Temporarily overriding HOME='D:\a\_temp\b0446920-6f7b-4c47-9c8e-b2fbd924c433' before making global git config changes
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1382480Z Adding repository directory to the temporary git global config as a safe directory
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1383466Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1834546Z Deleting the contents of 'D:\a\WKIC\WKIC'
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1838756Z ##[group]Initializing the repository
verify	Run actions/checkout@v4	2026-12-31T04:44:31.1845884Z [command]"C:\Program Files\Git\bin\git.exe" init D:\a\WKIC\WKIC
verify	Run actions/checkout@v4	2026-12-31T04:44:31.6868482Z Initialized empty Git repository in D:/a/WKIC/WKIC/.git/
verify	Run actions/checkout@v4	2026-12-31T04:44:31.6901045Z [command]"C:\Program Files\Git\bin\git.exe" remote add origin https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:44:31.7523873Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:31.7524350Z ##[group]Disabling automatic garbage collection
verify	Run actions/checkout@v4	2026-12-31T04:44:31.7535468Z [command]"C:\Program Files\Git\bin\git.exe" config --local gc.auto 0
verify	Run actions/checkout@v4	2026-12-31T04:44:31.7766986Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:31.7767369Z ##[group]Setting up auth
verify	Run actions/checkout@v4	2026-12-31T04:44:31.7776786Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T04:44:31.8009782Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:44:34.1493563Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:44:34.1728424Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:44:34.5866702Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T04:44:34.6108586Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T04:44:35.0142983Z [command]"C:\Program Files\Git\bin\git.exe" config --local http.https://github.com/.extraheader "AUTHORIZATION: basic ***"
verify	Run actions/checkout@v4	2026-12-31T04:44:35.0384795Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:35.0385330Z ##[group]Fetching the repository
verify	Run actions/checkout@v4	2026-12-31T04:44:35.0398817Z [command]"C:\Program Files\Git\bin\git.exe" -c protocol.version=2 fetch --no-tags --prune --no-recurse-submodules --depth=1 origin +30e462de1b8354b02b4e448fbfc4c68b0da692df:refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5174333Z From https://github.com/UNSA-studio/WKIC
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5175186Z  * [new ref]         30e462de1b8354b02b4e448fbfc4c68b0da692df -> origin/main
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5199980Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5200607Z ##[group]Determining the checkout info
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5202003Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5210431Z [command]"C:\Program Files\Git\bin\git.exe" sparse-checkout disable
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5473264Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all extensions.worktreeConfig
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5721904Z ##[group]Checking out the ref
verify	Run actions/checkout@v4	2026-12-31T04:44:42.5722472Z [command]"C:\Program Files\Git\bin\git.exe" checkout --progress --force -B main refs/remotes/origin/main
verify	Run actions/checkout@v4	2026-12-31T04:44:43.2521559Z Switched to a new branch 'main'
verify	Run actions/checkout@v4	2026-12-31T04:44:43.2531863Z branch 'main' set up to track 'origin/main'.
verify	Run actions/checkout@v4	2026-12-31T04:44:43.2708547Z ##[endgroup]
verify	Run actions/checkout@v4	2026-12-31T04:44:43.3001593Z [command]"C:\Program Files\Git\bin\git.exe" log -1 --format=%H
verify	Run actions/checkout@v4	2026-12-31T04:44:43.3251403Z 30e462de1b8354b02b4e448fbfc4c68b0da692df
verify	Run actions/checkout@v4	2026-12-31T04:44:43.3290209Z ##[group]Removing auth
verify	Run actions/checkout@v4	2026-12-31T04:44:43.3299957Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Run actions/checkout@v4	2026-12-31T04:44:43.3547400Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:44:43.8112573Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:44:43.8331983Z http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:44:43.8363093Z [command]"C:\Program Files\Git\bin\git.exe" config --local --unset-all http.https://github.com/.extraheader
verify	Run actions/checkout@v4	2026-12-31T04:44:43.8635780Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Run actions/checkout@v4	2026-12-31T04:44:44.2999839Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Run actions/checkout@v4	2026-12-31T04:44:44.3237639Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Run actions/checkout@v4	2026-12-31T04:44:44.7366054Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	﻿2026-12-31T04:44:44.7659961Z ##[group]Run actions/setup-dotnet@v4
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:44.7660258Z with:
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:44.7660418Z   dotnet-version: 8.0.x
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:44.7660602Z   cache: false
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:44.7660753Z ##[endgroup]
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:44.8956984Z (node:1960) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:44.8957607Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:45.0280475Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Runtime dotnet -Channel LTS
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:46.7184322Z dotnet-install: .NET Core Runtime with version '10.0.16' is already installed.
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:46.8179563Z [command]"C:\Program Files\PowerShell\7\pwsh.exe" -NoLogo -Sta -NoProfile -NonInteractive -ExecutionPolicy Unrestricted -Command & 'D:\a\_actions\actions\setup-dotnet\v4\externals\install-dotnet.ps1' -SkipNonVersionedFiles -Channel 8.0
verify	Run actions/setup-dotnet@v4	2026-12-31T04:44:47.7063964Z dotnet-install: .NET Core SDK with version '8.0.428' is already installed.
verify	Run microsoft/setup-msbuild@v2	﻿2026-12-31T04:44:47.7802456Z ##[group]Run microsoft/setup-msbuild@v2
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:47.7802755Z with:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:47.7802939Z   msbuild-architecture: x86
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:47.7803119Z env:
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:47.7803264Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:47.7803450Z ##[endgroup]
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:47.8774810Z [command]C:\ProgramData\Chocolatey\bin\vswhere.exe -products * -requires Microsoft.Component.MSBuild -property installationPath -latest
verify	Run microsoft/setup-msbuild@v2	2026-12-31T04:44:48.9837956Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise
verify	Keyboard, inspection and sequence regression checks	﻿2026-12-31T04:44:49.0089814Z ##[group]Run New-Item artifacts -ItemType Directory -Force | Out-Null
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0090332Z ^[[36;1mNew-Item artifacts -ItemType Directory -Force | Out-Null^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0090780Z ^[[36;1mdotnet run --project tests/CoreTests.csproj -c Release 2>&1 | Tee-Object artifacts/core-tests.txt^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0091517Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Core tests failed' }^[[0m
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0778673Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0778983Z env:
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0779184Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:44:49.0779386Z ##[endgroup]
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2449880Z PASS: 104 distinct key definitions
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2453011Z PASS: unique key IDs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2455217Z PASS: hook VK_LCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2456996Z PASS: hook VK_RCONTROL
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2458955Z PASS: hook VK_RMENU
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2461201Z PASS: right Shift
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2463538Z PASS: numpad Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2466188Z PASS: main Enter distinct
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2467956Z PASS: NumLock off: numpad 7 is not Home
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2470132Z PASS: extended Home is not numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2472014Z PASS: left Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2474123Z PASS: right Win
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2975772Z PASS: guide starts with Esc
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.2979856Z PASS: synthetic input cannot pass hardware test
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3027805Z PASS: press feedback, await release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3029920Z PASS: held key is not skipped for not being pressed
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3031684Z PASS: release confirms and advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3033740Z PASS: deadline is not early
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3035495Z PASS: 3s timeout advances
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3037615Z PASS: late recovery updates same record
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3039684Z PASS: auto-repeat is not double Enter
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3041689Z PASS: two complete Enter presses finish
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3045546Z PASS: different Enter keys are not double-click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3047248Z PASS: TKL excludes only numpad
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3055386Z PASS: all 104 press/release cycles finish the queue
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3056085Z PASS: reset clears all result state
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3056631Z PASS: finish never fabricates release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3057213Z PASS: excluded keys do not change the TKL denominator
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3057842Z PASS: restart during a held key clears the old session
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3082954Z PASS: a stray mouse-up cannot create a click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3084721Z PASS: mouse chord and duplicate press
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3086394Z PASS: capture loss is not a physical release
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3087960Z PASS: five independent mouse button pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3089498Z PASS: retain small wheel deltas and both axes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3127936Z PASS: distinct concurrent contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3195486Z PASS: unique coverage including both corners
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3231596Z PASS: ignore lifted or out-of-pad contacts
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3233806Z PASS: touch capture loss preserves evidence
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.3860843Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4282771Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4287852Z PASS: valid PCM stereo header
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4289470Z PASS: silent opposite channel, limited level and fade endpoints
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4409997Z PASS: reject excessive test tone levels
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4411677Z PASS: never infer zero battery health from unavailable capacity
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4430873Z PASS: preserve reported ratios above design rather than inventing limits
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4600819Z PASS: report distinguishes untested, canceled and human confirmation
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4601574Z PASS: preserve notes per tool without extra report lines
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4603117Z PASS: reset clears notes
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4604219Z PASS: reset one tool without losing other records
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4814712Z PASS: four memory patterns complete in order
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4839818Z PASS: detect a changed word at a nonzero offset
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4841035Z PASS: bound allocation before work
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.4928338Z PASS: stop memory test during a pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5267878Z PASS: real temporary file write, flush, read, compare and cleanup
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5308331Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5519197Z PASS: cancel file check and clean up during write/read
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5587204Z PASS: unexpected I/O failures also close the temporary handle
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5591571Z PASS: never overwrite or remove pre-existing user files
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5723766Z PASS: different buttons do not create rapid-click pairs
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5725495Z PASS: a held key or duplicate down is not a complete click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5739394Z PASS: 50 ms boundary and user-visible rapid-click suggestion
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5740783Z PASS: do not round 50.001 ms into the detection window
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5742080Z PASS: timestamp rollback cannot underflow or create an extra click
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5743327Z PASS: a missing release breaks the comparison chain and blocks a false manual pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5744342Z PASS: side buttons use the same timing measurement
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5745319Z PASS: folder alone never requests a write
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5746369Z PASS: empty selection is rejected
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5747560Z PASS: disk requires an explicit absolute folder before starting
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.5748556Z PASS: invalid sample sizes cannot reach devices
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6000857Z PASS: a failed check and a missing battery do not mask independent results
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6001610Z PASS: batch completion is not a blanket hardware pass
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6003054Z PASS: stop preserves completed items, cancels the active one, and never starts the next
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6004625Z PASS: export distinguishes prior results from canceled or unstarted checks
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6005687Z PASS: reset does not retain stale sequence status
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6007232Z PASS: manual and audio checks cannot be queued
verify	Keyboard, inspection and sequence regression checks	2026-12-31T04:45:28.6008649Z All 75 regression checks passed.
verify	Portable native regression checks	﻿2026-12-31T04:45:28.8147508Z ##[group]Run msbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt
verify	Portable native regression checks	2026-12-31T04:45:28.8148447Z ^[[36;1mmsbuild native/NativeTests.vcxproj /t:Build /p:Configuration=Release /p:Platform=x64 /v:minimal 2>&1 | Tee-Object artifacts/native-tests-build.txt^[[0m
verify	Portable native regression checks	2026-12-31T04:45:28.8149043Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression build failed' }^[[0m
verify	Portable native regression checks	2026-12-31T04:45:28.8149587Z ^[[36;1m& (Resolve-Path artifacts/native-tests/x64/Release/WinTP.NativeTests.exe).Path 2>&1 | Tee-Object artifacts/native-tests.txt^[[0m
verify	Portable native regression checks	2026-12-31T04:45:28.8150089Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'Native regression tests failed' }^[[0m
verify	Portable native regression checks	2026-12-31T04:45:28.8261915Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Portable native regression checks	2026-12-31T04:45:28.8262195Z env:
verify	Portable native regression checks	2026-12-31T04:45:28.8262355Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Portable native regression checks	2026-12-31T04:45:28.8262550Z ##[endgroup]
verify	Portable native regression checks	2026-12-31T04:45:34.2587614Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Portable native regression checks	2026-12-31T04:45:36.7296131Z 
verify	Portable native regression checks	2026-12-31T04:45:42.1642667Z   NativeTests.cpp
verify	Portable native regression checks	2026-12-31T04:45:48.0461642Z   lz4.c
verify	Portable native regression checks	2026-12-31T04:45:57.6325580Z   NativeTests.vcxproj -> D:\a\WKIC\WKIC\artifacts\native-tests\x64\Release\WinTP.NativeTests.exe
verify	Portable native regression checks	2026-12-31T04:45:57.8298000Z PASS LZ4 1.10.0 round trips, empty result rejection and sprite motion
verify	Build WinUI 3, C++ and LZ4	﻿2026-12-31T04:45:57.8587650Z ##[group]Run $publish = Join-Path $pwd 'artifacts/publish/'
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8588111Z ^[[36;1m$publish = Join-Path $pwd 'artifacts/publish/'^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8588668Z ^[[36;1mmsbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="$publish" /v:minimal 2>&1 | Tee-Object artifacts/build-log.txt^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8589240Z ^[[36;1mif ($LASTEXITCODE -ne 0) { throw 'WinTP build failed' }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8590082Z ^[[36;1mforeach ($name in 'WinTP.exe','WinTP.Bench.dll','WinARP.exe','resources.pri','Theme.xaml','assets/app.ico','THIRD_PARTY_NOTICES.md','LICENSES/LZ4.txt','LICENSES/raylib.txt','LICENSES/DirectX-SDK-Samples.txt') { if (!(Test-Path (Join-Path $publish $name))) { throw "Missing $name" } }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8621481Z shell: C:\Program Files\PowerShell\7\pwsh.EXE -command ". '{0}'"
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8621767Z env:
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8621945Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:57.8622145Z ##[endgroup]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:58.1739691Z MSBuild version 17.14.60+43b635718 for .NET Framework
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:45:58.1941480Z 
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:03.2386944Z   Determining projects to restore...
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:05.1147629Z   Restored D:\a\WKIC\WKIC\Hook\WinTP.Hook.csproj (in 377 ms).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:48.3031347Z   Restored D:\a\WKIC\WKIC\WinTP.csproj (in 44.02 sec).
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:48.7036306Z   Bench.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:51.7746147Z   lz4.c
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:52.8225624Z      Creating library D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.lib and object D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.exp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.1006935Z   WinTP.Bench.vcxproj -> D:\a\WKIC\WKIC\native\bin\x64\Release\WinTP.Bench.dll
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.1465134Z C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Microsoft\VC\v170\Microsoft.CppBuild.targets(538,5): warning MSB8028: The intermediate directory (D:\a\WKIC\WKIC\native\obj\x64\Release\) contains files shared from another project (WinTP.Bench.vcxproj).  This can lead to incorrect clean and rebuild behavior. [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.1889380Z   WinARP.cpp
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2341622Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9): warning C4005: 'UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2350500Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(5,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2351002Z       'UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2351345Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2352817Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9): warning C4005: '_UNICODE': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2354338Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(6,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2354765Z       '_UNICODE' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2355122Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2356373Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9): warning C4005: 'WIN32_LEAN_AND_MEAN': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2357821Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(7,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2358282Z       'WIN32_LEAN_AND_MEAN' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2358686Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2359790Z ##[warning]D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9): warning C4005: 'NOMINMAX': macro redefinition [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2361183Z       D:\a\WKIC\WKIC\native\winarp\WinARP.cpp(8,9):
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2361605Z       'NOMINMAX' previously declared on the command line
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:53.2361959Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6671018Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(28,13): error C2065: 'SERVICE_QUERY_SERVICE_CONFIG': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6672608Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6672834Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6673706Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(28,43): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6676947Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6677263Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6678351Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(28,50): error C2065: 'SERVICE_QUERY_SERVICE_CONFIG': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6679353Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6679624Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6680316Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(28,79): error C2059: syntax error: ')' [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6681399Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6681606Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6682387Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(29,17): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6683333Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6683591Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6684289Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(29,49): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6685233Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6685548Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6686151Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(30,28): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6687326Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6687562Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6688326Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(32,18): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6689240Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6689440Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6701089Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(86,10): error C2632: 'bool' followed by 'char' is illegal [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6702819Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6703152Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6704286Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(86,16): error C2513: 'bool': no variable declared before '=' [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6705455Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6705661Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6710691Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(92,43): error C2513: 'char': no variable declared before '=' [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6714489Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6715179Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6716340Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(96,12): error C2062: type 'char' unexpected [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6717629Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6718035Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6719740Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(117,13): error C2065: 'SERVICE_QUERY_SERVICE_CONFIG': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6721184Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6721511Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6722461Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(117,43): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6723886Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6724230Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6725445Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(117,50): error C2065: 'SERVICE_QUERY_SERVICE_CONFIG': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6727277Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6727605Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6728756Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(117,79): error C2059: syntax error: ')' [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6730010Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6731262Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6732300Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(118,17): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6733671Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6733985Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6734958Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(118,49): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6736181Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6736478Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6737430Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(118,79): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6738715Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6739040Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6740006Z ##[error]D:\a\WKIC\WKIC\native\winarp\syschecks.inc(119,18): error C2065: 'cfg': undeclared identifier [D:\a\WKIC\WKIC\native\WinARP.vcxproj]
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6741258Z   (compiling source file 'winarp/WinARP.cpp')
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.6741457Z   
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.9435259Z ^[[31;1mException: ^[[0mD:\a\_temp\50e5237a-0e4d-44aa-83f9-68eeb36522de.ps1:4^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.9435744Z ^[[31;1m^[[0m^[[36;1mLine |^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.9436168Z ^[[31;1m^[[0m^[[36;1m^[[36;1m   4 | ^[[0m if ($LASTEXITCODE -ne 0) { ^[[36;1mthrow 'WinTP build failed'^[[0m }^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.9436814Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m     | ^[[31;1m                            ~~~~~~~~~~~~~~~~~~~~~~~~~~^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.9437512Z ^[[31;1m^[[0m^[[36;1m^[[36;1m^[[0m^[[36;1m^[[0m^[[36;1m^[[31;1m^[[31;1m^[[36;1m     | ^[[31;1mWinTP build failed^[[0m
verify	Build WinUI 3, C++ and LZ4	2026-12-31T04:46:54.9599668Z ##[error]Process completed with exit code 1.
verify	Retain test logs and synthetic screenshots	﻿2026-12-31T04:46:54.9750693Z ##[group]Run actions/upload-artifact@v4
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9751156Z with:
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9751316Z   name: WinTP-verification
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9751552Z   path: artifacts/*.txt
verify	Retain test logs and synthetic screenshots	artifacts/ui-smoke/*
verify	Retain test logs and synthetic screenshots	
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9751774Z   if-no-files-found: warn
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9751945Z   compression-level: 6
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9752097Z   overwrite: false
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9752255Z   include-hidden-files: false
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9752416Z env:
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9752559Z   DOTNET_ROOT: C:\Program Files\dotnet
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:54.9752742Z ##[endgroup]
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.1301731Z (node:3712) [DEP0040] DeprecationWarning: The `punycode` module is deprecated. Please use a userland alternative instead.
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.1302341Z (Use `node --trace-deprecation ...` to show where the warning was created)
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.1360202Z With the provided path, there will be 4 files uploaded
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.1364098Z Artifact name is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.1365385Z Root directory input is valid!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.4995642Z Beginning upload of artifact content to blob storage
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.5194540Z (node:3712) [DEP0169] DeprecationWarning: `url.parse()` behavior is not standardized and prone to errors that have security implications. Use the WHATWG URL API instead. CVEs are not issued for `url.parse()` vulnerabilities.
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.7808696Z Uploaded bytes 3048
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.8546436Z Finished uploading artifact content to blob storage!
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.8547147Z SHA256 digest of uploaded artifact zip is bb7d1e9ec7c5c2920b5eac6b2f73b256a3ade248b84bc508749e436dd03c5750
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:55.8548428Z Finalizing artifact upload
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:56.2233415Z Artifact WinTP-verification.zip successfully finalized. Artifact ID 18304492979
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:56.2234688Z Artifact WinTP-verification has been successfully uploaded! Final size is 3048 bytes. Artifact ID is 18304492979
verify	Retain test logs and synthetic screenshots	2026-12-31T04:46:56.2241984Z Artifact download URL: https://github.com/UNSA-studio/WKIC/actions/runs/52903435316/artifacts/18304492979
verify	Post Run actions/checkout@v4	﻿2026-12-31T04:46:56.2524504Z Post job cleanup.
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.3895976Z [command]"C:\Program Files\Git\bin\git.exe" version
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.4129423Z git version 2.56.1.windows.2
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.4177215Z Temporarily overriding HOME='D:\a\_temp\ecf49355-af74-4246-aefe-0df105630baa' before making global git config changes
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.4177869Z Adding repository directory to the temporary git global config as a safe directory
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.4186116Z [command]"C:\Program Files\Git\bin\git.exe" config --global --add safe.directory D:\a\WKIC\WKIC
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.4447310Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp core\.sshCommand
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.4701329Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'core\.sshCommand' && git config --local --unset-all 'core.sshCommand' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.9154392Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp http\.https\:\/\/github\.com\/\.extraheader
verify	Post Run actions/checkout@v4	2026-12-31T04:46:56.9403706Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "sh -c \"git config --local --name-only --get-regexp 'http\.https\:\/\/github\.com\/\.extraheader' && git config --local --unset-all 'http.https://github.com/.extraheader' || :\""
verify	Post Run actions/checkout@v4	2026-12-31T04:46:57.3789933Z [command]"C:\Program Files\Git\bin\git.exe" config --local --name-only --get-regexp ^includeIf\.gitdir:
verify	Post Run actions/checkout@v4	2026-12-31T04:46:57.4055160Z [command]"C:\Program Files\Git\bin\git.exe" submodule foreach --recursive "git config --local --show-origin --name-only --get-regexp remote.origin.url"
verify	Complete job	﻿2026-12-31T04:46:57.8765228Z Cleaning up orphan processes
verify	Complete job	2026-12-31T04:46:57.9038655Z Terminate orphan process: pid (3760) (MSBuild)
verify	Complete job	2026-12-31T04:46:57.9171360Z Terminate orphan process: pid (4848) (conhost)
verify	Complete job	2026-12-31T04:46:57.9369595Z Terminate orphan process: pid (6412) (VBCSCompiler)
verify	Complete job	2026-12-31T04:46:57.9506223Z Terminate orphan process: pid (3008) (conhost)
verify	Complete job	2026-12-31T04:46:57.9557565Z Terminate orphan process: pid (7380) (vctip)
verify	Complete job	2026-12-31T04:46:57.9661002Z Terminate orphan process: pid (8028) (mspdbsrv)
verify	Complete job	2026-12-31T04:46:57.9711296Z ##[warning]Node.js 20 is deprecated. The following actions target Node.js 20 but are being forced to run on Node.js 24: actions/checkout@v4, actions/setup-dotnet@v4, actions/upload-artifact@v4, microsoft/setup-msbuild@v2. For more information see: https://github.blog/changelog/2025-09-19-deprecation-of-node-20-on-github-actions-runners/
