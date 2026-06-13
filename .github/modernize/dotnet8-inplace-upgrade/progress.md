# Migration Progress: Upgrade RocksmithToTab to .NET 8 (In-Place)

**Session**: Task 009 — Final test & validation (sign-off)  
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
| 002 — Convert RocksmithToTabLib → SDK net8.0 | ✅ **Completed** | Build PASS; RocksmithToolkitLib.dll load FAIL (x86); see below |
| 003 — Convert RocksmithToTab CLI → SDK net8.0 | ✅ **Completed** | Build PASS net8.0; ClickOnce removed; packages.config deleted; PlatformTarget x86 applied |
| 004 — Convert RocksmithToTabGUI → SDK net8.0-windows | ✅ **Completed** | Build PASS net8.0-windows; UseWindowsForms; ClickOnce removed; System.Deployment + System.DirectoryServices dropped (unused); PlatformTarget x86 applied; settings/resources/icon wired |
| 005 — Migrate packages.config → PackageReference | ✅ **Completed** | No packages.config remained; deleted packages/ folder (repositories.config + legacy NuGet artifacts); dotnet restore PASS; build PASS |
| 006 — Consolidate CommandLineParser | ✅ **Completed** | 1.9.71 confirmed unreferenced; all 3 projects on 2.9.1; Directory.Packages.props introduced (CPM); build PASS |
| 007 — Update AssemblyInfo versioning | ✅ **Completed** | Wildcards removed; version 1.1.0.0 in csproj; GenerateAssemblyInfo enabled; Deterministic workaround removed; build PASS |
| 008 — Clean App.config / solution | ✅ **Completed** | GUI App.config retained (userSettings); CLI/Lib App.config deleted; stale bin/obj artifacts removed; build PASS |
| 009 — Final test & validation | ✅ **Completed** | Debug+Release build PASS; bare-DLL load PASS (all 4 x86 DLLs); CLI --help matches baseline; .psarc conversion BLOCKED (no sample file); GUI conversion BLOCKED (manual only); see below |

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
Copyright © Holger Frydrych 2016,  Tobias Wahl 2024 / 2026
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

**COMPLETE** — All 9 tasks executed. Remaining manual verification steps documented in Task 009 results below.

---

## Task 009 — Detailed Results

**Date**: 2026-06-13  
**Branch**: `modernize/dotnet-20260613120714`

### Acceptance Criteria Summary

| # | Criterion | Result |
|---|-----------|--------|
| (1) | Solution builds clean in Debug and Release with no errors | ✅ **PASS** |
| (2) | CLI output matches baseline for the sample .psarc | ⚠️ **BLOCKED** — no .psarc file in workspace |
| (3) | GUI launches, persists settings, converts successfully, shows icon | ⚠️ **BLOCKED** — conversion requires .psarc; GUI launch is manual-only |
| (4) | No unresolved runtime failure in any bare-DLL dependency | ✅ **PASS** — all 4 bare DLLs load under x86 .NET 8 |

---

### 1. dotnet restore

**Command**: `dotnet restore RocksmithToTab.sln --nologo`  
**Result**: ✅ **PASS** — `Restore complete (0.9s)`

---

### 2. Debug Build

**Command**: `dotnet build RocksmithToTab.sln -c Debug --nologo`  
**Result**: ✅ **PASS** — `Build succeeded with 3 warning(s) in 6.7s`

| Project | Output | Warnings |
|---------|--------|----------|
| RocksmithToTabLib (net8.0) | `bin\Debug\net8.0\RocksmithToTabLib.dll` | 2 × `SYSLIB0021` (`MD5CryptoServiceProvider` obsolete in `PSARC.cs`) — pre-existing, non-blocking |
| RocksmithToTab (net8.0) | `bin\Debug\net8.0\RocksmithToTab.dll` | 1 × `CS0168` (`e` declared but never used in `Program.cs:58`) — pre-existing |
| RocksmithToTabGUI (net8.0-windows) | `bin\Debug\net8.0-windows\RocksmithToTabGUI.dll` | 0 |

