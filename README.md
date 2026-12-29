# Simple PRN Printer

Minimal VB.NET WinForms app that sends a selected `.prn` file as raw bytes to a selected Windows printer. No database, no polling, no templates.

The UI is custom-drawn to look modern (flat cards, gradient header, rounded corners, Segoe MDL2 icons) with **no third-party dependencies** — it runs out of the box without DevExpress or any paid control library.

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

> To use real DevExpress controls instead, a DevExpress NuGet feed/license is required on the machine; the app currently avoids that dependency on purpose.
