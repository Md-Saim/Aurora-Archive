<div align="center">
  <img src="https://raw.githubusercontent.com/Md-Saim/Aurora-Archive/main/build/icon.ico" width="128" alt="Aurora Archive Logo">
  <h1>🌌 Aurora Archive</h1>
  <p><strong>A blazing fast, ultra-lightweight native Windows file archiver.</strong></p>
</div>

<br/>

Aurora Archive is a modern, minimalist alternative to legacy file extraction utilities. Built entirely as a native Windows C# application, it leverages the legendary **7-Zip** compression engine while maintaining an incredibly tiny footprint (less than **1 Megabyte**!).

It fully integrates into your Windows Shell, providing a seamless "right-click" context menu experience that feels exactly like it belongs in the operating system.

## ✨ Features

- 🪶 **Ultra-Lightweight**: No Electron, no Chromium bloat. The final installer is barely `~900 KB`!
- ⚡ **Blazing Fast**: Uses the standalone `7za.exe` LZMA SDK engine for maximum performance.
- 🖱️ **Shell Integration**: Full native right-click context menus (`Extract Here`, `Add to .zip`, etc.).
- 🎨 **Minimalist UI**: A clean, distraction-free native Windows Form interface.
- 📦 **Format Support**: Supports extracting `.zip`, `.7z`, `.rar`, `.tar`, and `.gz`, and compressing to `.zip` and `.7z`.

## 🛠️ Technologies Used

- **C# / .NET Framework**: Core application logic and native WinForms GUI.
- **7-Zip (LZMA SDK)**: The underlying high-performance compression/extraction engine.
- **NSIS (Nullsoft Scriptable Install System)**: Used to build the seamless, single-file installer and handle Windows Registry context menu injections.

## 🚀 Installation

1. Go to the [Releases](#) tab on this repository.
2. Download the latest `AuroraArchive-Setup.exe`.
3. Run the installer and follow the wizard.
4. **Done!** You can now right-click any archive or folder on your computer to see the `Aurora Archive` options.

## 💻 Building from Source

If you'd like to compile Aurora Archive yourself, you don't even need Visual Studio! You can use the built-in C# compiler that comes with Windows.

1. Clone this repository.
2. Run the build script or use `csc.exe` directly:
```bash
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /target:winexe /out:dist\AuroraArchive.exe /win32icon:build\icon.ico AuroraArchive.cs
```
3. Copy `7za.exe` into the `dist` folder.
4. Compile the installer using **makensis** on `build\setup.nsi`.

## 📜 License

This project is licensed under the [ISC License](LICENSE). 

---

<div align="center">
  <b>Made with ❤️ by <a href="https://github.com/Md-Saim">Md-Saim</a></b>
</div>
