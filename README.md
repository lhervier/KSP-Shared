# KSP-Shared

A library of shared components and utilities used across several Kerbal Space Program (KSP) mods.

The code is intentionally coupled to the KSP assemblies (`Assembly-CSharp`, `Assembly-CSharp-firstpass`) and Unity: it is meant to be consumed **from inside a KSP mod**, not as a general-purpose library.

## Contents

- `Src/shared/ugui/` — uGUI interface components (builders + controllers): buttons, checkboxes, popups, along with the associated styles (palettes) and sprite/texture helpers.

All code lives in the `com.github.lhervier.ksp.shared.*` namespace.

## How this repository is consumed

This repository is designed to be added as a git **submodule** inside a mod, then **compiled directly from sources** so the consuming mod produces a **single DLL**. The mod's `.csproj` imports `tools/KSPShared.targets` at its end:

```xml
<Import Project="KSP-Shared\tools\KSPShared.targets" />
```

It brings the sources of `Src/`, the KSP and Unity assemblies they need (from `$(KSP_DATA_DIR)\Managed`, which the
shared build passes) and `Loc.Prefix` (see Localization below). The mod lists only the references its own code
needs on top of these. The `.csproj` below, which imports the same file, is for standalone development (editing,
IntelliSense, build validation), not to produce a DLL referenced by the mod.

## Localization

A mod's texts live in flat files, `key = value`, one per language: `Localization/en-us.properties` and
`fr-fr.properties` here for the keys every mod shares, the mod's own beside its payload. At build time,
`tools/gen-localization.ps1` (or `.sh`) merges them and writes the `Localization/<lang>.cfg` KSP reads, every key
prefixed with `#LOC_<AssemblyName>_`. KSP loads `en-us` first, then the player's language over it: a key missing from
a language shows in English.

- **In code**, `ModLocalization.GetString("key", args...)` adds the prefix and formats the text.
- **In an attribute**, which takes constants only, `Loc.Prefix + "key"`. `Loc` is generated into the mod's own DLL
  by `tools/Localization.targets`, which `tools/KSPShared.targets` imports:

  ```csharp
  [KSPField(guiActive = true, guiName = Loc.Prefix + "passLength", guiUnits = "m")]
  [UI_Toggle(enabledText = Loc.Prefix + "on", disabledText = Loc.Prefix + "off")]
  ```

  The game localizes such labels itself: the `guiName` of fields, events and actions, `guiUnits`, and the texts of a
  `UI_Toggle`. A part's `.cfg` names its keys in full (`title = #LOC_<AssemblyName>_key`).

## Standalone build

Building requires the KSP DLLs. Set the `KSPDIR` environment variable to your KSP installation, then run the script for your OS.

### Windows

```bat
set "KSPDIR=C:\Program Files (x86)\Steam\steamapps\common\Kerbal Space Program"
build.bat
```

### Linux

```bash
export KSPDIR="$HOME/.steam/steam/steamapps/common/Kerbal Space Program"
./build.sh
```

The scripts auto-detect the `KSP_x64_Data` (Windows) or `KSP_Data` (Linux) layout, derive `KSP_DATA_DIR` from it, then run `dotnet build`.
