# Windows Test Program-WinTP

原 Windows Keyboard Integrity Check 的 WinUI 3 迁移与扩展。项目、命名空间和主程序已更名为 **WinTP**；应用版本仍为 **1.0.0**，未升级版本号。

WinTP 将七项验机工具、键盘完整性检测和 CPU、GPU 计算、2D、3D 短时测试集中在同一原生 **WinUI 3 / Windows App SDK** 界面里。不是 WinForms 换皮，不调用其它跑分软件的界面。窗口、导航和键盘图采用 C# 创建 Microsoft.UI.Xaml 原生控件，应用在启动后注册 WinUI 标准控件资源与 XAML 元数据提供者；不依赖旧 WinForms 布局或手工 DPI 缩放。

开发者：UNSA-studio · 联系：UNSA-studio@outlook.com

## 开发构建与系统要求

以下为本地打包或 CI 验证产物。**推送和自动构建不会创建 GitHub Release 或标签。**

- `WinTP-Setup-x64.exe`：包含运行库的完整安装程序。
- `WinTP-portable-x64.zip`：完整解压后运行 `WinTP.exe`。**不能只复制 EXE**；需要同目录中的 `.NET`、WinUI、`resources.pri`、`Theme.xaml` 和 `WinTP.Bench.dll` 等文件。
- `SHA256.txt`：对应两种交付包的 SHA-256。
- CI 验证通过后，同一提交的 `WinTP-Setup-x64.exe`、`WinTP-portable-x64.zip` 与 `SHA256.txt` 会自动提交到本仓库 `dist/`，不创建 Release 或标签。免登录直链：<https://raw.githubusercontent.com/UNSA-studio/WKIC/main/dist/WinTP-Setup-x64.exe>、<https://raw.githubusercontent.com/UNSA-studio/WKIC/main/dist/WinTP-portable-x64.zip>，校验值见 <https://raw.githubusercontent.com/UNSA-studio/WKIC/main/dist/SHA256.txt>。下载后请先核对 SHA-256。
- CI 留存的 PNG、`PASS.json` 为自动化界面验证证据，不是实际硬件认证。

要求 **Windows 10 1809 / Windows 11，x64**，图形测试要求支持 **Direct3D 11 feature level 11_0** 的显卡与驱动。当前构建与测试平台是 x64；ARM64 为源码配置，未提供已验收的 ARM64 下载。不再支持 Windows 7 / 8。

应用以管理员身份运行。键盘模块保留原先约定的普通权限报错：

> Windows键盘完整性检测需要依靠管理员运行,请使用管理员权限打开

仓库历史地址暂保留 `WKIC`，以免已有 Git 引用失效；这不影响应用、工程和发布包使用 WinTP 名称。`legacy/WinForms` 仅保存旧版源码，不参与编译。旧 `dist/WindowsKeyboardIntegrityCheck.exe` 不代表当前 WinTP 版本，请勿用它验证新功能。

## 验机工具

点击顶部 **验机工具**，在左侧选择项目；窄窗口用下拉框切换。无需先接管键盘，也不会自动播放声音、读取电池或写入磁盘。可逐项重置和复测。试验期间切到其他页面会请求停止，当前文件操作或短提示音可能要等片刻才能结束。

**连续检查**：点验机工具底部的「连续检查」，勾选项目后再点「开始检查」。默认选中内存和电池，不写磁盘。执行顺序是内存 → 电池 → 磁盘；内存和磁盘可分别选择 16、32、64、128 或 256 MiB。磁盘必须单独勾选并指定本地目录，否则整轮不能启动。取消勾选、返回单项或本轮结束都会清除连续检查的磁盘选择。屏幕、扬声器、鼠标和触控仍需手动操作。

单项失败或无电池时仍会继续执行后续项。点「停止检查」或离开验机页会请求取消，已完成结果保留；本轮进行中的项目标为「已取消」，排在后面的标为「未执行」。汇总先列出最近一轮连续检查，再列出各单项最新记录，便于识别上轮遗留的数据。

|项目|操作与结果|判断边界|
|---|---|---|
|屏幕|将窗口移到目标显示器，选起始图案再全屏。黑、白、红、绿、蓝、中灰和 16 级灰阶；轻触或右方向键前进，左方向键返回，Esc／切换窗口／闲置 60 秒退出。|检查亮点、暗点、色斑、漏光和层次；看完 7 图才可手动确认。|
|扬声器|先调小设备音量。左右各播放一次 440 Hz、0.7 秒的正弦波，另一路静音；调整信号幅度不会更改系统音量。|默认输出设备，可能受单声道、声道映射或音效影响；方向、失真需人耳确认。|
|鼠标|慢速单击测试框，观察五键按下／释放次数、滚轮增量与同键最短点击间隔。两次完整点击的按下时间相差 ≤ 50 ms 时，按键列出次数并建议复测。|阈值仅作提示，快速手动点击也可能触发，不自动判坏。丢失捕获时不补造抬起；次数不匹配需重置复测。|
|触控|多指按住，再划过 8 × 5 格测试区，检查漏触。显示实时、峰值触点与覆盖数。|仅触屏手指输入，覆盖整个测试区后可人工确认；峰值不是设备上限，也不代表整块面板。|
|内存|选 16–256 MiB，按交替位、位置和反码做四轮整块写入和逐字核对。|先检查可用空间并预留 256 MiB，仅当前进程抽检；不能代替离线全内存检测。|
|磁盘|选普通本地文件夹及 16–256 MiB 样本，点击开始才创建唯一临时文件，分块写入、刷盘、回读并逐字节比对。|预留 128 MiB，拒绝网络盘和重解析目录，不打开已有文件进行写入。关闭文件句柄即删除；读取可能命中缓存。MiB/s 不等于裸盘速度或健康度。|
|电池|点「读取电池状态」，查看 Windows 电池组快照、充放电功率、剩余／满充／设计容量和满充与设计容量比。|无电池、读数缺失与故障分开显示；容量比不等于寿命，不做充放电压测。|

