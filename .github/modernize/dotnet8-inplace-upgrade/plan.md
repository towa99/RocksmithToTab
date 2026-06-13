# Modernization Plan: Upgrade RocksmithToTab to .NET 8 (In-Place)

**Project**: RocksmithToTab

> **Scope note:** This is an **in-place** upgrade from .NET Framework 4.8.1 to **.NET 8 on Windows**. WinForms is retained, all projects are converted to SDK-style, and the application is **NOT** migrated to Azure.

---

## Technical Framework

- **Language**: C# (.NET Framework 4.8.1 → .NET 8)
- **Framework**: WinForms (desktop GUI) + console CLI + class library
- **Build Tool**: MSBuild / Visual Studio (legacy non-SDK `.csproj`) → .NET SDK (`dotnet` CLI, SDK-style `.csproj`)
- **Target Frameworks**: `net8.0` (library + CLI), `net8.0-windows` (WinForms GUI)
- **Key Dependencies**: CommandLineParser 2.9.1, Newtonsoft.Json (v7 bare DLL → 13.x), and bare .NET Framework DLLs `RocksmithToolkitLib`, `X360`, `zlib.net`, `MiscUtil`

---

## Overview

This migration upgrades the three-project RocksmithToTab solution from .NET Framework 4.8.1 to .NET 8 while remaining a Windows desktop application. The application currently builds with legacy non-SDK project files, restores packages via `packages.config`/`packages/`, references several bare DLLs by `HintPath`, and ships via ClickOnce. The upgraded solution will:

- Run on the modern, supported .NET 8 runtime with SDK-style projects and `PackageReference`-based dependency management.
- Keep the existing WinForms GUI (on `net8.0-windows`), CLI, and shared library intact, with no Azure dependency.
- Modernize and de-duplicate dependencies (Newtonsoft.Json 13.x, single CommandLineParser 2.9.1) and remove obsolete ClickOnce/supportedRuntime configuration.

The migration follows a dependency-ordered, project-by-project conversion (library → CLI → GUI), followed by dependency consolidation, version/config cleanup, and full end-to-end runtime validation.

---

## Migration Impact Summary

| Application       | Original                      | New                              | Comments                                              |
|-------------------|-------------------------------|----------------------------------|-------------------------------------------------------|
| RocksmithToTabLib | .NET FW 4.8.1, non-SDK lib    | net8.0 SDK-style library         | Highest-risk bare-DLL refs; Newtonsoft.Json → 13.x    |
| RocksmithToTab    | .NET FW 4.8.1, non-SDK Exe    | net8.0 SDK-style console Exe      | packages.config → PackageReference; ClickOnce removed |
| RocksmithToTabGUI | .NET FW 4.8.1, non-SDK WinExe | net8.0-windows SDK-style WinForms | UseWindowsForms; drop System.Deployment; icon kept    |

---

## Key Risks

- **Bare .NET Framework DLLs** (`RocksmithToolkitLib`, `X360`, `zlib.net`, `MiscUtil`): not native .NET 8 assemblies; loaded via the .NET Framework compatibility shim and may fail at runtime. `RocksmithToolkitLib` is the highest risk. Validated explicitly in Task 009 with documented remediation paths (recompile from source, .NET-compatible replacement, or `net8.0-windows` + `Microsoft.Windows.Compatibility`).
- **Newtonsoft.Json v7 bare DLL**: replaced with `PackageReference` 13.x to gain support and CVE fixes.
- **ClickOnce / `System.Deployment`**: unavailable on .NET 8; grep confirmed no `ApplicationDeployment` usage, so the reference and all ClickOnce/pfx-signing config are removed.
- **WinForms designers, user Settings, and `logo.ico`**: must be wired correctly under SDK-style so `Settings.Default` and data bindings keep working.
- **`AssemblyVersion("1.1.*")` wildcards**: incompatible with deterministic SDK-style builds; version metadata is moved into the csproj and kept consistent with `VersionInfo.cs` (1.1.0.0).

---

## Migration Phases

| # | Task | Type | Depends On |
|---|------|------|------------|
| 001 | Pre-migration setup & baseline (SDK check, branch, capture build/run behavior) | upgrade | — |
| 002 | Convert RocksmithToTabLib → SDK-style `net8.0`; Newtonsoft.Json 13.x; validate bare DLLs | upgrade | 001 |
| 003 | Convert RocksmithToTab CLI → SDK-style `net8.0`; packages.config → PackageReference; remove ClickOnce | upgrade | 002 |
| 004 | Convert RocksmithToTabGUI → SDK-style `net8.0-windows`; UseWindowsForms; preserve settings/resources/icon | upgrade | 002, 003 |
| 005 | Finish packages.config → PackageReference; remove `packages/repositories.config` | upgrade | 002, 003, 004 |
| 006 | Remove orphaned CommandLineParser 1.9.71; standardize on 2.9.1 (optional central package mgmt) | upgrade | 005 |
| 007 | Remove `1.1.*` wildcards; move version metadata into csproj; keep `VersionInfo.cs` consistent | upgrade | 006 |
| 008 | Clean App.config (`supportedRuntime`); retain GUI settings config; refresh `.sln`; drop stale bin/obj | upgrade | 007 |
| 009 | Build Debug+Release; run CLI & GUI end-to-end; validate bare-DLL runtime; pass/fail sign-off | upgrade | 008 |

Detailed, execution-ready task definitions (requirements, dependencies, success criteria) live in
[.github/modernize/dotnet8-inplace-upgrade/.metadata/tasks.json](.github/modernize/dotnet8-inplace-upgrade/.metadata/tasks.json).

---

## Open Questions & Questionnaire

- [x] Q: Migrate to Azure? → A: No — in-place desktop upgrade only.
- [x] Q: Target framework(s)? → A: `net8.0` for library/CLI, `net8.0-windows` for the WinForms GUI.
- [x] Q: Keep WinForms or move UI framework? → A: Keep WinForms.
- [ ] Confirm a sample `.psarc` file is available for CLI/GUI validation in Task 009.
- [ ] Confirm whether `RocksmithToolkitLib` source is available for recompilation if the .NET 8 compatibility shim fails at runtime.
