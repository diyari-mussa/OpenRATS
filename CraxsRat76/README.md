# CraxsRat v7.6 (Educational Reconstruction)

Reconstructed source of **CraxsRat v7.6** — a widely deployed Android RAT. The Windows server/builder was recovered from the shipped `CraxsRat v7.6 Cracked.exe` and rebuilt into a compilable C# project.

- **Original binary**: `CraxsRat v7.6 Cracked.exe` (78,162,432 bytes, SHA-256 `ed2ca5b412fc74573248c7f2c5eb29f48161a11f9629c4ada6c3a53b946f81b9`)
- **Original format**: .NET Framework 4.8 PE (VB.NET), x86, AnyCPU IL
- **Original assembly identity**: `CraxsRat, Version=7.6.0.0`, module `CraxsRat.exe`
- **Protection**: **NETShield Protector** code virtualization (see below)

> [!IMPORTANT]
> For **education and research only**. The compiled output is itself a functional RAT server; run it in an isolated VM.

> [!NOTE]
> **Build status**: compiles cleanly (`0 errors`) into a full ~100 MB `CraxsRat.exe`, and **it runs**: the main window comes up titled `Craxs Rat`. The protected stubs are rewritten at IL level so ordinary calls dispatch into the VM (5275 methods), 5078/5102 bodies map, and 48161/48445 member tokens resolve. It is not yet stable — two virtualized methods (`CraxsRatMain_Load` and a child control's `.ctor`) still fail on a payload lookup, after which the process exits. See [Stub linking](#stub-linking-the-jit-hook-replacement).

### Build

```powershell
cd OpenRATS\CraxsRat76
dotnet build "CraxsRat v7.6 Cracked.csproj"
dotnet tools/StubLinker/bin/Release/net9.0/StubLinker.dll bin/Debug/net48/CraxsRat.exe
```

Runtime dependencies not in this tree: `NAudio.dll`, `WinMM.Net.dll`, `World.xml`,
`Settings.ini` and `res/`. Point `CRAXS_DIST` at the unpacked distribution and
`tools/link.sh` copies them.

Do **not** copy `VeryReal.Framework.dll` or `AntiBypass.dll`. Both are 32-bit-only
(`32BITREQUIRED`), so a 64-bit process refuses them with *An attempt was made to load
a program with an incorrect format* (*BadImageFormatException*). This build must stay
64-bit because the VM's native payload is `Runtime64.dll`, and the protector's 32-bit
counterpart `Runtime.dll` is not in the payload set. The code that reaches for those
two assemblies fails harmlessly when they are absent.

The second step is **required** — the assembly as compiled still contains the `禁` stubs. `StubLinker --scan` lists any that remain.

## What it is

CraxsRat is a two-part Android RAT:

1. **Windows server ("Craxs Rat")** — a WinForms app. The operator picks a victim APK (or the built-in stub), sets C2 address/ports and spy permissions, and the tool **rebuilds a trojanized APK** via apktool/ApkEditor, renames its smali packages/resources, signs it with an embedded key pair, and emits the installer.
2. **Android client** — the patched APK calls back over TCP and obeys commands: file manager, SMS/calls/contacts, camera, microphone, screen capture, keylogger, GPS, shell, notifications, clipboard, app management.

Like the Cobra mod in this repo, the malware is the *output* of the builder, not the server itself. Unlike Cobra, **every build is different**: the stub renames its own smali packages and ~450 junk string resources per build.

## Build

Requirements: .NET SDK 9 (with the .NET Framework 4.8 targeting pack) on Windows.

```powershell
cd OpenRATS\CraxsRat76
dotnet build "CraxsRat v7.6 Cracked.csproj"
```

Output: `bin\Debug\net48\CraxsRat.exe`. The APK-patching resources (`res\`) ship separately — copy the `res\` folder from the original distribution next to the exe. Java is required only when building an APK.

## Source layout (mirrors the original VB.NET project)

| Area | Role |
|------|------|
| `Craxs_Rat/sockets/` | TCP C2: `Accept` (listener), `Client`, `Data` (message dispatch) |
| `Craxs_Rat/Build.cs` | The APK builder pipeline |
| `Craxs_Rat/Jector.cs`, `Faker.cs`, `Drooper.cs` | Smali injection, fake-app packaging, dropper |
| `Craxs_Rat/*.cs` | One form per feature: `FileManager`, `SMSManager`, `CameraManager`, `Keylogger`, `ScreenShoter`, `ShellTerminal`, ... |
| `Craxs_Rat/WinMM/` | `WinMM.Net` audio wrapper, compiled from source |
| `Craxs_Rat.VM/` | decompiled reference copy of the `craxs` runtime: `024A1B1A` proxy, `2A45355C` dispatcher, `07416746` body table. Not executed at runtime — see [The VM](#the-vm) |
| `NETShieldRT.cs` | NETShield runtime host (see below) |
| `NetShieldPayload/` | the virtual machine (`Runtime64.dll`), its body table and key blob, embedded |
| `KeyAuth/`, `KeyAuthGUI/`, `In4Loader/` | Licensing and loader plumbing |

## Reverse-engineering notes

The interesting part of this build is how much of it is *not* ordinary IL.

### Every method body is a stub

11,367 of 12,549 method bodies (91%) are the same 11 bytes:

```
IL_0000: ldstr "禁"
IL_0005: newobj Exception::.ctor(string)
IL_000a: throw
```

The real code lives in a NETShield virtual machine, so plain ILSpy output is unusable.

### Two-stage host

- `NETShieldRT.cs` — carries the embedded `Runtime64.dll` (9,810,763 bytes), writes it to `%TEMP%\DN0000000066B686F0\`, `LoadLibrary`s it and calls the `VMRuntime` export.
- `BlindaggioCodiceer.cs` — a 37,734-line table of opaque string-blob fields (single-letter names are the ILSpy artifact of the class being stripped).

### The bootstrap is a `calli` chain

The protected `.cctor`s do not call a normal method. They do:

```
ldsfld   craxs::594D2B27::3A000B78
ldnull
ldtoken  <their own .cctor>
ldftn    craxs::594D2B27::Invoke(object[], RuntimeMethodHandle)
calli    instance object(object[], RuntimeMethodHandle)
```

So `craxs.dll` must be loaded and `3A000B78` wired before *any* body runs — otherwise each body throws. `NETShieldRT.Bootstrap()` reproduces `594D2B27::.cctor`:

1. `024A1B1A::20652A4E(Version)` — installs the JIT hook
2. `594D2B27::3A000B78 = new 594D2B27(2A45355C::4256135E, ldftn 2A45355C::19623423)`

### The VM

`Runtime64.dll` (x86-64, one export `VMRuntime`) is **Themida-packed**. The disk copy is unexpanded (`.boot` has no raw data), so it cannot be loaded from disk as-is; the NETShield host lets Themida unpack it in memory. A memory dump yields a normal PE with the `.themida` layer removed, which is what makes the VM analysable at all.

The VM table itself is in `craxs.dll` `07416746`: a 4,286,637-entry `uint[]`, de-mixed at construction time with a 16-word permutation plus a PRNG seeded from `1869898542` modulo `339722377`. Handlers are native `StdCall` thunks dispatched through a 136-byte `MethodDesc`-shaped struct (`_4A2F7739`), which is why bodies must be *interpreted* rather than decompiled.

> [!IMPORTANT]
> The runtime VM is **not** the code in `Craxs_Rat.VM/`. `NETShieldRT.Bootstrap()` resolves `594D2B27`, `2A45355C`, `024A1B1A`, `6E22325E`, `291E6304` and `07416746` out of the shipped `craxs.dll` and only falls back to `Assembly.LoadFrom` for that file. The `Craxs_Rat.VM/` tree is a decompiled *reference copy*: editing it changes nothing at runtime. Any behavioural fix has to interpose on `craxs.dll` (reflection / Harmony) or the bootstrap has to be repointed at the compiled-in copies.

### Stages that had to be fixed

Each one is only visible after the previous one is resolved:

1. **Runtime load** — embed `Runtime64.dll`, unpack it through Themida, `LoadLibrary`, call `VMRuntime`.
2. **String table** — the dispatcher NRE'd inside `5E09453B` until `6E22325E::20652A4E()` (the string decryptor) had run.
3. **Anti-tamper** — the dispatcher then refused with *"Anti Dump not running!"*; `291E6304::20652A4E()` walks the PE headers off the module `HINSTANCE` and arms the flag.
4. **Payload blobs** — `NetShieldPayload/vmtable.bin` and `vmkey.bin` did not match the shipped `FieldRVA` data at byte 0, so a local decoder could never inflate them (`OverflowException` on the LZMA size field). They are re-extracted from `craxs.dll`: `07416746::2857122B` (17,146,548 B) and `6E22325E::46190461` (128 B).
5. **Body table keys** — see below.

### Token identity (the remaining work)

`07416746` builds `29576F1C` by calling `2A45355C.6D437619.ResolveMethod(token)` for each of the 5102 rows. Those tokens are `MethodDef` rows of the **original** image. Recompiling relaid out the metadata tables, so every token resolves to an unrelated method — the dictionary never contains the method that is actually being called, and the dispatcher throws `KeyNotFoundException`. Measured drift: **0 of 5102** tokens address the same method in both images (original 13,351 `MethodDef` rows vs 16,022 in the rebuild).

`NETShieldRT.RemapBodyTable()` fixes this layer. It cannot undo the drift, so it re-keys the table by *identity* instead: declaring type, method name, generic arity, static-ness, parameter list and return type, with the decompiler's leading-underscore renames and reflection's `_003C`-style escapes normalised away. Bodies are carried across in table insertion order. `NetShieldPayload/vmmap.bin` is the row-ordered identity list, generated by matching the original image's `MethodDef` table against the recompiled one:

```
remap: resolved 5078/5102, unresolved 24
```

The 24 misses are all VB.NET anonymous-delegate bodies (`_Lambda$__R878-1`, …): C# renames those to `<Enclosing>b__N_M`, so no name-stable counterpart exists. `GetCountryName.GetCountryName` → `Lookup` is the one non-lambda rename and is aliased explicitly.

### Member and type tokens

Body lookup was only the first consumer of the original numbering. The payload also names every method, field and type it calls by the original image's token, through two lazy resolvers in `craxs.dll`:

- `44054A6D::3848142E()` — `Module.ResolveMember(token)`, cached in `6F133B67`
- `6E503F61::7259724D()` / `4D3C6D25()` — `Module.ResolveType(token)` for the local-variable signature and the return type, cached in `194B2A66` / `1A5E734F`

Because both cache their answer, the caches can simply be pre-populated — no patching, and the original resolve never runs. `NETShieldRT.ResolveBodies()` walks `07416746`'s 48,445-entry `30426647` table and every body's `6E503F61`, recomputes each token with `7563060A::06576F31(int, double)` (the token is stored obfuscated as an `int`/`double` pair, *not* as the dictionary key), and resolves it by identity through `NetShieldPayload/vmmembers.bin`. That blob is every resolvable row of the original image — 77,319 entries across `TypeDef`, `TypeRef`, `MethodDef`, `MemberRef`, `Field`, `Property` and `Event` — carrying the same normalised identity grammar as `vmmap.bin`.

```
resolve: members 44891/48445, signatures 5051/5102, returns 5073/5102
```

The 3,554 member and 51 signature misses are `TypeSpec` (0x1B) rows — constructed generics such as `ThreadSafeObjectProvider\`1<MyComputer>` and array `.ctor`s — plus `MethodSpec` (0x2B) rows. Those need the signature-decoding side of the map, which is not written yet.

With this in place the probe runs the interpreter for real and the failure changes character: it is no longer a token error but a `throw` executed inside the interpreted body (`326C4473::63254F48` is the throw helper, and it receives a null operand).

### Stub linking (the JIT hook replacement)

`024A1B1A::20652A4E(Version)` installs the JIT hook that, in the shipped image,
swaps each stubbed body for a dispatch into the VM. On the rebuilt module that
hook never takes effect, so the `禁` bodies executed and every virtualized entry
point threw. `tools/StubLinker` removes the dependency on it by rewriting the
bodies directly:

```csharp
object[] args = new object[] { /* this, then the declared parameters */ };
return (T)NETShieldRT.Dispatch(args, RuntimeMethodHandle);   // pop if void
```

`NETShieldRT.Dispatch` is a thin bridge onto `2A45355C::19623423`, bound during
`Bootstrap`. 5275 methods rewritten; 5 generic methods are left alone.

Three details were load-bearing and each only showed up by running it:

- the interpreter expects the **instance in the first argument slot**; without
  it every constructor NRE'd on its first field access;
- the marker is the **tail** of the body — constructors keep their `base..ctor()`
  call in front of it, so a whole-body match silently missed 139 of them;
- the decompiler emitted VB properties as C# auto-properties and **dropped the
  underlying fields** the payload still addresses (`internal virtual NotifyIcon
  notfi { get; set; }` where the original had a plain field of that name). C#
  forbids the two sharing a name, IL does not, so `StubLinker --add-fields`
  restores 1642 of them into the compiled assembly from `%TEMP%mmiss.txt`.

With those in place the window comes up and the payload executes for real:

```
port ok=True                     # Codes.IsValidPackageName through a normal call
form constructed                 # new CraxsRatMain() runs VM code
title=[Craxs Rat]
```

Still open: 284 member identities cannot be resolved (89 of them generic state
machine builders and `TypeSpec` rows), which leaves `CraxsRatMain_Load` and one
child constructor failing with `KeyNotFoundException` after the form is built,
and the process then exits. That is where work resumes.

### Earlier note: stubs still execute (the gate)

Token work alone cannot bring the window up, because the stubs are what actually run. `CraxsRatMain::.ctor` is literally:

```csharp
[MethodImpl(MethodImplOptions.NoInlining)]
public CraxsRatMain()
{
    throw new Exception("禁");
}
```

and the startup log shows exactly that body executing, with no interpreter frames above it:

```
MAIN: System.Exception: 禁
   at Craxs_Rat.CraxsRatMain..ctor() in Craxs_Rat\CraxsRatMain.cs:line 4339
```

In the original, `024A1B1A::20652A4E(Version)` installs a JIT hook that replaces these stub bodies with a dispatch into the VM, so the 禁 body is never executed. In the rebuild the hook does not take effect on `CraxsRat.exe`'s methods: the explicit dispatch (`594D2B27` → `2A45355C::19623423`) reaches the interpreter — the probe proves that path works — but a plain call to a virtualized method still executes its stub. Every virtualized entry point therefore throws before the VM is ever consulted, which is why the main window cannot construct even with bodies and tokens mapped.

That hook is now the load-bearing unknown, ahead of the remaining `TypeSpec`/`MethodSpec` rows. Either the native hook has to be made to recognise the rebuilt module, or the dispatch has to be lifted out of the hook — e.g. rewriting each stub body to call `2A45355C::19623423` directly at IL level, which removes the dependency on the JIT hook entirely and is probably the shorter path.

## Resources

The 69 WinForms `.resources` blobs were recovered from the 65 MB `ManifestResource` section and converted to `.resx`. Reflection returns zero-length streams for them because NETShield relocated the resource directory, so they were split on their `BEEFCACE` headers and read with `System.Resources.ResourceReader`; blob order matches metadata row order, which was verified by matching control keys against the decompiled sources (`CraxsRatMain` = 52 keys, `Applications` = `OpenToolStripMenuItem`, ...).

## Fix-ups applied

Decompiler and packaging artifacts corrected to make the project build:

1. Duplicate identifiers — `NETShieldRT` collapsed five distinct fields to `a`, and `BlindaggioCodiceer` had 16 repeated field names
2. `ResizeableControl.mControl`, `alertform.pictureBox2`: removed illegal `private virtual`
3. `GetCountryName.GetCountryName()` renamed to `Lookup()` (C# forbids member name == type name)
4. `HarmonyLib/AccessTools`: property initializers on non-auto properties converted to auto-properties
5. `MonoMod` `NativeDetourData` made public; Cecil debug-info ctors chained to their new base ctor
6. `PrivateImplementationDetails` `__StaticArrayInitTypeSize_*` structs made public
7. `InitializeArray` replaced with an embedded-resource read (ILSpy dropped the `FieldRVA` data)
8. `WinMM.Net` compiled from source — referencing the shipped DLL fails with *"contains a virus"* because Defender locks it
9. Mono.Cecil / MonoMod / KeyAuth sources excluded from compilation and referenced as binaries (0Harmony included)
10. `StartupObject` pinned to `Craxs_Rat.My.MyApplication`
11. The `craxs` runtime types moved from a binary reference into `Craxs_Rat.VM/` — the VM must own the tokens it resolves
12. VM fix-ups: `LdMemberToken` sites rebound to real handles, `catch (object)` → `catch (Exception)`, redundant `base.Finalize()` calls removed, missupplied `_356F742E` argument order, `object[]` pattern on a `byte[]`
13. `NetShieldPayload/vmtable.bin` and `vmkey.bin` re-extracted from the shipped `craxs.dll` `FieldRVA` blobs — the embedded copies were wrong from byte 0, so the table could never be inflated
14. `NETShieldRT.RemapBodyTable()` re-keys the body table by method identity, because the payload stores the original image's `MethodDef` tokens and recompilation relaid out the table (5078/5102 resolved)
15. `PadTypes.cs` — 1,060 dummy types of 8 methods each, so that every one of the original `MethodDef` tokens is still *valid* when `craxs.dll` builds the body table; without the padding `ResolveMethod` throws before the remap can run. The remap makes the *contents* correct, not the numbering
16. `NETShieldRT.ResolveBodies()` pre-populates the `44054A6D` / `6E503F61` resolve caches from `NetShieldPayload/vmmembers.bin` (77,319 identity rows), so the payload's member and type tokens resolve against the recompiled assembly instead of throwing

## Runtime requirements

- .NET Framework 4.8
- Java (APK building only)
- `res\` next to the exe

## Credit

Original tool by EVLF (Craxs Rat v7); this build is the `@ac3ss0r` crack. Reconstruction method shared with the other tools in this repository.
