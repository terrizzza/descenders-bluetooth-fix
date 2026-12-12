[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX：Xbox 手柄蓝牙输入卡顿。非官方社区修复。](assets/banner.png)

# Descenders：Xbox 手柄蓝牙输入卡顿修复

非官方开源修复。在 **Descenders**（Windows，Steam）中，Xbox 手柄通过蓝牙连接时，手柄输入会卡住好几秒，本修复解决这个问题。

> **状态：修复有效，测试有限。** 在一台电脑、一个手柄上，于原本会出问题的条件下，进行了约 3 分钟的验证。欢迎提供更多反馈。已证实内容的完整表格见[英文 README](README.md#evidence-and-status)。

## 问题

游戏仍在接收手柄信号，但会有几秒钟不响应：

- 可能在按下 Start 后或骑行途中发生。
- Windows 仍然正常接收手柄信号。
- 有报告称 USB 连接的 Xbox 360 手柄没有此问题。

## 原因简述

通过蓝牙连接时，游戏会把一个实体手柄注册为**两个设备**：

| 设备 | 游戏能识别吗？ |
|---|---|
| `XInput Controller` | 能 |
| `Unknown Device`（无配置文件的 Unity 摇杆） | 没有可用的 A、B、Start 或摇杆输入 |

游戏只监听最近一次有输入的设备。当未知设备抢到控制权时，你的操作就传不到游戏里，直到它放手为止。完整细节见[技术分析](docs/TECHNICAL_ANALYSIS.md)（英文）。

## 修复方法

只改了一处：把没有配置文件的摇杆标记为 `Passive`，这是 InControl 库中已有的选项。被动设备无法成为当前活动设备。整个补丁程序就是一个简短易读的文件：[FixPassive.cs](FixPassive.cs)。

## 安装

1. 关闭 Descenders。
2. 双击 `Install.bat`。

安装程序会使用 Windows 自带的 C# 编译器和游戏自带的 `Mono.Cecil.dll`，从源代码编译补丁程序，并把原始 DLL 备份到 `文档\Descenders_backup`。每次游戏更新后请重新运行，因为 Steam 可能会覆盖补丁。

**卸载：**双击 `Uninstall.bat`，或在 Steam 中使用*验证游戏文件的完整性*。

**先试试这个，无需补丁：**先启动游戏，再打开手柄。在唯一一次这样测试的会话中，未知设备没有被创建，也没有出现卡顿。那次会话装的是修改过的 DLL，但补丁代码并未运行。尚未在原版游戏上测试。

## 风险

- 会修改游戏的主要代码文件 `Assembly-CSharp.dll`。
- 游戏会进入在线房间，并包含 ACTk 反作弊工具。它是否会对修改过的 DLL 作出反应**尚未确认**。使用风险自负。
- 真正不是 XInput 的未知手柄将无法成为活动设备。此情况未测试。
- 仅在 Steam 版本 `24473652` 上测试过。
- 曾有一次在关卡加载时按 Alt+F4 退出导致崩溃。尚未在原版游戏上测试是否也会发生。

## 平台

此问题需要 XInput 和 Unity 摇杆同时运行，在这份代码中只有 Windows 会这样。

| 平台 | 状态 |
|---|---|
| Windows，Steam | 目标平台。已在 Windows 11 上测试 |
| macOS 和原生 Linux | 不应受影响：InControl 的 XInput 管理器只在 Windows 上启用。由 Windows 版代码推断，未检查或测试，本补丁不适用于它们 |
| Linux + Proton | 运行的是 Windows 版，可能受影响。未测试 |
| Xbox、PlayStation、Switch | 不适用 |
| Microsoft Store 或 Game Pass | 未测试。安装程序只在 Steam 库中查找 |

## 有帮助吗？

本修复免费，并将一直免费。我是独立开发者，如果它拯救了你的骑行，最好的感谢方式就是试试我的手机游戏 **Pocket Dunk**，一款适用于 iOS 和 Android 的免费街机篮球游戏。

[![Pocket Dunk，无限篮球。在 App Store 和 Google Play 下载。](assets/pocket-dunk.png)](https://pocketdunk.terrizzza.com)

## 声明

- 与 RageSquid、No More Robots 及 InControl 作者无关，也未获其认可。
- 本仓库**不包含任何游戏代码或数据**。补丁在本地应用于你自己的游戏副本。
- 横幅使用 Descenders 标志仅为标识游戏，标志和名称归其所有者所有。手柄图片来自 DeviantArt 用户 beanzbob01 的 PNG，Xbox 名称和标志归 Microsoft 所有。横幅和 Pocket Dunk 图片均不在 MIT 许可范围内。
- 调查和代码由 Anthropic 的 AI 助手 Claude 完成，并有一位玩家复现了问题并完成了所有游戏内测试。

你可以按照[复现指南](docs/REPRODUCE_WITH_AI.md)自行验证一切，用不用 AI 都可以。[MIT](LICENSE) 许可，仅适用于本仓库中的代码和文档。
