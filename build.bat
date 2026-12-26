@echo off
setlocal
cd /d "%~dp0"
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if not exist "%VSWHERE%" goto missing
for /f "usebackq tokens=*" %%i in (`"%VSWHERE%" -latest -products * -requires Microsoft.Component.MSBuild Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -find MSBuild\**\Bin\MSBuild.exe`) do set "MSBUILD=%%i"
if not defined MSBUILD goto missing
dotnet run --project tests\CoreTests.csproj -c Release
if errorlevel 1 goto failed
"%MSBUILD%" WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir="%~dp0artifacts\publish/"
if errorlevel 1 goto failed
echo WinTP output: artifacts\publish
echo Keep ALL files together, including WinTP.Bench.dll and LICENSES.
exit /b 0
:missing
echo Install .NET 8 SDK and Visual Studio 2022 Build Tools with C++ Desktop and Windows SDK.
echo Or download the complete installer or portable ZIP from GitHub Releases.
:failed
pause
exit /b 1
