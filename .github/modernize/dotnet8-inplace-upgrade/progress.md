# Migration Progress: Upgrade RocksmithToTab to .NET 8 (In-Place)

**Session**: Task 001 — Pre-migration setup & baseline  
**Branch**: `modernize/dotnet-20260613120714`  
**Date**: 2026-06-13  

---

## Version Control

| Item | Value |
|------|-------|
| Version control | Git |
| Previous branch | `master` (`dafe0b1`) |
| Migration branch | `modernize/dotnet-20260613120714` |
| Branch created by | Coordinator (pre-created, checked out before Task 001) |

---

## Task Status

| Task | Status | Notes |
|------|--------|-------|
| 001 — Pre-migration setup & baseline | ✅ **Completed** | See baseline report below |
| 002 — Convert RocksmithToTabLib → SDK net8.0 | ⏳ Pending | |
| 003 — Convert RocksmithToTab CLI → SDK net8.0 | ⏳ Pending | |
| 004 — Convert RocksmithToTabGUI → SDK net8.0-windows | ⏳ Pending | |
| 005 — Migrate packages.config → PackageReference | ⏳ Pending | |
| 006 — Consolidate CommandLineParser | ⏳ Pending | |
| 007 — Update AssemblyInfo versioning | ⏳ Pending | |
| 008 — Clean App.config / solution | ⏳ Pending | |
| 009 — Final test & validation | ⏳ Pending | |

---

## Task 001 — Detailed Results

### 1. .NET 8 SDK Verification

| Item | Result |
|------|--------|
| .NET 8 SDK | ✅ **Present** — `8.0.421` at `C:\Program Files\dotnet\sdk` |
| .NET 9 SDK | Also present — `9.0.314` |
| Default SDK (`dotnet --version`) | `9.0.314` (active default) |
| Action required | None — .NET 8 SDK is already installed |

### 2. Baseline Build

**Tool**: Visual Studio 2022 Enterprise MSBuild (`C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe`)  
**Command**: `msbuild RocksmithToTab.sln /p:Configuration=Debug /t:Restore,Build /nologo /v:minimal`  
**Result**: ✅ **PASS** — All three projects built successfully  

| Project | Output | Status |
|---------|--------|--------|
| RocksmithToTabLib | `RocksmithToTabLib\bin\Debug\RocksmithToTabLib.dll` | ✅ Built |
| RocksmithToTab (CLI) | `RocksmithToTab\bin\Debug\RocksmithToTab.exe` | ✅ Built |
| RocksmithToTabGUI | `RocksmithToTabGUI\bin\Debug\RocksmithToTabGUI.exe` | ✅ Built |

**Pre-existing warnings** (3, all about `RocksmithToolkitLib` x86/MSIL processor mismatch):
- `MSB3270` on `RocksmithToTabLib.csproj` — processor architecture mismatch (MSIL vs x86)  
- `MSB3270` on `RocksmithToTab.csproj` — same  
- `MSB3187` on `RocksmithToTabGUI.csproj` — referenced assembly targets different processor  

These warnings pre-exist on .NET Framework 4.8.1 and are **expected to carry forward** as a known risk into the .NET 8 migration (see Task 002, Task 009 validation).

### 3. CLI Baseline Behavior

**Executable**: `RocksmithToTab\bin\Debug\RocksmithToTab.exe`  
**Version**: `RocksmithToTab 1.1.9660.21090` (VersionInfo constants: MAJOR=1, MINOR=1, BUILD=0, PATCH=0; ASSEMBLY_VERSION="1.1.0.0")

