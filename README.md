<p align="center">
  <img src="Assets/logo.png" alt="KeyCast logo" />
</p>

<h1 align="center">KeyCast</h1>

<p align="center">
  A lightweight Windows utility for building and sending keystroke sequences to any desktop window.
</p>

## Features

- **Target any window** — pick from a live list of visible running windows or enter a custom window title; minimized windows are restored automatically and focus is verified before sending.
- **Color-coded key palette** — click-to-add key chips organized across **Common** (watermelon red), **Combos** (sky blue: `Ctrl`, `Alt`, `Shift`), **Letters** (mint green, dynamically loaded from all installed keyboard layouts — upper & lower case), **Numbers** (butter yellow), **Symbols** (lavender, with `SendKeys` syntax characters safely escaped), and **Function** (apricot orange, `F1`–`F16`) tabs.
- **Sequence builder** — left-to-right wrapping token chips that preserve each key's group color, with drag-and-drop reordering, click-to-select delete (`Del`), repeat ×N, clear all, and `.kcast` file save/load presets (**Save...** is disabled when empty).
- **Native OS theming** — follows Windows Light/Dark mode automatically (including immersive dark title bar and themed inputs) with DPI awareness.
- **Zero third-party dependencies** — targets `.NET Framework 4.8` using only `System`, `System.Drawing`, and `System.Windows.Forms` (~91 KB Release executable).

## Requirements

- Windows 10 / 11 with **.NET Framework 4.8**

## Download & Run

Download `KeyCast.exe` from the latest [GitHub Release](../../releases) and run it directly — no installation required.

## Build from Source

```powershell
msbuild KeyCast\KeyCast.csproj /t:build /p:Configuration=Release /nologo /v:minimal
```

The compiled executable is written to `KeyCast\bin\Release\KeyCast.exe`.