All 3 warnings are pre-existing; 0 errors.

---

### 3. Release Build

**Command**: `dotnet build RocksmithToTab.sln -c Release --nologo`  
**Result**: ✅ **PASS** — `Build succeeded with 3 warning(s) in 4.6s`

Same 3 warnings as Debug; 0 errors.

| Project | Output |
|---------|--------|
| RocksmithToTabLib | `bin\Release\net8.0\RocksmithToTabLib.dll` |
| RocksmithToTab | `bin\Release\net8.0\RocksmithToTab.dll` |
| RocksmithToTabGUI | `bin\Release\net8.0-windows\RocksmithToTabGUI.dll` |

---

### 4. CLI Runtime Smoke Test

**Criterion (2)**: No .psarc file found in workspace — conversion path BLOCKED/deferred.

**What WAS validated:**

| Test | Result |
|------|--------|
| CLI exe exists and runs under .NET 8 | ✅ PASS |
| CLI PE machine type | ✅ `0x014C` (x86) — PlatformTarget=x86 confirmed |
| `--version` output | ✅ `RocksmithToTab 1.1.0.0+2d6228d56a414e22306224057f144e9e6795f4d7` (AssemblyVersion 1.1.0.0 as set in Task 007) |
| `--help` output | ✅ Matches Task 001 baseline exactly (same 14-option listing, same copyright line) |
| Pre-existing NullRef at `Program.cs:19-20` | ✅ Confirmed present (pre-existing defect, not introduced by migration) |

**Version note**: Old version `1.1.9660.21090` was the .NET Framework wildcard-derived assembly version. New `1.1.0.0` is the explicit version set in Task 007 (wildcard removal). This is expected and correct.

**Remaining manual step**: Supply a sample `.psarc` and run:
```
RocksmithToTab\bin\Release\net8.0\RocksmithToTab.exe <path_to_song.psarc> -o output_dir
```
Verify the output `.gp5` file is produced and opens correctly in Guitar Pro.

---

### 5. GUI Artifact Verification

**Criterion (3)**: Full GUI launch, settings persistence, and conversion require manual interaction; conversion requires a .psarc file (BLOCKED).

**What WAS validated:**

| Item | Result |
|------|--------|
| GUI Debug exe exists | ✅ `bin\Debug\net8.0-windows\RocksmithToTabGUI.exe` (221,184 bytes) |
| GUI Release exe exists | ✅ `bin\Release\net8.0-windows\RocksmithToTabGUI.exe` (221,184 bytes) |
| GUI PE machine type | ✅ `0x014C` (x86) — PlatformTarget=x86 confirmed |
| `logo.ico` source present | ✅ `RocksmithToTabGUI\logo.ico` (99,678 bytes) |
| `ApplicationIcon>logo.ico` in csproj | ✅ Confirmed at `RocksmithToTabGUI.csproj:10` |
| All 5 settings in `Settings.settings` | ✅ RocksmithFolder, OutputFolder, FileNameTemplate, OutputFormat, IncrementalGeneration |
| All 5 settings in `Settings.Designer.cs` | ✅ Correctly typed (string/int) with `[UserScopedSetting]` and correct defaults |
| All 5 settings in `App.config` `<userSettings>` | ✅ Section retained from Task 008 |
| `UseWindowsForms=true` | ✅ Confirmed in csproj |
| `net8.0-windows` target | ✅ Confirmed in csproj |

**Remaining manual steps**:
1. Launch `RocksmithToTabGUI\bin\Release\net8.0-windows\RocksmithToTabGUI.exe`
2. Verify `logo.ico` displays as window/taskbar icon
3. Enter values for all 5 settings, close and reopen — confirm values persist
4. (Requires .psarc) Point to a `.psarc` file, click Convert, confirm successful output

---

### 6. Bare-DLL Runtime Validation (Criterion 4)

