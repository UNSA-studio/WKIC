# Windows Test Program-WinTP · 开源代码与再分发说明

以下代码编入 WinTP.Bench.dll。各自的许可只适用于对应部分；项目名称、签名和发布者信息不意味着上游厂商为本程序背书。完整许可见下文及随包 `LICENSES/`。重新分发源代码或二进制时请保留本文件、对应许可证和源码内的声明。

|测试|上游及许可证|实际采用与修改|
|---|---|---|
|CPU|Yann Collet / LZ4 v1.10.0，BSD-2-Clause|原样编译 `lib/lz4.c`、`lib/lz4.h`，位于 `native/third_party/lz4`。计时、数据生成和校验由 WinTP 实现；不包含 GPL 的命令行工具与 `programs/bench.c`。|
|2D|Ramon Santamaria / raylib 5.5 Bunnymark，Zlib|Copyright (c) 2014-2024 Ramon Santamaria (@raysan5)。取自 `textures_bunnymark.c` 的运动与反弹循环，修改处见 `native/Bunny.h`。改为固定数量、固定种子、D3D11 实例化和程序生成的图元。未引入原兔子贴图、其他美术资源或整个 raylib。|
|3D|Microsoft DirectX SDK Samples / Tutorial05，MIT|提取 `Tutorial05.cpp` 的彩色立方体顶点与索引，基于 `Tutorial05.fx` 增加实例坐标；移除示例窗口与资源加载。见 `native/Samples.h`。|
|GPU 计算|Microsoft DirectX SDK Samples / BasicCompute11，MIT|`BasicCompute11.hlsl` 的结构化缓冲区分支，改为每组 256 线程。WinTP 自行创建 D3D11 设备、计时、读取并逐项核对输出。见 `native/Samples.h`。|

## 固定源码版本及原文件 SHA-256

### [lz4/lz4 / `ebb370ca83af193212df4dcbadcc5d87bc0de2f0`](https://github.com/lz4/lz4/tree/ebb370ca83af193212df4dcbadcc5d87bc0de2f0)

