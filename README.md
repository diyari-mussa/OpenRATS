# OpenRATS — Educational RAT Source Archive

An open-source archive of Remote Access Trojan (RAT) source code, reconstructed from shipped binaries for **education and research**.

## Purpose

This repository exists to teach how real-world RATs are written:

- **How they connect** — TCP-based command-and-control (C2) channels
- **How they hide** — obfuscation, packing, and anti-analysis tricks
- **How they spread** — builders that patch legitimate apps into trojanized installers
- **How they steal** — file managers, keyloggers, screen capture, SMS/call access

Every tool here was reverse-engineered from a real shipped binary using [REA](https://github.com/morluto/rea) and reconstructed into **compilable source code**, so students can read, build, and study it. Each RAT lives in its own folder with its own README.

> [!IMPORTANT]
> This project is for **education and research only**. Do not use these tools to harm anyone or any system. Compile and run only in isolated VMs.

## Current tools

| Tool | Family | Language | Folder |
|------|--------|----------|--------|
| CraxsRat v7.1 (Cobra mod) | Android RAT (Windows server) | VB.NET → C# | [`Cobra/`](Cobra/) |
| BTMob v4.6.1 | Android RAT (WebSocket control panel) | VB.NET → C# | [`BtMob/`](BtMob/) |
| CraxsRat v7.6 | Android RAT (Windows server), NETShield-virtualized | VB.NET → C# | [`CraxsRat76/`](CraxsRat76/) |

## Repository layout

- `Cobra/` — full decompiled & fixed-up C# source of the CraxsRat "Cobra" mod server, builds with `dotnet build`
- `Cobra/libs/` — third-party dependencies the original shipped with (UI, charts, audio, GeoIP, JSON)
- `Cobra/res/` — runtime resources (extract from the original package): fonts, flags, icons, APK-patching toolchain
- `BtMob/` — full decompiled & fixed-up C# source of the BTMob Android-RAT control panel, builds with `dotnet build`
- `BtMob/libs/` — the 13 dependencies the original shipped with (WebSocket4Net, Newtonsoft.Json, WebView2, custom UI)
- `CraxsRat76/` — CraxsRat v7.6 server source; compiles cleanly, method bodies are NETShield-virtualized (see its README)
- `_Analysis/` — quarantined original binaries and static-analysis evidence (not part of any build)

## Method

Each tool is reconstructed the same way:

1. **Static analysis** with REA (`inspect_managed_artifact`, PDB string extraction) to identify the artifact, its original project layout, and its features
2. **Decompilation** with ILSpy (`ilspycmd -p`) into a compilable `.csproj` project
3. **Fix-ups** for VB.NET → C# decompiler artifacts so the project builds cleanly
4. **Documentation** of the C2 protocol, builder pipeline, and notable tricks

## Legal

These are reconstructions of third-party binaries kept for interoperability, education, and security research. All rights to the original works belong to their authors.

## The startup `Failed: … VeryReal.Framework.dll` message box

Shown once at launch, before the language selector, and **not fatal** — the app continues
into the language bar either way. Root cause, established by inspecting both PE files:

| Binary | PE | CorFlags | Runtime bitness |
|---|---|---|---|
| `CraxsRat v7.6 Cracked.exe` (original) | PE32 / i386 | `0x00000001` ILONLY | **64-bit** |
| `bin/Debug/net48/CraxsRat.exe` (rebuild) | PE32 / i386 | `0x00000001` ILONLY | **64-bit** |

The bitness is *identical*, and `VeryReal.Framework.dll` (a.k.a. `DrakeUl.Framework`, the
vendor's anti-tamper/plugin package) is a **32-bit-only** assembly. A 64-bit process can
therefore never load it, so the box is **inherited original behaviour, not a defect
introduced by the reconstruction**. Both ways of arranging the folder produce exactly one
benign box and then a working app:

* file absent → `Could not find file '…\VeryReal.Framework.dll'` (FileNotFoundException)
* file copied in → `An attempt was made to load a program with an incorrect format`
  (BadImageFormatException) — strictly worse, so **do not copy that DLL**.

The message is emitted from inside the virtualised/interpreted code (the string literal is
encrypted in the payload, which is why it does not appear in any `.cs` file), so it cannot
be edited out of the source. Suppressing it would require detouring `MessageBoxW` or
patching the shipped `craxs.dll`, both of which are out of scope for a clean open-source
build. Correct handling: expect one `OK` click, or ship a 64-bit shim with the same simple
name if a silent start is required.

## Reconstructed VM status (`Craxs_Rat.VM/`)

`Bootstrap()` now runs `Craxs_Rat.VM/` first and only falls back to `craxs.dll` if that
throws (`CRAXS_VM=shipped` forces the old path). Five defects blocked this, all of the same
kind — the decompiled copies are prefixed with `_`, and four lookups bypassed the helper
that accepts both spellings, so they silently returned `null`:

| Site | Bug | Fix |
|---|---|---|
| `Bootstrap` | dereferenced the absent `594D2B27::3A000B78` hook field (a delegate type has no statics) | null-safe wiring; the field is only needed by the shipped runtime |
| `Bootstrap` | invoked the NETShield JIT hook, which has nothing to patch once bodies are real IL | skipped on the reconstructed path |
| `RemapBodyTable` | `GetField("29576F1C")` missed `_29576F1C` → NRE | routed through `FindField` |
| `ResolveBodies` | `GetType("44054A6D")` etc. missed `_44054A6D` → all member pre-resolution skipped | routed through `FindType` |
| `ResolveBodies` | `GetMethod("06576F31")` missed `_06576F31` → token decoder never bound | routed through `FindMethod` |

With those fixed the reconstructed runtime reaches the same state as the shipped protector
binary, which is the evidence that it is a faithful replacement: `remap: resolved 5078/5102`,
`resolve: members 48161/48445, signatures 5051/5102, returns 5073/5102`, and the probes
return the same values through both (`<null>`, `True`, and the same GeoIP NRE).

Remaining known failure on both paths: an interpreted body builds `new Regex(pattern)` with a
null pattern (logged as `port FAIL … Parameter name: pattern`), i.e. an expected setting is
missing rather than a VM defect. Diagnostic probes are now opt-in via `CRAXS_PROBE=1` because
they run before the UI exists.

## Vendor binaries are not tracked

`libs/craxs.dll` (the NETShield protector) and `NetShieldPayload/Runtime64.dll` (the vendor
native runtime) are **deliberately not in the repository**: the whole point of the
reconstruction is that neither is needed. Both paths are now optional and degrade cleanly.

* The `.csproj` embeds `Runtime64.dll` only `Condition="Exists(...)"`.
* `Initialise()` logs `Runtime64 payload absent (optional)` and continues instead of throwing.
* `InitRTCore()` returns `false` instead of letting `DllNotFoundException` escape `Execute()`,
  and `Execute()` falls through to bootstrap on an explicit `false` rather than on an
  exception (the old control flow depended on that throw, so the payload had to be missing
  from disk on first call).
* `Bootstrap()` only reaches for `craxs.dll` when the reconstructed VM throws, so a checkout
  without it starts on `Craxs_Rat.VM/` alone.

Verified with both files removed: the build is clean and the bootstrap completes on the
reconstructed VM (`resolve: members 48161/48445, signatures 5051/5102`).

To use the fallback or the native runtime locally, drop the two files back in — both are
listed in `.gitignore`, so they never re-enter version control.
