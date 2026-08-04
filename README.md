# RocksmithToTab

RocksmithToTab converts Rocksmith 2014 arrangements from `.psarc` archives to Guitar Pro formats (`.gp5`, `.gpx`) and GPIF (`.gpif`).

The repository is now fully migrated to SDK-style .NET projects and targets `net10.0` across all active projects.

## What This Repository Contains

- `RocksmithToTab`: CLI converter
- `RocksmithToTabGUI`: Avalonia desktop GUI (Windows/Linux/macOS capable build)
- `RocksmithToTabLib`: conversion and archive processing logic
- `RocksmithToolkitLib`: source-based toolkit compatibility layer used by this solution

## Current State (Post-Migration)

- All projects target `net10.0`
- Legacy root DLL dependencies have been removed from project `HintPath` references
- `RocksmithToolkitLib` is built from source inside this repository
- Linux-targeted builds are validated at project level (`linux-x64`)

## Screenshots

Main window:

![GUI](pics/gui.jpg)

Example generated tabs:

![Sample 1](pics/sample1.jpg)
![Sample 2](pics/sample2.jpg)

## Requirements

- .NET 10 SDK
- Rocksmith 2014 installation (for `songs.psarc` and DLC archives)

Notes:

- The GUI can auto-detect Rocksmith paths on Windows.
- On Linux/macOS, manual selection of the Rocksmith folder is typically required.

## Build

From repository root:

```powershell
dotnet build .\RocksmithToTab.sln
```

Optional Linux RID checks (project-level):

```powershell
dotnet build .\RocksmithToTab\RocksmithToTab.csproj -r linux-x64
dotnet build .\RocksmithToTabGUI\RocksmithToTabGUI.csproj -r linux-x64
```

## Run

### GUI

```powershell
dotnet run --project .\RocksmithToTabGUI\
```

### CLI

```powershell
dotnet run --project .\RocksmithToTab\ -- <input>
```

Examples:

```powershell
# Convert one archive
dotnet run --project .\RocksmithToTab\ -- "C:\Path\To\dlc\song_p.psarc"

# Convert all archives in a folder recursively
dotnet run --project .\RocksmithToTab\ -- "C:\Path\To\Rocksmith2014" -r
```

## CLI Options

Current options (from `--help`):

- `-l, --list`: List songs in archive(s) only
- `-s, --songs`: Comma-separated song filter
- `-a, --arr`: Comma-separated arrangement filter
- `-t, --split`: Export each arrangement into its own file
- `-d, --diff`: Difficulty level (default: `255`)
- `-o, --outdir`: Output directory (default: `rocksmith_tabs`)
- `-f, --format`: Output format (`gp5`, `gpx`, `gpif`)
- `-n, --name`: Output filename template (default: `{artist} - {title}`)
- `-x, --xml`: Treat input as XML files instead of archives
- `-r, --recursive`: Scan subdirectories when input is a directory
- `-i, --incremental`: Convert only files added since last run

## Filename Template Fields

Supported placeholders in `--name`:

- `{artist}`
- `{title}`
- `{album}`
- `{year}`
- `{identifier}`

(Unknown fields are left untouched.)

## Known Limitations

- Rhythm reconstruction is heuristic-based because Rocksmith data is timing-centric.
- Some arrangements can fail to parse due to malformed or unusual source data.
- A few legacy package warnings remain (`NU1701` and one advisory warning) and are tracked separately.

## Legal Notice

Generated tabs are intended for personal use only. Rights remain with Ubisoft and the respective artists/composers.

## License

- Project license: see `LICENSE.md` (BSD-2-Clause)
- Third-party attribution and licensing status: see `THIRD_PARTY_NOTICES.md`

## Acknowledgements

- Original RocksmithToTab work by Holger Frydrych
- Community research and tooling around Rocksmith formats