**导出验机汇总**：每项可写备注（如“右上角常亮白点”）。同一窗口内切页保留各项最后一次结果、时间与备注；导出的 TXT 还会加入已有的键盘统计及性能报告。不会主动导出逐键时间线或账户清单。文件只保存到手选位置；关闭程序前请先导出。人工异常、待确认、抽检一致、读取成功、取消、未测试分别记录，不用一项结果推断整机合格。

以上新增检查为项目自编代码，使用已有 .NET / Windows App SDK、Windows 电池 API 与 WinMM，不引入额外第三方测试程序、图片或音频样本。原性能测试的开源来源与许可见下文。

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

应用 EXE、托管 DLL、原生基准测试 DLL 和安装 EXE 均签名，证书中保留项目发布者信息和联系邮箱：

```text
E=UNSA-studio@outlook.com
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

1. 键盘与验机逻辑回归（含双声道样本、触点、真实文件回读和取消清理）、LZ4 往返／空结果拒绝、2D 运动边界检查。
2. 编译本地 C++、LZ4、WinUI 3 资源与原生控件代码。
3. 实际启动窗口：WARP 跑通 GPU/2D/3D 并读取最终图像、检查七个验机子页、测试图状态、备注、2 MiB 缓冲区和临时文件、切页取消与窄窗布局；另外运行 16 MiB 内存与临时文件连续检查，验证停止后不再执行下一项、鼠标短间隔提示、带中文备注的 UTF-8 汇总保存与回读；模拟键盘状态与点击记录，检查键位和说明页滚动。烟测不播放音频或切换系统全屏。
4. 检查签名与运行库／许可证齐全，生成自包含 ZIP 和安装 EXE。
5. 安装到隔离目录，核对安装文件；只保留 CI 构建产物、日志与模拟数据截图。

**自动化功能验证不等于真机性能或触屏验收。** 实体按键、Win 键接管、触屏手势、不同驱动及显示缩放仍需 Windows 真机复测。

## 主要目录

```text
App.cs / MainWindow.cs    WinUI 3 资源与 C# 原生控件布局
Benchmarks/                性能测试界面、P/Invoke、结果与报告
native/                    D3D11、上游改编与原样 LZ4 源码
Core/                      键盘状态机、验机记录、样本生成、内存与临时文件校验
Controls/                  导航、键盘图、验机工具与验机界面自检
Services/                  设备采集、电池／声道／容量接口、报告与保存对话框
LICENSES/                  上游许可原文
tests/                     C# 与 C++ 回归检查
packaging/                 自签名、安装器和完整包检查
legacy/WinForms/            历史源码，不编译
```

安装向导支持简体中文和 English；默认 Program Files / UNSA-Studio / WinTP。浏览切换父目录保留两级子目录且不重复追加。手动完整路径与 /DIR 参数原样生效；升级保留原安装位置。Windows CI 验证中文语言和中文空格安装路径。


### 安装布局与 WinARP

- 默认安装目录：`Program Files\UNSA-Studio\Windows Test Program-WinTP`（全名，不再使用 WinTP 缩写）。
- 安装程序会创建开始菜单与桌面快捷方式（WinTP 与 WinARP 各一个），并可选桌面图标任务。
- 检测到旧版安装（`UNSA-Studio\WinTP`、`UNSA-Studio\Windows Test Program-WinTP` 或注册表记录的旧位置）时，安装前会把旧目录内容迁移到新目录并清理旧目录。
- 纯托管程序集统一放入 `DLL Code files` 子目录，`WinTP.deps.json` 中的路径同步改写；原生运行库（coreclr、WinUI 等）保留在根目录。
- WinTP 默认以最大化窗口启动（普通最大化，带标题栏，不是无边框全屏）。
- `WinARP.exe`（Windows Automatic Repair Program）随安装包一并释放到应用目录，并在开始菜单/桌面建立快捷方式，安装后注册登录自启计划任务。
- 卸载时卸载程序会把 `WinARP.exe` 移动到 `C:\ProgramData\UNSA-Studio\Windows Automatic Repair Program\`，并重建指向新位置的计划任务，卸载后仍可独立使用。

WinARP 主要功能：

- 检测系统是否开启 UTF-8 全球语言支持（ACP=65001）；若开启且插入的 U 盘为 FAT32，弹窗提示兼容性问题。
- 修复选项：仅修复（convert 转 NTFS）/ 校验并修复（备份 + SHA-256 清单 + 转换 + 校验 + 损坏文件回填，全部不符则格式化后回填）/ 深度检查校验并修复（先全盘读取检查，再执行上述流程）。
- 备份位于 `C:\ProgramData\UNSA-Studio\WinARP\backup\<设备码>-<时间>\`，清单为 `manifest.sha256`。
- “记住选择”按设备码（卷 GUID + 序列号）记录，避免同名 U 盘误判。
- 其他检查：长路径支持、时间同步服务、页面文件、系统盘空间。
- 命令行：`--check` 立即检查、`--watch` 常驻监控、`--self-test` 自检。
