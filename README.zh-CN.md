<p align="center">
  <img src="design/icons/icon-4-final.png" width="96" alt="Edge PDF Hotkeys 图标">
</p>

<h1 align="center">Edge PDF Hotkeys</h1>

<p align="center">
  <a href="README.md">English</a> · <a href="README.ko.md">한국어</a> · <a href="README.ja.md">日本語</a> · <b>简体中文</b> · <a href="README.es.md">Español</a>
</p>

<p align="center">
  在 Microsoft Edge 里看 PDF？不用再伸手去拿鼠标，按<b>一个数字键</b>就能切换工具。
</p>

<p align="center">
  <a href="https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe"><b>⬇ 下载（安装程序）</b></a> ·
  <a href="#使用方法">使用方法</a> ·
  <a href="#疑难解答">疑难解答</a>
</p>

---

| 按键 | 工具 | 再按一次同一个键 |
| :-: | ---- | ---------------- |
| `1` | 荧光笔 | 打开颜色菜单 → 再按一次关闭 |
| `2` | 笔 | 打开颜色和粗细菜单 → 再按一次关闭 |
| `3` | 橡皮擦 | — |

菜单打开时按下其他工具的键，菜单会关闭并切换到那个工具。

- **可以安装，也可以直接运行** — 用安装程序安装，或者只下载一个 EXE 直接运行。无论哪种方式，它都常驻在系统托盘里。
- **只在 Edge 的 PDF 查看器中生效** — 在其他程序里完全不碰按键。在 Edge 的普通网页上，你按下的数字会原样传过去。
- **不影响文本输入框** — 光标在地址栏、搜索框或其他任何文本输入框里时，数字照常输入。
- **不记录按键** — 只有当 Edge 窗口位于最前面时，才向 Windows 注册你设定的快捷键。其他按键一概看不到。
- **不靠坐标点击** — 通过 Windows UI Automation 按 ID 查找工具按钮，所以窗口大小和显示缩放都没有影响。
- **不需要管理员权限** — 只为当前用户安装和运行。
- **不向外发送数据** — PDF 内容、设置和使用记录不会发送到任何地方。只有在 GitHub 上检查并下载新版本时才会联网（可以关闭）。

> 应用界面支持英语、韩语、日语、简体中文和西班牙语。默认跟随 Windows 的显示语言，也可以在设置窗口中更改。

## 系统要求

- Windows 10 / 11 (x64)
- Microsoft Edge（内置 PDF 查看器）

## 安装

点击下面的链接会直接下载最新版本。拿不准的话，就选**安装程序**。

| 下载 | 大小 | 说明 |
| ---- | ---- | ---- |
| **[⬇ 安装程序](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe)** | 约 65 MB | **适合大多数人。** 安装应用，添加到“开始”菜单，并设置为随 Windows 启动。 |
| [⬇ 直接运行的 EXE](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys.exe) | 约 70 MB | 不用安装，也不用解压。双击下载的文件就能运行。设置保存在 `%APPDATA%\EdgePdfHotkeys`。 |
| [⬇ 便携版](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-portable.zip) | 约 65 MB | 不安装就能用。设置保存在解压出来的文件夹里。 |

