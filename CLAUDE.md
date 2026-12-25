# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

"MC Dept App" is a C# WinForms desktop app (.NET Framework 4.7.2, old-style `.csproj`) for a factory's Machine Department. It covers semi-finished goods transfer, NG (defect) recording, raw material stock, machine plans, stocktaking, spare parts and labels/reports. UI text and many comments are in Khmer; files are UTF-8, so preserve the encoding when editing.

## Build and run

MSBuild is not on PATH, and `dotnet build` is not the toolchain for this project. From PowerShell at the repo root:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" MachineDeptApp.csproj /p:Configuration=Debug /m /nologo /v:minimal
```

- Output is `bin\Debug\MC Dept App.exe`. To check compilation without touching it, add `/p:OutputPath=<dir>\ /p:IntermediateOutputPath=<dir>\obj\`.
- About 28 unused-field warnings are normal.
- There are no automated tests and no linter; a clean build is the only automated check.
- The NuGet package (Excel interop) is committed under `packages/`, so no restore is needed.
- To open one form directly while designing, temporarily change `Application.Run(new LoginForm())` in `Program.cs`.

### Runtime requirements

- Run with `bin\Debug` as the working directory: settings, `Template\`, `Sound\`, `Report\` and `ErrorReport\` are all resolved from `Environment.CurrentDirectory`.
- Database settings come from gitignored, base64-encoded `.ini` files in `bin\Debug`. The connection classes swallow read errors, so a missing file only shows up later as a failed connection.
- Label and report printing needs Microsoft Excel installed.
- `bin/Debug` is partly tracked: Excel templates, sounds and helper exes are source assets there. Do not clean or delete the folder.

## Architecture

**Startup:** `Program.cs` (single-instance mutex) → `LoginForm` (`tbUser`) → `MenuFormV2`, the MDI shell. The logged-in user's name is the static `MenuFormV2.UserForNextForm`, used for `RegBy`/`UpdateBy` columns. The update prompt compares the exe's last-write time with `tbUpdateHistory` and launches `UpdateChecker.exe`.

**No layers:** each form contains its own UI logic, SQL and Excel output. Folders group forms by feature. Dialogs often receive the parent form in the constructor and write straight into its grid.

**Databases (SQL Server, ADO.NET):** create the class, call `.Connection()`, then open/close its connection manually.

| Class | Settings file | Use |
| --- | --- | --- |
| `SQLConnect` (`.con`) | `SystemSetting.ini` | Main app database (`tb*`, `Mst*` tables) |
| `SQLConnectOBS` (`.conOBS`) | `SystemSettingOBS.ini` | OBS, the external system holding item masters, production orders and transactions (`mst*`, `prg*` tables) |
| `SQLConnectAllSection` (`.con`) | `SystemSettingAllSection.ini` | `AllSection/` forms |
| `SQLConnectUpdate` (`.con`) | `UpdateSetting.ini` | Update check only |

App and OBS data live on separate connections, so they are combined in memory with `DataTable`s rather than SQL joins. The schema is not in the repo, apart from two table scripts in `bin/*.sql`; infer columns from existing queries.

**Stock ledger:** `tbSDMCAllTransaction` is the central raw material ledger, written by many forms.
- `LocCode`: `KIT3` (kitting), `WIR1` (wire stock), `MC1` (machine in-process). Names are in `tbSDMCLocation`.
- `Funct` is the transaction type (names in `tbSDMCFunction`); each type has its own `SysNo` prefix plus a 10-digit sequence, taken from the last row of that type.
- Rows hold `ReceiveQty`, `TransferQty` and signed `StockValue`; on-hand stock is the sum of `StockValue` where `CancelStatus = 0`. A move between locations is a pair of rows.

**Excel output:** forms open a workbook from `Template\` through interop, fill it, save under `Report\`, then kill leftover Excel processes that have no window title.

## Making changes

- **New files must be added to `MachineDeptApp.csproj`** (`Compile` for `.cs` and `.Designer.cs`, `EmbeddedResource` for `.resx`); there is no globbing.
- **Some files on disk are not compiled**, so check the `.csproj` before editing. Examples: `MenuForm.cs` (replaced by `MenuFormV2`), `SDCountingForm.cs`, and the `SemiPressInput*` forms directly in `SemiPress/` (the live ones are in `SemiPress/SemiPress1/`).
- **Adding a menu screen** takes two edits in `MenuFormV2.cs`: a row in `dtChildRoot` or `dtChildRootofChild` (in `MenuFormV2_Load`), and an `if` block in `TreeViewMenu_NodeMouseDoubleClick`. They are matched by the Khmer/English menu text, which must be identical and unique; the form-name string must equal the form's `Name`. Root nodes are referenced by index.
- **Menu permissions** are also in `MenuFormV2_Load`. They remove nodes **by position** (e.g. `Nodes[5].Nodes[3]`) based on role and hard-coded user IDs, so inserting or reordering menu rows can hide the wrong screen or expose a restricted one. Update those indexes too.
- **Expiry check:** `MenuFormV2_Load` disables the whole menu when the PC clock's year is before 2020 or after 2028.
- **Namespaces do not always match folders**, e.g. `MCSDControl/WIR1 (Wire Stock)` is `MachineDeptApp.MCSDControl.WIR1__Wire_Stock_` and `NG Input` is `MachineDeptApp.NG_Input`.
- **Messages:** use the `MsgClass/` wrappers or `MessageBox.Show` with the title `"Rachhan System"`. `QuestionMsgClass.UserClickedYes` is never reset to false, so reset it before reusing an instance.
