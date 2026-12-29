# Simple PRN Printer

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?logo=visualbasic&logoColor=white)
![Platform](https://img.shields.io/badge/Platform-Windows-0078D4?logo=windows&logoColor=white)
![UI](https://img.shields.io/badge/UI-WinForms-4F46E5)
![Print mode](https://img.shields.io/badge/Print-RAW%20spooler-059669)
![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)
[![Download latest release](https://img.shields.io/github/v/release/phintegrator/simple-prn-printer?label=download%20latest&logo=github)](https://github.com/phintegrator/simple-prn-printer/releases/latest)
![Last commit](https://img.shields.io/github/last-commit/phintegrator/simple-prn-printer)

Minimal VB.NET WinForms app that sends a selected `.prn` file as raw bytes to a selected Windows printer. No database, no polling, no templates.

The UI is custom-drawn to look modern: flat cards, gradient header, rounded corners and Segoe MDL2 icons, with no third-party dependencies.

## Download

Grab the latest build from the [Releases page](https://github.com/phintegrator/simple-prn-printer/releases/latest). Each release attaches:

- a **self-contained** single-exe build (extract and run, no .NET install needed)
- a small **framework-dependent** build (requires the .NET 9 Desktop Runtime)

## Build & run

```powershell
dotnet run
```

Or build a standalone executable:

```powershell
dotnet build -c Release
```

The exe is at `bin\Release\net9.0-windows\SimplePrnPrinter.exe`.

## Usage

1. Pick a printer from the dropdown (it shows the Windows default badge and refreshes with the refresh button or `F5`).
2. Choose a `.prn` file: click the drop zone, drag & drop a file anywhere on the window, or press `Ctrl+O`.
3. Click **Print** (or press `Ctrl+Enter`).

A status strip under the Print button shows progress: neutral hint, "Sending...", green success, or red error message with the reason.

## UX details

- Remembers the last used printer, file and folder in `%LOCALAPPDATA%\SimplePrnPrinter\settings.json`.
- Dropdown supports mouse, mouse wheel and keyboard (Up/Down/Enter/Esc).
- File summary shows name, path, size, and a remove (×) button.
- Printing runs off the UI thread so the window stays responsive while the job is submitted.
- Keyboard: `Ctrl+O` browse, `F5` refresh printers, `Ctrl+Enter` print, `Esc` closes dropdown.

## How printing works

The file is sent with data type `RAW` via the Windows spooler (`OpenPrinter` / `StartDocPrinter` / `WritePrinter`), the same approach as `RawPrinterHelper.vb` in Essence AutoPrint, just trimmed down with proper error reporting.

## Files

| File | Purpose |
| --- | --- |
| `SimplePrnPrinter.vbproj` | Project file (.NET 9, WinForms, VB) |
| `Program.vb` | Entry point |
| `MainForm.vb` | Window layout, printer list, file selection, print flow |
| `UiControls.vb` | Custom-drawn controls: header, cards, buttons, dropdown, drop zone, status banner |
| `RawPrinterHelper.vb` | Raw spooler printing helper |
| `Settings.vb` | Last printer/file/folder persistence |

## License

[MIT](LICENSE) © 2026 phintegrator
