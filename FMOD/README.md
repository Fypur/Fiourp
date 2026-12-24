# FMOD native libraries

`FmodLoader.cs` loads these by absolute path from the game's output folder, so the file names matter.

| OS | Files in `64/` | Origin in the FMOD SDK |
|---|---|---|
| Windows | `fmod.dll`, `fmodstudio.dll` | unchanged |
| Linux | `libfmod.so.13`, `libfmodstudio.so.13` | `libfmod.so.13.XX` and `libfmodstudio.so.13.XX`, renamed. Copy the real files: do not commit the SDK's symlinks (Windows checkouts turn them into text files). |
| macOS | `libfmod.dylib`, `libfmodstudio.dylib` | `libfmodstudio.dylib` is patched, see below |

There is no 32-bit build: MonoGame doesn't ship 32-bit SDL2/OpenAL for Windows.

## Patching `libfmodstudio.dylib` after an FMOD update

FMOD's `libfmodstudio.dylib` looks for `@rpath/libfmod.dylib`, which .NET doesn't resolve. Point it to the file next to it, then re-sign, because any edit invalidates FMOD's signature and Apple Silicon Macs refuse to load unsigned code:

```sh
install_name_tool -change @rpath/libfmod.dylib @loader_path/libfmod.dylib libfmodstudio.dylib
codesign --force -s - libfmodstudio.dylib
```

On Linux or Windows, `llvm-install-name-tool` and `rcodesign sign` do the same.

The C# wrapper (`fmod.cs`, `fmod_studio.cs`, `fmod_dsp.cs`, `fmod_errors.cs`) comes from the same SDK. Keep `VERSION.dll = "fmod"` and `STUDIO_VERSION.dll = "fmodstudio"` as shipped.