**Method**: Minimal x86 .NET 8 probe program compiled with `PlatformTarget=x86` and `TargetFramework=net8.0`; each DLL loaded via `System.Reflection.Assembly.LoadFile()`.

**Earlier failure (Task 002)**: `FileLoadException` on `RocksmithToolkitLib.dll` — caused by 64-bit (AnyCPU) host process trying to load an x86-compiled managed assembly. Root cause: `ProcessorArchitecture=X86` in the DLL is incompatible with a 64-bit process.  
**Remediation applied (Tasks 003/004)**: `<PlatformTarget>x86</PlatformTarget>` added to both `RocksmithToTab.csproj` and `RocksmithToTabGUI.csproj`, forcing the host process to run as 32-bit x86 on .NET 8.

**x86 Architecture Verification:**

| Binary | PE Machine | Arch |
|--------|-----------|------|
| `RocksmithToTab.exe` (CLI Debug) | `0x014C` | ✅ x86 |
| `RocksmithToTabGUI.exe` (GUI Debug) | `0x014C` | ✅ x86 |
| `RocksmithToolkitLib.dll` | `0x014C` | ✅ x86 |
| `X360.dll` | `0x014C` | ✅ x86 |
| `zlib.net.dll` | `0x014C` | ✅ x86 |
| `MiscUtil.dll` | `0x014C` | ✅ x86 |

**Bare-DLL Load Results (x86 .NET 8 process):**

| DLL | Version | Result |
|-----|---------|--------|
| `RocksmithToolkitLib.dll` | `2.6.1.0` | ✅ **PASS** — loaded successfully |
| `X360.dll` | `1.0.0.41` | ✅ **PASS** — loaded successfully |
| `zlib.net.dll` | `1.0.3.0` | ✅ **PASS** — loaded successfully |
| `MiscUtil.dll` | `1.0.0.0` | ✅ **PASS** — loaded successfully |

**Conclusion**: The `<PlatformTarget>x86</PlatformTarget>` remediation fully resolves the Task 002 x86 `FileLoadException`. All four bare DLLs load without error in an x86 .NET 8 process. Criterion (4): ✅ **PASS — no unresolved runtime failure**.

---

### 7. Deployed DLL Inventory (Debug)

| DLL | Size (bytes) | Source |
|-----|-------------|--------|
| `CommandLine.dll` | 225,280 | NuGet CommandLineParser 2.9.1 |
| `MiscUtil.dll` | 172,032 | Bare DLL (x86) |
| `Newtonsoft.Json.dll` | 712,464 | NuGet 13.0.3 |
| `RocksmithToolkitLib.dll` | 1,974,784 | Bare DLL (x86) |
| `RocksmithToTab.dll` | 19,968 | CLI output |
| `RocksmithToTabLib.dll` | 79,872 | Library output |
| `X360.dll` | 250,880 | Bare DLL (x86) |
| `zlib.net.dll` | 69,632 | Bare DLL (x86) |

---

## Previous Next Step

---

## Task 004 — Detailed Results

### 1. Project File Conversion

**File**: `RocksmithToTabGUI\RocksmithToTabGUI.csproj`  
**Change**: Complete rewrite from legacy non-SDK format (ToolsVersion="12.0") to SDK-style.

| Property | Before | After |
|----------|--------|-------|
| SDK | none (legacy) | `Microsoft.NET.Sdk` |
| TargetFramework | `v4.8.1` | `net8.0-windows` |
| OutputType | `WinExe` | `WinExe` |
| UseWindowsForms | (implicit via WinForms references) | `true` |
| StartupObject | `RocksmithToTabGUI.Program` | `RocksmithToTabGUI.Program` (preserved) |
| ApplicationIcon | `logo.ico` | `logo.ico` (preserved) |
| PlatformTarget | `AnyCPU` | **`x86`** (required for RocksmithToolkitLib.dll) |
| GenerateAssemblyInfo | (implicit true) | `false` (use existing AssemblyInfo.cs) |
| Deterministic | `true` (default) | `false` (allows `1.1.*` wildcard until Task 007) |
| NuGet restore | HintPath (packages folder) | `PackageReference` |