如果你已经装有 [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)，想用约 1 MB 的轻量便携版（`…-portable-lite.zip`），或者需要旧版本，请到 [Releases](https://github.com/sedatepace/edge-pdf-hotkeys/releases) 下载。其他文件之所以超过 65 MB，是因为内含 .NET 运行时，不需要再另外安装任何东西。

第一次用？下载并运行**安装程序** → 关闭安装完成后弹出的设置窗口 → 在 Edge 中打开一个 PDF，按键盘上方数字行的 `1` `2` `3`。

这是一个没有代码签名证书的个人项目，所以下载时浏览器可能会发出警告，第一次运行时 Windows 也可能会发出警告。请参阅[如果出现警告](#如果出现警告)。

### 安装程序

1. 运行下载的 `EdgePdfHotkeys-setup.exe`。它不会要求管理员权限。
2. **随 Windows 启动自动运行**默认是勾选的。不需要的话取消勾选，然后点击安装。
3. 安装完成后应用会自动启动。首次安装时，设置窗口会打开一次。

应用安装在 `%LOCALAPPDATA%\Programs\EdgePdfHotkeys`。设置保存在 `%APPDATA%\EdgePdfHotkeys`。

### 直接运行的 EXE

双击下载的 `EdgePdfHotkeys.exe`。首次运行时，设置窗口会打开一次。

如果打算长期使用，请先把文件移到一个不会被清理的文件夹（例如 `文档`）再运行。如果开启了**随 Windows 启动**，之后又把**下载**文件夹里的这个文件删掉，它就不会再自动启动了。

### 便携版

1. 解压到任意文件夹（例如 `文档\EdgePdfHotkeys`，或者 U 盘）。
2. 运行 `EdgePdfHotkeys.exe`。首次运行时，设置窗口会打开一次。

同一文件夹里的 `portable.txt` 文件是便携版的标记。只要这个文件在，设置（`settings.json`）就保存在 EXE 旁边，会随文件夹一起移动。

无论用哪一种，任务栏右下角的托盘里都会出现一个图标（三条黄色和灰色的竖条）。如果没看到，点击时钟左边的 `^` 显示隐藏的图标。

### 如果出现警告

因为没有代码签名证书，你可能会看到两次警告。只有当文件是从本仓库的链接下载的，才继续操作。如果是从别处得到的，请不要运行。

- **下载时** — 如果浏览器以“通常不会下载”为由拦截了文件，请打开下载列表，点击该文件的 `…`，然后选择**保留**。具体措辞因浏览器及其版本而异。
- **首次运行时** — 如果出现蓝色的“Windows 已保护你的电脑”窗口，请点击**更多信息 → 仍要运行**。

要确认你的文件与发布的文件一致，请运行下面的命令，并把结果与 [SHA256SUMS.txt](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/SHA256SUMS.txt) 中同名文件那一行进行比较（大小写不影响）。

```powershell
Get-FileHash .\EdgePdfHotkeys-setup.exe -Algorithm SHA256
```

发布文件是由 [GitHub Actions](https://github.com/sedatepace/edge-pdf-hotkeys/actions) 用本仓库的代码构建的，而不是在个人电脑上构建的。

## 使用方法

<p align="center">
  <img src="design/promo/toolbar-guide.png" width="640" alt="Edge PDF 工具栏，标出了每个数字键对应按下的按钮">
</p>

1. 在 Edge 中打开一个 PDF 文件。
2. 在绘图工具栏可见的状态下，按 `1` `2` `3`。

**右键单击**托盘图标可以打开下面的菜单。

| 菜单 | 作用 |
| ---------------- | ---- |
| 已启用 | 取消勾选可暂时关闭快捷键 |
| 设置… | 打开设置窗口。双击托盘图标也可以 |
| 打开设置文件 | 用记事本打开设置文件（按钮 ID 等高级项目） |
| 重新加载设置 | 应用你手动对设置文件所做的修改 |
| 随 Windows 启动 | 勾选后，登录时应用会自动启动 |
| 检查更新 | 立即检查是否有新版本 |
| 关于 | 显示版本、当前的快捷键、许可证，以及源代码和发行说明的链接 |
| 重新启动 / 退出 | 重新启动或关闭应用 |

### 设置窗口

- **快捷键** — 点击一个输入框，然后按下你想用的键。**恢复默认值** 会恢复为 `1` `2` `3`。
- **随 Windows 启动**、**新版本提醒** — 可以打开和关闭的开关。
- **语言** — 选择应用界面的语言。默认跟随 Windows。更改并保存后，应用会重新启动。
- **保存** 会立即应用更改。**保存并重新启动** 会先保存，再重新启动应用。

如果把 EXE 移到了别的文件夹，下次运行时，开机启动项会更新为新的位置。

### 手动编辑设置文件

通常用设置窗口就够了。安装版和直接运行的 EXE 的设置文件是 `%APPDATA%\EdgePdfHotkeys\settings.json`，便携版则是 EXE 旁边的 `settings.json`。

```json
{
  "CheckForUpdates": true,
  "Language": "auto",
  "Hotkeys": [
    { "Name": "Highlighter", "Keys": "1", "AutomationId": "highlight", "MenuAutomationId": "highlight-button-split" },
    { "Name": "Pen",         "Keys": "2", "AutomationId": "ink",       "MenuAutomationId": "ink-button-split" },
    { "Name": "Eraser",      "Keys": "3", "AutomationId": "erase",     "MenuAutomationId": null }
  ]
}
```

- `Name` — 你给快捷键起的名称。保持默认名称时，应用会按界面语言显示对应的名称。
- `Keys` — 写法如 `1`、`F2`、`Alt+1`、`Ctrl+Shift+H`。`1` 指键盘上方数字行的键。右侧的数字小键盘要写成 `NumPad1`。
- `AutomationId` — 要按下的 Edge 工具按钮的 ID。一般不需要改。
- `MenuAutomationId` — 再按一次同一个键时要打开的菜单按钮的 ID。`null` 表示什么也不做。
- `CheckForUpdates` — 设为 `false` 可停止检查新版本。
- `Language` — 界面语言：`auto`（跟随 Windows）、`en`、`ko`、`ja`、`zh-CN` 或 `es`。

编辑完成后，在托盘菜单中选择**重新加载设置**。如果删除了这个文件，下次应用启动时会用默认值重新创建。

## 更新

有新版本时，会弹出一个窗口询问是否安装。安装版、直接运行的 EXE 和便携版都是一样的。

1. 点击**确定**。如果点了**取消**，之后可以通过托盘菜单中的**安装新版本 vX.Y.Z** 来安装。
2. 应用会下载新版本并对照 `SHA256SUMS.txt` 进行校验，然后替换可执行文件并重新启动。你的设置会保留。
3. 如果哈希值不一致或中途出了问题，就不会安装任何东西，原来的文件保持原样。

如果 EXE 放在你没有写入权限的文件夹里，比如 `Program Files`，则不会自动安装，而是打开下载页面。
这种情况下，请下载新文件，在托盘菜单中选择**退出**，然后覆盖 `EdgePdfHotkeys.exe`。
安装版也可以下载新的 `EdgePdfHotkeys-setup.exe` 重新安装。你的设置会保留。

检查新版本只不过是向 GitHub 请求最新版本信息而已。请求中只包含应用的名称和版本。PDF 内容和设置都不会发送。
要关闭它，请在设置窗口中关掉**新版本提醒**，或者在设置文件中把 `CheckForUpdates` 设为 `false`。更新内容记录在 [CHANGELOG](CHANGELOG.md)（韩语）中。

## 疑难解答

**按了键但工具没有切换**
- 确认 Edge 窗口位于最前面、已打开 PDF 标签页，并且绘图工具栏可见。
- 确认托盘菜单中的**已启用** 处于勾选状态。
- 确认你按的是键盘上方数字行的键。默认设置下，右侧的数字小键盘不起作用。
- 如果还是不行，可能是 Edge 更新后工具栏发生了变化。请使用托盘菜单中的**检查更新**，如果没有新版本，请[提交 issue](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose) 并附上你的 Edge 版本（在地址栏输入 `edge://version`）。

**数字输入不了**
- 如果在本该能输入数字的地方输入不了，请[提交 issue](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose)。想暂时停用快捷键，可以在托盘菜单中取消勾选**已启用**。

**出现“快捷键正被其他程序使用”的通知**
- 有其他程序先注册了同一个键。请在设置窗口中换一个键。

## 卸载

**安装版** — 在 Windows 设置 → 应用 → 安装的应用中，删除 **Edge PDF Hotkeys**。开机启动项会一并删除，并且会询问你是否删除设置文件。

**便携版 · 直接运行的 EXE**

1. 在托盘菜单中取消勾选**随 Windows 启动**。
2. 选择**退出**，然后删除解压出来的文件夹（直接运行的 EXE 则删除那一个文件）。
3. 如果用的是直接运行的 EXE，还要删除设置文件夹 `%APPDATA%\EdgePdfHotkeys`。

写入注册表的只有开机启动项（`HKCU\Software\Microsoft\Windows\CurrentVersion\Run\EdgePdfHotkeys`）。如果更新中途失败，可能会留下一个临时文件夹 `%TEMP%\EdgePdfHotkeys-update`。可以放心删除。

## 自行构建

需要 [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)。

```powershell
dotnet publish src/EdgePdfHotkeys -c Release -o dist
```

要构建与发布版相同的文件（安装程序、直接运行的 EXE、便携版 zip、`SHA256SUMS.txt`），请安装 [Inno Setup](https://jrsoftware.org/isdl.php) 并运行以下命令。输出在 `out/release`。

```powershell
powershell -ExecutionPolicy Bypass -File tools\package.ps1 -Version 0.1.0
```

| 文件夹 | 内容 |
| ------ | ---- |
| `src/EdgePdfHotkeys/` | 应用代码 (C# / WinForms / [FlaUI](https://github.com/FlaUI/FlaUI)) |
| `tools/` | 列出 Edge 工具栏按钮 ID 的诊断脚本 `dump-edge-uia.ps1`，以及构建发布文件的 `package.ps1` |
| `packaging/` | 安装程序脚本 (Inno Setup) 和便携版标记文件 |
| `design/icons/` | 图标源文件及其生成脚本 |
| `design/promo/` | 用于 README 和介绍应用的图片 |
| `docs/planning/` | 最初规划时的文档（韩语） |
| `docs/RELEASING.md` | 如何发布新版本（韩语） |

## 许可证

[MIT](LICENSE) © 2026 sedatepace

随应用一同分发的开源软件（FlaUI 等）的许可证见 [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md)。

这是一个与 Microsoft 无关的非官方个人项目。Microsoft、Windows 和 Microsoft Edge 是 Microsoft Corporation 的商标。