- [lib/LICENSE](https://github.com/lz4/lz4/blob/ebb370ca83af193212df4dcbadcc5d87bc0de2f0/lib/LICENSE) · `8b58c446121a109ccf32edc094bba3010a3d85e4ee3702950db55e4d3e87736c`
- [lib/lz4.c](https://github.com/lz4/lz4/blob/ebb370ca83af193212df4dcbadcc5d87bc0de2f0/lib/lz4.c) · `9396f7de527bc8435de9c7569fb7998e56545a84b4f3c2d808c0235c01774539`
- [lib/lz4.h](https://github.com/lz4/lz4/blob/ebb370ca83af193212df4dcbadcc5d87bc0de2f0/lib/lz4.h) · `26b82efc53d1570f3b54eef02e9c4764c1ad374ff03cac04e2ced5ea4d4c552f`

### [raysan5/raylib / `c1ab645ca298a2801097931d1079b10ff7eb9df8`](https://github.com/raysan5/raylib/tree/c1ab645ca298a2801097931d1079b10ff7eb9df8)

- [LICENSE](https://github.com/raysan5/raylib/blob/c1ab645ca298a2801097931d1079b10ff7eb9df8/LICENSE) · `355bdd50936805f62f091da289f7ba467ea0711586a464ad755dcc73dcfb52a8`
- [examples/textures/textures_bunnymark.c](https://github.com/raysan5/raylib/blob/c1ab645ca298a2801097931d1079b10ff7eb9df8/examples/textures/textures_bunnymark.c) · `57d5bc43b3e6e2ce9340463139dcc23f0b7b79f8a2db79abff05a4abe152b948`

### [microsoft/DirectX-SDK-Samples / `07e3eaa10e7dd026ec9d95fe326db2d5c4227e1b`](https://github.com/microsoft/DirectX-SDK-Samples/tree/07e3eaa10e7dd026ec9d95fe326db2d5c4227e1b)

- [C++/Direct3D11/BasicCompute11/BasicCompute11.hlsl](https://github.com/microsoft/DirectX-SDK-Samples/blob/07e3eaa10e7dd026ec9d95fe326db2d5c4227e1b/C++/Direct3D11/BasicCompute11/BasicCompute11.hlsl) · `00e8ccfbbd027eb2a83abb2963105b27f4682a018e70eef7a247b78026db0461`
- [C++/Direct3D11/Tutorials/Tutorial05/Tutorial05.cpp](https://github.com/microsoft/DirectX-SDK-Samples/blob/07e3eaa10e7dd026ec9d95fe326db2d5c4227e1b/C++/Direct3D11/Tutorials/Tutorial05/Tutorial05.cpp) · `627f70b569e285c341810caabc23cf3c6de0c7365e9c9dbfecddd1b5531d7487`
- [C++/Direct3D11/Tutorials/Tutorial05/Tutorial05.fx](https://github.com/microsoft/DirectX-SDK-Samples/blob/07e3eaa10e7dd026ec9d95fe326db2d5c4227e1b/C++/Direct3D11/Tutorials/Tutorial05/Tutorial05.fx) · `c0cd9f6ffd9fc33be687f008eebeb0c68676149ba88704f20c972883fcbe8271`
- [LICENSE](https://github.com/microsoft/DirectX-SDK-Samples/blob/07e3eaa10e7dd026ec9d95fe326db2d5c4227e1b/LICENSE) · `c2cfccb812fe482101a8f04597dfc5a9991a6b2748266c47ac91b6a5aae15383`

## 运行与构建组件

界面使用 Microsoft Windows App SDK / WinUI 3 和 System.Management，随包包括 .NET 8 自包含运行时及 Windows App SDK 可再发行文件。它们未作为上表基准测试源码改编，各自适用其原始许可；保留运行时附带的声明。NuGet 包和版本见 `WinTP.csproj`，另见 [.NET 许可与声明](https://github.com/dotnet/runtime/tree/release/8.0)、[Windows App SDK](https://github.com/microsoft/WindowsAppSDK)、[System.Management](https://www.nuget.org/packages/System.Management/8.0.0)。Windows 系统提供 Direct3D 11、DXGI 和编译器；Windows SDK、MSVC、Inno Setup 为构建工具，不作为测试源代码合入。

## DirectX-SDK-Samples

```text
    MIT License

    Copyright (c) Microsoft Corporation.

    Permission is hereby granted, free of charge, to any person obtaining a copy
    of this software and associated documentation files (the "Software"), to deal
    in the Software without restriction, including without limitation the rights
    to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
    copies of the Software, and to permit persons to whom the Software is
    furnished to do so, subject to the following conditions:

    The above copyright notice and this permission notice shall be included in all
    copies or substantial portions of the Software.

    THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
    IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
    FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
    AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
    LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
    OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
    SOFTWARE
```

## LZ4

```text
LZ4 Library
Copyright (c) 2011-2020, Yann Collet
All rights reserved.

Redistribution and use in source and binary forms, with or without modification,
are permitted provided that the following conditions are met:

* Redistributions of source code must retain the above copyright notice, this
  list of conditions and the following disclaimer.

* Redistributions in binary form must reproduce the above copyright notice, this
  list of conditions and the following disclaimer in the documentation and/or
  other materials provided with the distribution.

THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS" AND
ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT HOLDER OR CONTRIBUTORS BE LIABLE FOR
ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
(INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON
ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```

## raylib

```text
Copyright (c) 2013-2024 Ramon Santamaria (@raysan5)

This software is provided "as-is", without any express or implied warranty. In no event 
will the authors be held liable for any damages arising from the use of this software.

Permission is granted to anyone to use this software for any purpose, including commercial 
applications, and to alter it and redistribute it freely, subject to the following restrictions:

  1. The origin of this software must not be misrepresented; you must not claim that you 
  wrote the original software. If you use this software in a product, an acknowledgment 
  in the product documentation would be appreciated but is not required.

  2. Altered source versions must be plainly marked as such, and must not be misrepresented
  as being the original software.

  3. This notice may not be removed or altered from any source distribution.
```