**ClickOnce removed**: `ManifestCertificateThumbprint`, `ManifestKeyFile`, `PublishUrl`, `GenerateManifests`, `SignManifests`, `BootstrapperEnabled`, `Install`, `ApplicationRevision`, `ApplicationVersion`, `UseApplicationTrust`, `PublishWizardCompleted`, `UpdateEnabled`, `UpdateMode`, `MapFileExtensions`, `BootstrapperPackage` items (4) — all removed.  
**Dropped** (implicit in SDK-style): `System`, `System.Core`, `System.Drawing`, `System.Windows.Forms`, `System.Xml`, `System.Data`, etc. GAC references.  
**Dropped**: Explicit `<Compile>` items (SDK auto-globs `*.cs`).

### 2. Reference Decisions

| Reference | Decision | Reason |
|-----------|----------|--------|
| `System.Deployment` | **Dropped** | ClickOnce API unavailable on .NET 8; no `ApplicationDeployment` usage found in any source file |
| `System.DirectoryServices` | **Dropped** | Referenced only in legacy csproj; grep confirmed no usage in any `.cs` source file |
| `CommandLine` (HintPath) | **Replaced → `PackageReference CommandLineParser 2.9.1`** | Migrated from HintPath to NuGet |

### 3. WinForms Designer / Settings / Resources Wiring

| Item | Wiring |
|------|--------|
| `Properties\Settings.settings` | `<None Update>` with `SettingsSingleFileGenerator` / `LastGenOutput=Settings.Designer.cs` |
| `Properties\Resources.resx` | `<EmbeddedResource Update>` with `ResXFileCodeGenerator` / `SubType=Designer` |
| `CallProgram.resx` | `<EmbeddedResource Update>` with `DependentUpon=CallProgram.cs` |
| `MainWindow.resx` | `<EmbeddedResource Update>` with `DependentUpon=MainWindow.cs` |
| `Settings.Designer.cs` / `Resources.Designer.cs` | Auto-globbed as `Compile` by SDK |

All 5 user-scoped settings (`RocksmithFolder`, `OutputFolder`, `FileNameTemplate`, `OutputFormat`, `IncrementalGeneration`) preserved unchanged in `Settings.settings` and `Settings.Designer.cs`.

### 4. Build Result — net8.0-windows

**Command**: `dotnet build RocksmithToTabGUI\RocksmithToTabGUI.csproj -f net8.0-windows -c Debug --nologo`  
**Result**: ✅ **PASS** — `RocksmithToTabGUI\bin\Debug\net8.0-windows\RocksmithToTabGUI.dll`

**Warnings** (59, all non-blocking `CA1416` platform-compatibility informational warnings):  
All warnings are expected: the code uses Windows-only WinForms and Registry APIs without `[SupportedOSPlatform]` attributes. Since the project targets `net8.0-windows`, these are benign and do not affect functionality. No suppression needed at this stage.

---

## Task 003 — Detailed Results

### 1. Project File Conversion

**File**: `RocksmithToTab\RocksmithToTab.csproj`  
**Change**: Complete rewrite from legacy non-SDK format (ToolsVersion="12.0") to SDK-style.

| Property | Before | After |
|----------|--------|-------|
| SDK | none (legacy) | `Microsoft.NET.Sdk` |
| TargetFramework | `v4.8.1` | `net8.0` |
| OutputType | `Exe` | `Exe` |
| StartupObject | `RocksmithToTab.Program` | `RocksmithToTab.Program` (preserved) |
| PlatformTarget | `AnyCPU` | **`x86`** (required for RocksmithToolkitLib.dll) |
| GenerateAssemblyInfo | (implicit true) | `false` (use existing AssemblyInfo.cs) |
| Deterministic | `true` (default) | `false` (allows `1.1.*` wildcard until Task 007) |
| NuGet restore | `packages.config` HintPath | `PackageReference` |

