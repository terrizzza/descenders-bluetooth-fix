[Read in English](README.md) · [Leer en español](README.es.md) · [Ler em português](README.pt-BR.md) · [Lire en français](README.fr.md) · [Auf Deutsch lesen](README.de.md) · [Leggi in italiano](README.it.md) · [Читать на русском](README.ru.md) · [阅读简体中文版](README.zh-CN.md)

![Descenders FIX：Xbox 手柄蓝牙卡顿](assets/banner.png)

# Descenders：修复手柄蓝牙卡顿

在 PC 上用蓝牙 Xbox 手柄玩 Descenders，手柄突然几秒钟没反应？不只你一个人遇到：这个 bug 已经存在好几年了。我在 AI（Claude）的帮助下研究了一下，我们找到了原因和修复方法。

## 发生了什么

通过蓝牙连接时，游戏会把你的手柄看成**两个**：一个是真正的手柄，另一个是它读不懂的“未知设备”。游戏只听最后动过的那个，有时轮到未知设备。它掌控期间，你的按键就传不过去。

## 这些文件如何修复

补丁让游戏忽略那个未知设备，这样你真正的手柄就永远不会失去控制。只改了一行。

1. 关闭 Descenders。
2. 双击 `Install.bat`。

完成。要撤销：运行 `Uninstall.bat`，或在 Steam 中*验证游戏文件的完整性*。每次游戏更新后请重新运行 `Install.bat`。

## 不信任我的文件？

很正常。你什么都不用下载：把这个仓库的链接交给你的 AI（Claude、ChatGPT，或你电脑上用的任何一个），然后这样问：

```text
阅读 https://github.com/terrizzza/descenders-bluetooth-fix，告诉我它做了什么，然后不使用它的文件，自己把同样的修复应用到我的 Descenders 上。
```

所有技术说明都在 [docs](docs) 中，方便 AI（或你自己）核对。

## 注意事项

- 会修改一个游戏文件，原文件会备份。
- 游戏有反作弊，我们不确定它是否会在意。风险自负。
- 只在一台电脑和一个手柄上测试过。如果你试了，告诉我们效果如何！

## 有帮助吗？

如果你想支持我，请下载我的手机游戏 **Pocket Dunk**（免费）并给它打个分。这对我帮助很大 🙏

如果你有 3D 打印机或小米/九号滑板车，也可以看看 **Printer Tools** 和 **Scooter Tools**。它们不是我开发的，但我很推荐。

<p>
<a href="https://pocketdunk.terrizzza.com"><img src="assets/pocket-dunk.png" alt="Pocket Dunk，App Store 和 Google Play 下载" width="100%"></a>
<a href="https://printertools.app"><img src="assets/printer-tools.png" alt="Printer Tools" width="49.5%"></a> <a href="https://scootertools.app"><img src="assets/scooter-tools.png" alt="Scooter Tools" width="49.5%"></a>
</p>

---

<sub>非官方修复，与 RageSquid 和 No More Robots 无关。本仓库不包含任何游戏内容。代码采用 [MIT](LICENSE) 许可；标志和图片归其所有者所有。完整细节见 [docs/DETAILS.md](docs/DETAILS.md)（英文）。</sub>
