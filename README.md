<p align="center">
  <img src="design/icons/icon-4-final.png" width="96" alt="Edge PDF Hotkeys icon">
</p>

<h1 align="center">Edge PDF Hotkeys</h1>

<p align="center">
  <b>English</b> · <a href="README.ko.md">한국어</a> · <a href="README.ja.md">日本語</a> · <a href="README.zh-CN.md">简体中文</a> · <a href="README.es.md">Español</a>
</p>

<p align="center">
  Reading a PDF in Microsoft Edge? Switch tools with <b>a single number key</b> instead of reaching for the mouse.
</p>

<p align="center">
  <a href="https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe"><b>⬇ Download (installer)</b></a> ·
  <a href="#usage">Usage</a> ·
  <a href="#troubleshooting">Troubleshooting</a>
</p>

---

| Key | Tool | Press the same key again |
| :-: | ---- | ------------------------ |
| `1` | Highlighter | Opens the color menu → press once more to close it |
| `2` | Pen | Opens the color and thickness menu → press once more to close it |
| `3` | Eraser | — |

While a menu is open, pressing another tool's key closes the menu and switches to that tool.

- **Install it or just run it** — Use the installer, or download a single EXE and run it. Either way it lives in the system tray.
- **Works only in the Edge PDF viewer** — Keys are left alone in every other program. On ordinary web pages in Edge, the number you pressed is passed straight through.
- **Text fields are left alone** — When the cursor is in the address bar, a search box, or any other text field, the number is typed as usual.
- **No keystroke logging** — The hotkeys you chose are registered with Windows only while an Edge window is in front. No other key is ever seen.
- **No coordinate clicking** — Tool buttons are found by ID through Windows UI Automation, so window size and display scaling do not matter.
- **No administrator rights** — It installs and runs for the current user only.
- **Nothing leaves your PC** — PDF content, settings, and usage history are never sent anywhere. The internet is used only to check GitHub for a new version and download it (you can turn this off).

> The app's interface comes in English, Korean, Japanese, Simplified Chinese, and Spanish. It follows your Windows display language, and you can change it in the settings window.

## Requirements

- Windows 10 / 11 (x64)
- Microsoft Edge (built-in PDF viewer)

## Install

The links below download the latest version directly. If you are not sure, take the **installer**.

| Download | Size | Description |
| -------- | ---- | ----------- |
| **[⬇ Installer](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-setup.exe)** | about 65 MB | **For most people.** Installs the app, adds it to the Start menu, and sets it to run when Windows starts. |
| [⬇ Run-it-now EXE](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys.exe) | about 70 MB | No install, nothing to unzip. Double-click the downloaded file and it runs. Settings go in `%APPDATA%\EdgePdfHotkeys`. |
| [⬇ Portable](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/EdgePdfHotkeys-portable.zip) | about 65 MB | Use it without installing. Settings stay in the folder you unzipped. |