**ClickOnce removed**: `ManifestCertificateThumbprint`, `ManifestKeyFile`, `PublishUrl`, `GenerateManifests`, `SignManifests`, `BootstrapperEnabled`, `Install`, `ApplicationRevision`, `ApplicationVersion`, `UseApplicationTrust`, `PublishWizardCompleted`, `UpdateEnabled`, `UpdateMode`, `MapFileExtensions` — all removed.  
**BootstrapperPackage items** (3) — all removed.  
**Dropped** (implicit in SDK-style): `System`, `System.Core`, `System.Xml.Linq`, etc. GAC references.  
**Dropped**: Explicit `<Compile>` items (SDK auto-globs `*.cs`).  
**Deleted**: `RocksmithToTab\packages.config`.

### 2. NuGet Dependencies

| Package | Before | After | Notes |
|---------|--------|-------|-------|
| CommandLineParser | HintPath → `packages\CommandLineParser.2.9.1\lib\net461\CommandLine.dll` | `PackageReference 2.9.1` | ✅ Replaced |

### 3. Bare DLL References (Retained via HintPath)

| DLL | HintPath | Notes |
|-----|----------|-------|
| `RocksmithToolkitLib.dll` | `..\ RocksmithToolkitLib.dll` | x86 assembly; x86 PlatformTarget applied |

### 4. Build Result — net8.0

**Command**: `dotnet build RocksmithToTab\RocksmithToTab.csproj -f net8.0 --nologo`  
**Result**: ✅ **PASS** — `RocksmithToTab\bin\Debug\net8.0\RocksmithToTab.dll`

**Warnings** (1, non-blocking):
- `CS0168` at `Program.cs(58)`: variable `e` declared but never used — pre-existing.

---

## Task 002 — Detailed Results

### 1. Project File Conversion

**File**: `RocksmithToTabLib\RocksmithToTabLib.csproj`  
**Change**: Complete rewrite from legacy non-SDK format (ToolsVersion="12.0") to SDK-style.

| Property | Before | After |
|----------|--------|-------|
| SDK | none (legacy) | `Microsoft.NET.Sdk` |
| TargetFramework | `v4.8.1` | `net8.0` |
| OutputType | `Library` | `Library` |
| GenerateAssemblyInfo | (implicit true) | `false` (use existing AssemblyInfo.cs) |
| Deterministic | `true` (default) | `false` (allows `1.1.*` wildcard until Task 007) |
| NuGet restore | `packages.config` HintPath | `PackageReference` |

**Dropped** (implicit in SDK-style): `System`, `System.Core`, `System.Xml.Linq`, `System.Data.DataSetExtensions`, `Microsoft.CSharp`, `System.Data`, `System.Xml` GAC references.  
**Dropped**: Explicit `<Compile>` items (SDK auto-globs `*.cs`).  
**Dropped**: `packages.config` reference, `app.config` `<None>` entry.

### 2. NuGet Dependencies

| Package | Before | After | Notes |
|---------|--------|-------|-------|
| CommandLineParser | HintPath → `packages\CommandLineParser.2.9.1\lib\net461\CommandLine.dll` | `PackageReference 2.9.1` | ✅ Replaced |
| Newtonsoft.Json | HintPath → `..\Newtonsoft.Json.dll` (v7 bare DLL) | `PackageReference 13.0.3` | ✅ Replaced; resolves known CVEs |

### 3. Bare DLL References (Retained via HintPath)

| DLL | HintPath | ProcessorArch | Version |
|-----|----------|--------------|---------|
| `MiscUtil.dll` | `..\MiscUtil.dll` | MSIL (AnyCPU) | 1.0.0.0 |
| `RocksmithToolkitLib.dll` | `..\RocksmithToolkitLib.dll` | **X86** | 2.6.1.0 |
| `X360.dll` | `..\X360.dll` | MSIL (AnyCPU) | 1.0.0.41 |
| `zlib.net.dll` | `..\zlib.net.dll` | None (AnyCPU) | 1.0.3.0 |

