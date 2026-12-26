# Windows Test Program-WinTP

原 Windows Keyboard Integrity Check 的 WinUI 3 迁移与扩展。项目、命名空间和主程序已更名为 **WinTP**；应用版本仍为 **1.0.0**，未升级版本号。

WinTP 将键盘完整性检测，以及 CPU、GPU 计算、2D 和 3D 短时测试集中在同一原生 **WinUI 3 / Windows App SDK** 界面里。不是 WinForms 换皮，不调用其它跑分软件的界面。窗口、导航和键盘图采用 C# 创建 Microsoft.UI.Xaml 原生控件，应用主题资源在启动时显式加载 Theme.xaml；不依赖旧 WinForms 布局或手工 DPI 缩放。

开发者：UNSA-studio · 联系：UNSA-studio@outlook.com

## 下载与系统要求

以仓库 **[Releases](https://github.com/UNSA-studio/WKIC/releases)** 中通过验证的 WinTP 构建为准：

- `WinTP-Setup-x64.exe`：包含运行库的完整安装程序。
- `WinTP-portable-x64.zip`：完整解压后运行 `WinTP.exe`。**不能只复制 EXE**；需要同目录中的 `.NET`、WinUI、`resources.pri`、`Theme.xaml` 和 `WinTP.Bench.dll` 等文件。
- `SHA256.txt`：对应两种交付包的 SHA-256。
- 随发布附上的 PNG、`PASS.json` 为自动化界面验证证据，不是实际硬件认证。

要求 **Windows 10 1809 / Windows 11，x64**，图形测试要求支持 **Direct3D 11 feature level 11_0** 的显卡与驱动。当前发布与测试平台是 x64；ARM64 为源码配置，未提供已验收的 ARM64 下载。不再支持 Windows 7 / 8。

应用以管理员身份运行。键盘模块保留原先约定的普通权限报错：

> Windows键盘完整性检测需要依靠管理员运行,请使用管理员权限打开

仓库历史地址暂保留 `WKIC`，以免已有 Git 引用失效；这不影响应用、工程和发布包使用 WinTP 名称。`legacy/WinForms` 仅保存旧版源码，不参与编译。旧 `dist/WindowsKeyboardIntegrityCheck.exe` 不代表当前 WinTP 版本，请勿用它验证新功能。

## 快速性能测试

首页可手动勾选项目，选择每项 **3 / 5 / 10 秒**，点击开始；各项按顺序执行，不在启动时自动施加负载。支持停止、进度、实际设备名、已完成结果保留、TXT 报告导出。图形结果显示实际离屏帧，不是示意图。

|项目|真实工作负载|显示结果|
|---|---|---|
|CPU|LZ4 单线程，对 1 MiB 固定混合可压缩数据进行压缩及解压，核对还原内容|MiB/s，以原始输入量计算的往返处理吞吐量|
|GPU 计算|DirectCompute 结构化缓冲区，对 1,048,576 组整数与浮点数相加，逐项核对输出|百万组/秒，每组含一次整数和一次浮点加法|
|2D|Bunnymark 运动与反弹逻辑，8,192 个程序生成图元，D3D11 实例化|960 × 540 离屏完成 FPS|
|3D|4,096 个彩色旋转立方体，实例化、矩阵变换与深度测试|960 × 540 离屏完成 FPS|

**计时口径与限制：**

- 初始化、一次预热和末帧读回不计入计时。GPU 包含 CPU 提交、运动更新和等待 GPU 命令真正完成的开销；不是纯 GPU 时间戳，也不是 TFLOPS。
- 不做跨项目加权总分，不冒充 PassMark、3DMark 或其它软件的成绩。离屏 FPS 不等于游戏帧率。
- CPU 为单线程压缩往返测试，不代表全部多核、内存或应用性能。
- 无硬件加速、远程会话限制或驱动错误时明确显示失败原因，不悄悄用软件渲染制造“显卡分数”。
- 只有 `--smoke-test=<目录>` 自动化模式使用 **WARP 软件渲染**，所有结果标为“功能验证通过（非跑分）”。该模式不安装键盘钩子。
- 测试会短暂提高 CPU/GPU 负载并发热；有散热、供电或稳定性问题时不要运行。停止会在当前有限批次后生效；离开测试页或关闭窗口也会请求停止。

## 保留的键盘检测

1. 阅读可触摸滚动的说明，勾选同意，查看设备及驱动采集过程。
2. 按闪烁高亮顺序按下并松开。收到按下即亮主题色，收到抬起才确认完整响应。
3. 3 秒未按下自动跳到下一键；一直按住不当作“没有按下”。超时键在结束前可以补测。
4. 双击**同一实体回车键**结束，必须有两次完整按下／松开；长按重复不算双击。左下角“完成检测”为鼠标和触屏兜底。
5. `Ctrl+Alt+Shift+Q` 紧急释放。离开页面、失去焦点、关闭窗口、UI 超时均解除接管。
6. 结果页显示键盘图；点击单键后显示该键 VK、扫描码、扩展位、按下／抬起／重复次数、时间和累计按住时长。
7. 设备、账户、用户组与硬件数据自动换行，长内容使用原生滚动区域。窄屏下键盘优先排在信息栏上方。

状态明确区分：完整响应、超时未响应／疑似故障、缺少抬起、未检测。**没有响应不等于已经证明硬件损坏**；Win Lock、布局、无此键、固件和驱动均可能影响反馈。支持 104 键 ANSI 与 87 键 TKL；多个键盘的输入合并记录，不声称事件已绑定单一设备。

测试时通过独立线程的 `WH_KEYBOARD_LL` 钩子抑制通常的 Win 键、Alt+Tab 等输入；**不能拦截 Ctrl+Alt+Del 或安全桌面**，Fn 等厂商键也不一定发送普通键盘事件。注入标志为真的模拟事件不算物理键盘通过。硬件生产年份未知时保留未知，不用驱动日期冒充出厂日期。

## 用了哪些开源代码

完整上游提交、文件路径、SHA-256、改动范围、作者声明和授权全文都在 **[THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)**，并复制到安装目录和免安装包。设置页可以直接查看，不需要联网。

|上游|许可证|本项目实际采用部分|
|---|---|---|
|[LZ4 v1.10.0](https://github.com/lz4/lz4/tree/v1.10.0)，Yann Collet|BSD-2-Clause|原样编译 `lib/lz4.c` / `lib/lz4.h`，不引入 GPL 命令行程序或其基准测试代码|
|[raylib 5.5](https://github.com/raysan5/raylib/tree/5.5)，Ramon Santamaria|Zlib|改编 Bunnymark 的运动与反弹循环；保留声明，标明修改；不使用原兔子贴图、不集成完整 raylib|
|[Microsoft DirectX SDK Samples](https://github.com/microsoft/DirectX-SDK-Samples)|MIT|Tutorial05 的彩色立方体与变换示例、BasicCompute11 的结构化缓冲区计算分支；去掉旧框架并接入本项目 D3D11 驱动代码|

不是仅提供下载链接：上述代码由本仓库编译进 `WinTP.Bench.dll`。重新分发时必须保留对应许可与声明；上游名称、邮箱或签名不表示微软或其它上游作者认可本应用。

WinUI / Windows App SDK、System.Management、.NET 运行库遵循各自原始许可；NuGet 版本固定于 `WinTP.csproj`，保留运行库附带的声明。

## 免费签名与图标

应用 EXE、托管 DLL、原生基准测试 DLL 和安装 EXE 均签名；证书主题为：

```text
CN=UNSA-studio, O=UNSA-studio, E=UNSA-studio@outlook.com, C=CN
```

没有配置私有证书时 CI 生成免费自签名证书，随包放置公钥 `.cer`，**不自动导入受信任根证书**。每次新生成的证书不同；名称和邮箱本身不证明发布者身份。自签名不能消除所有“未知发布者”或 SmartScreen 警告，不冒用微软签名。

需要稳定证书时可在仓库 Secrets 中配置 `SIGNING_PFX`（base64）和 `SIGNING_PASSWORD`，私钥不进 Git，也不进入发布包。EXE、窗口与任务栏使用同一个 `assets/app.ico`。

## 构建与验证

Windows 构建环境：.NET 8 SDK、Visual Studio 2022 MSBuild、C++ 桌面工具集 v143 与 Windows SDK；安装包另需 Inno Setup 6.3+。

```powershell
dotnet run --project tests/CoreTests.csproj -c Release
msbuild WinTP.csproj /restore /t:Publish /p:Configuration=Release /p:Platform=x64 /p:PublishDir=artifacts/publish/
pwsh -File packaging/Package.ps1 -PublishPath artifacts/publish
```

发布目标会用 Windows SDK MakePri 自动生成根 `resources.pri`；只聚合依赖 PRI，避免重复索引相同的松散资源。不要手工删掉这个文件。

或使用 `build.bat`。不能仅用旧版 WinForms 的 `csc.exe`，也不应使用缺少 C++ 工具链的 `dotnet publish` 替代完整构建。

CI 按顺序执行：

1. 键盘纯逻辑回归、LZ4 往返／空结果拒绝、2D 运动边界检查。
2. MSVC 编译本地 C++、LZ4 和WinUI 3 资源与原生控件代码。
3. 实际启动窗口：WARP 跑通 GPU/2D/3D 并读取最终图像、取消性能测试、模拟键盘状态与点击记录、检查键盘尺寸和全部键位、测试说明页滚动、渲染浅色／深色／窄窗 PNG。
4. 检查签名与运行库／许可证齐全，生成自包含 ZIP 和安装 EXE。
5. 只有验证成功才发布 Release；每个构建标签对应实际源码提交，产品版本仍是 1.0.0。

**自动化功能验证不等于真机性能或触屏验收。** 实体按键、Win 键接管、触屏手势、不同驱动及显示缩放仍需 Windows 真机复测。

## 主要目录

```text
App.cs / MainWindow.cs    WinUI 3 资源与 C# 原生控件布局
Benchmarks/                性能测试界面、P/Invoke、结果与报告
native/                    D3D11、上游改编与原样 LZ4 源码
Core/                      键盘状态机与独立钩子线程
Controls/                  原生可点击键盘图
Services/                  设备采集、完整报告、保存对话框
LICENSES/                  上游许可原文
tests/                     C# 与 C++ 回归检查
packaging/                 自签名、安装器和完整包检查
legacy/WinForms/            历史源码，不编译
```