If you already have the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) and want the roughly 1 MB lite portable (`…-portable-lite.zip`), or need an older version, get it from [Releases](https://github.com/sedatepace/edge-pdf-hotkeys/releases). The other files are over 65 MB because they include the .NET runtime, so there is nothing else to install.

First time? Download and run the **installer** → close the settings window that opens when it finishes → open a PDF in Edge and press `1` `2` `3` on the number row at the top of the keyboard.

This is a personal project without a code-signing certificate, so your browser may warn you when you download it and Windows may warn you the first time you run it. See [If you see a warning](#if-you-see-a-warning).

### Installer

1. Run the downloaded `EdgePdfHotkeys-setup.exe`. It does not ask for administrator rights.
2. **Run automatically when Windows starts** is checked by default. Uncheck it if you do not want that, then click install.
3. The app starts when the install finishes. On a first install, the settings window opens once.

The app is installed to `%LOCALAPPDATA%\Programs\EdgePdfHotkeys`. Settings are in `%APPDATA%\EdgePdfHotkeys`.

### Run-it-now EXE

Double-click the downloaded `EdgePdfHotkeys.exe`. The settings window opens once on the first run.

If you plan to keep using it, move the file to a folder you will not clean out (for example `Documents`) before running it. If **Run when Windows starts** is on and you delete the file from your **Downloads** folder, it will stop starting automatically.

### Portable

1. Unzip it to any folder (for example `Documents\EdgePdfHotkeys`, or a USB drive).
2. Run `EdgePdfHotkeys.exe`. The settings window opens once on the first run.

The `portable.txt` file in the same folder marks it as portable. While that file is there, settings (`settings.json`) are saved next to the EXE, so they move with the folder.

Whichever one you use, an icon (three yellow and gray bars) appears in the tray at the bottom right of the taskbar. If you do not see it, click the `^` to the left of the clock to show hidden icons.

### If you see a warning

Because there is no code-signing certificate, you may see two warnings. Continue only if the file came from a link in this repository. If you got it anywhere else, do not run it.

- **When downloading** — If the browser blocks the file as "not commonly downloaded", open the downloads list, click `…` on that file, and choose **Keep**. The exact wording depends on your browser and its version.
- **On first run** — If a blue "Windows protected your PC" window appears, click **More info → Run anyway**.

To check that your file matches the one in the release, run the command below and compare the result with the line for the same file name in [SHA256SUMS.txt](https://github.com/sedatepace/edge-pdf-hotkeys/releases/latest/download/SHA256SUMS.txt) (upper or lower case does not matter).

```powershell
Get-FileHash .\EdgePdfHotkeys-setup.exe -Algorithm SHA256
```

Release files are built from this repository's code by [GitHub Actions](https://github.com/sedatepace/edge-pdf-hotkeys/actions), not on a personal PC.

## Usage

<p align="center">
  <img src="design/promo/toolbar-guide.png" width="640" alt="The Edge PDF toolbar, showing which button each number key presses">
</p>

1. Open a PDF file in Edge.
2. With the drawing toolbar visible, press `1` `2` `3`.

**Right-click** the tray icon for this menu.

| Menu | What it does |
| ------------------- | ------------ |
| Enabled | Uncheck to turn the hotkeys off for a while |
| Settings… | Opens the settings window. Double-clicking the tray icon does the same |
| Open settings file | Opens the settings file in Notepad (advanced items such as button IDs) |
| Reload settings | Applies changes you made to the settings file by hand |
| Run when Windows starts | When checked, the app starts when you sign in |
| Check for updates | Checks for a new version right away |
| About | Shows the version, your current hotkeys, the license, and links to the source code and release notes |
| Restart / Exit | Restarts or closes the app |

### Settings window

- **Hotkeys** — Click a box, then press the key you want. **Reset to defaults** goes back to `1` `2` `3`.
- **Run when Windows starts**, **New version alerts** — Switches you turn on and off.
- **Language** — Pick the language of the app. The default follows Windows. The app restarts when you save a change.
- **Save** applies the changes right away. **Save and restart** saves, then restarts the app.

If you move the EXE to another folder, the run-at-startup entry is updated to the new location the next time you run it.

### Editing the settings file by hand

The settings window is usually enough. The settings file is `%APPDATA%\EdgePdfHotkeys\settings.json` for the installer and the run-it-now EXE, and `settings.json` next to the EXE for the portable version.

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

- `Name` — A label of your own for the hotkey. While it is one of the default names, the app shows the name in its own language.
- `Keys` — Written like `1`, `F2`, `Alt+1`, `Ctrl+Shift+H`. `1` is the key on the number row at the top of the keyboard. For the numeric keypad on the right, write `NumPad1`.
- `AutomationId` — The ID of the Edge tool button to press. You normally do not need to change it.
- `MenuAutomationId` — The ID of the menu button to open when you press the same key again. `null` means do nothing.
- `CheckForUpdates` — Set to `false` to stop checking for new versions.
- `Language` — The language of the app: `auto` (follow Windows), `en`, `ko`, `ja`, `zh-CN`, or `es`.

After editing, choose **Reload settings** in the tray menu. If you delete the file, it is recreated with the defaults the next time the app starts.

## Updates

When a new version is out, a window asks whether to install it. This works the same for the installer, the run-it-now EXE, and the portable version.

1. Click **OK**. If you clicked **Cancel**, you can install later from **Install new version vX.Y.Z** in the tray menu.
2. The new version is downloaded and checked against `SHA256SUMS.txt`, then the executable is replaced and the app restarts. Your settings are kept.
3. If the hash does not match or something fails along the way, nothing is installed and the original file is left as it was.

If the EXE is in a folder you cannot write to, such as `Program Files`, the download page opens instead of installing automatically.
In that case download the new file, choose **Exit** in the tray menu, and overwrite `EdgePdfHotkeys.exe`.
With the installer version you can also download the new `EdgePdfHotkeys-setup.exe` and install again. Your settings are kept.

Checking for a new version is nothing more than asking GitHub for the latest version information. The request carries only the app's name and version. PDF content and settings are not sent.
To turn it off, switch off **New version alerts** in the settings window or set `CheckForUpdates` to `false` in the settings file. Changes are listed in the [CHANGELOG](CHANGELOG.md) (Korean).

## Troubleshooting

**Pressing a key does not change the tool**
- Check that the Edge window is in front, a PDF tab is open, and the drawing toolbar is visible.
- Check that **Enabled** is checked in the tray menu.
- Check that you pressed a key on the number row at the top of the keyboard. With the default settings, the numeric keypad on the right does not work.
- If it still does not work, an Edge update may have changed the toolbar. Use **Check for updates** in the tray menu, and if there is no new version, [open an issue](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose) with your Edge version (type `edge://version` in the address bar).

**Numbers are not typed**
- If a number is not typed somewhere it should be, please [open an issue](https://github.com/sedatepace/edge-pdf-hotkeys/issues/new/choose). To stop the hotkeys for a while, uncheck **Enabled** in the tray menu.

**A "hotkey is in use by another program" notification appears**
- Another program registered the same key first. Pick a different key in the settings window.

## Uninstall

**Installer version** — In Windows Settings → Apps → Installed apps, remove **Edge PDF Hotkeys**. The run-at-startup entry is removed with it, and you are asked whether to delete the settings file.

**Portable · Run-it-now EXE**

1. Uncheck **Run when Windows starts** in the tray menu.
2. Choose **Exit**, then delete the unzipped folder (for the run-it-now EXE, that one file).
3. If you used the run-it-now EXE, also delete the settings folder `%APPDATA%\EdgePdfHotkeys`.

The only thing written to the registry is the run-at-startup entry (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run\EdgePdfHotkeys`). If an update failed partway, a temporary folder `%TEMP%\EdgePdfHotkeys-update` may be left behind. It is safe to delete.

## Build it yourself

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```powershell
dotnet publish src/EdgePdfHotkeys -c Release -o dist
```

To build the same files as a release (installer, run-it-now EXE, portable zips, `SHA256SUMS.txt`), install [Inno Setup](https://jrsoftware.org/isdl.php) and run the following. The output goes to `out/release`.

```powershell
powershell -ExecutionPolicy Bypass -File tools\package.ps1 -Version 0.1.0
```

| Folder | Contents |
| ------ | -------- |
| `src/EdgePdfHotkeys/` | App code (C# / WinForms / [FlaUI](https://github.com/FlaUI/FlaUI)) |
| `tools/` | `dump-edge-uia.ps1`, a diagnostic script that lists the button IDs in the Edge toolbar, and `package.ps1`, which builds the release files |
| `packaging/` | Installer script (Inno Setup) and the portable marker file |
| `design/icons/` | Icon source and the script that generates it |
| `design/promo/` | Images for the README and for introducing the app |
| `docs/planning/` | Documents from the original planning (Korean) |
| `docs/RELEASING.md` | How to cut a new version (Korean) |

## License

[MIT](LICENSE) © 2026 sedatepace

Licenses for the open-source software distributed with the app (FlaUI and others) are in [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

This is an unofficial personal project with no connection to Microsoft. Microsoft, Windows, and Microsoft Edge are trademarks of Microsoft Corporation.