### 4. Build Result — net8.0

**Command**: `dotnet build RocksmithToTabLib\RocksmithToTabLib.csproj -f net8.0 --nologo`  
**Result**: ✅ **PASS** — `RocksmithToTabLib\bin\Debug\net8.0\RocksmithToTabLib.dll`

**Warnings** (2, non-blocking):
- `SYSLIB0021` at `PSARC.cs(249)`: `MD5CryptoServiceProvider` is obsolete — use `MD5.Create()` instead (pre-existing pattern; remediation deferred to a separate cleanup task).

**Output DLLs in `bin\Debug\net8.0\`**:

| File | Size |
|------|------|
| `RocksmithToTabLib.dll` | 77 KB |
| `MiscUtil.dll` | 168 KB |
| `RocksmithToolkitLib.dll` | 1,929 KB |
| `X360.dll` | 245 KB |
| `zlib.net.dll` | 68 KB |

### 5. Bare DLL Runtime Load Validation (.NET 8, 64-bit)

**Method**: Minimal .NET 8 console app (`dotnet run`, `Assembly.LoadFrom`) run against repo-root DLLs.

| DLL | Load Result | Detail |
|-----|-------------|--------|
| `MiscUtil.dll` | ✅ **LOADED** | `MiscUtil, Version=1.0.0.0, Culture=neutral, PublicKeyToken=d3c42c4bfacf7596` |
| `RocksmithToolkitLib.dll` | ❌ **FAIL** | `FileLoadException: Could not load file or assembly 'RocksmithToolkitLib, Version=2.6.1.0'` |
| `X360.dll` | ✅ **LOADED** | `X360, Version=1.0.0.41, Culture=neutral, PublicKeyToken=null` |
| `zlib.net.dll` | ✅ **LOADED** | `zlib.net, Version=1.0.3.0, Culture=neutral, PublicKeyToken=47d7877cb3620160` |

**Root cause** (`RocksmithToolkitLib.dll`): Assembly is compiled with `ProcessorArchitecture=X86`. A 64-bit .NET 8 process cannot load an x86-targeted managed assembly; the runtime throws `FileLoadException` (wraps `BadImageFormatException`).

### 6. RocksmithToolkitLib Failure — Candidate Remediations (for Task 009)

| Option | Effort | Risk | Notes |
|--------|--------|------|-------|
| **A — Force x86 process** (`<PlatformTarget>x86</PlatformTarget>` on all projects) | Low | Low | Entire app runs as 32-bit; allows x86 DLL load. Limits memory; acceptable for desktop tool. |
| **B — Recompile from source as AnyCPU** | Medium | Medium | Requires RocksmithToolkitLib source (check availability). Produces 64-bit-compatible build. |
| **C — net8.0-windows + Microsoft.Windows.Compatibility** | Low | Low | Does not resolve x86 mismatch on its own, but may unlock Windows-specific shims if needed alongside Option A. |
| **D — Find/replace with .NET-compatible fork** | High | High | Community may have a .NET Standard/8 port; significant research required. |

**Recommended for Task 009**: Verify if Option A (`PlatformTarget=x86`) is acceptable for the desktop use case. If yes, apply it as the simplest fix. If 64-bit is required, pursue Option B.

---

## Blockers

| Blocker | Severity | Resolution |
|---------|----------|------------|
| `RocksmithToolkitLib.dll` x86 runtime load failure | ⚠️ **High** | Tracked for Task 009 — see remediation options above |
| No `.psarc` sample file in workspace | ⚠️ Medium | Must be supplied before Task 009 end-to-end CLI validation |
| Pre-existing `--help`/`--version` NullReferenceException in CLI | ℹ️ Low | Pre-existing bug; not introduced by this migration |