**Help output** (`--help`):
```
Copyright © Holger Frydrych 2016
  -l, --list           List songs contained in the archive. No conversions are performed.
  -s, --songs          Comma-separated list of tracks to include. (default: all)
  -a, --arr            Comma-separated list of arrangements to include. (default: all)
  -t, --split          Create a separate file for each arrangement.
  -d, --diff           (Default: 255) Difficulty level. (default: max)
  -o, --outdir         (Default: rocksmith_tabs) Path to the directory where tabs should be created.
  -f, --format         (Default: gp5) File output format, currently either 'gp5', 'gpx' or 'gpif'.
  -n, --name           (Default: {artist} - {title}) Format of the output file names.
  -x, --xml            Instead of a psarc archive, supply a number of XML files describing the arrangements.
  -r, --recursive      Also scan all subdirectories of specified directories.
  -i, --incremental    Only convert songs which were added since the last run.
  --help               Display this help screen.
  --version            Display version information.
```

**Known pre-existing bug**: `--help` and `--version` exit with `System.NullReferenceException` at `Program.cs:20` (`options.InputFiles` is null when no positional arg is provided). This is a pre-existing defect on .NET Framework 4.8.1.

**No .psarc sample files** found in the workspace — end-to-end CLI conversion cannot be run in Task 001. A sample `.psarc` must be supplied before Task 009 for full runtime validation.

### 4. WinForms GUI Baseline Behavior

**Executable**: `RocksmithToTabGUI\bin\Debug\RocksmithToTabGUI.exe`  
**Application icon**: `RocksmithToTabGUI\logo.ico` ✅ present (99,678 bytes)

**User-scoped settings** (from `Properties/Settings.settings`):

| Setting | Type | Scope | Default |
|---------|------|-------|---------|
| `RocksmithFolder` | System.String | User | *(empty)* |
| `OutputFolder` | System.String | User | *(empty)* |
| `FileNameTemplate` | System.String | User | `{artist} - {title}` |
| `OutputFormat` | System.Int32 | User | `0` |
| `IncrementalGeneration` | System.Int32 | User | `1` |

**Acceptance baseline for Task 009**: GUI must launch, show `logo.ico`, persist all 5 settings above via `RocksmithToTabGUI.Properties.Settings.Default`, and successfully invoke a conversion.

### 5. Build Artifact Inventory (Debug)

| File | Size | Notes |
|------|------|-------|
| `RocksmithToTab.exe` | 18,944 B | CLI executable |
| `RocksmithToTabGUI.exe` | 325,632 B | WinForms GUI |
| `RocksmithToTabLib.dll` | 78,336 B | Shared library |
| `CommandLine.dll` | 225,280 B | CommandLineParser 2.9.1 |
| `Newtonsoft.Json.dll` | 493,056 B | v7 bare DLL (highest CVE risk) |
| `RocksmithToolkitLib.dll` | 1,974,784 B | x86 bare DLL (highest runtime risk) |
| `MiscUtil.dll` | 172,032 B | Bare DLL |
| `X360.dll` | 250,880 B | Bare DLL |
| `zlib.net.dll` | 69,632 B | Bare DLL |

### 6. Optional try-convert / upgrade-assistant Draft

**try-convert**: Not installed.  
**upgrade-assistant**: Version `0.5.764` installed globally — but **analysis failed** with `System.MissingMethodException` (MSBuild API version incompatibility between upgrade-assistant 0.5.764 and VS 2022 current MSBuild). Tool is too old to analyze these projects.  
**Impact**: Optional task item only; Tasks 002–004 will hand-author SDK-style `.csproj` files per the plan.

---

## Blockers

| Blocker | Severity | Resolution |
|---------|----------|------------|
| No `.psarc` sample file in workspace | ⚠️ Medium | Must be supplied before Task 009 end-to-end CLI validation |
| `upgrade-assistant` v0.5.764 incompatible with VS 2022 MSBuild | ℹ️ Low | Optional item only; manual SDK migration per plan |
| Pre-existing `--help`/`--version` NullReferenceException in CLI | ℹ️ Low | Pre-existing bug; not introduced by this migration |

---

## Next Step

**Task 002** — Convert `RocksmithToTabLib` → SDK-style `net8.0`; Newtonsoft.Json 13.x; validate bare DLLs.
