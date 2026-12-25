using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Fiourp
{
    /// <summary>
    /// Loads the FMOD native libraries from an absolute path next to the game's executable,
    /// instead of letting each OS search for them (which depends on the working directory,
    /// symlinks and platform naming rules).
    ///
    /// The files in FMOD/64 are named after what the libraries themselves expect:
    /// - Linux: libfmodstudio.so.13 needs "libfmod.so.13" (its SONAME), looked up next to itself.
    /// - macOS: libfmodstudio.dylib needs "@loader_path/libfmod.dylib", i.e. next to itself.
    /// - Windows: fmodstudio.dll needs "fmod.dll", found in the folder it was loaded from.
    /// </summary>
    internal static class FmodLoader
    {
        private static bool registered;

        public static void Register()
        {
            if (registered)
                return;

            NativeLibrary.SetDllImportResolver(typeof(FmodLoader).Assembly, Resolve);
            registered = true;
        }

        private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
        {
            if (libraryName == FMOD.VERSION.dll)
                return Load("fmod");

            if (libraryName == FMOD.Studio.STUDIO_VERSION.dll)
            {
                // fmodstudio depends on fmod: load it first so the OS reuses it.
                Load("fmod");
                return Load("fmodstudio");
            }

            return IntPtr.Zero; // Not FMOD: use the default .NET resolution.
        }

        private static IntPtr Load(string name)
        {
            string path = GetPath(name);

            if (!File.Exists(path))
                throw new DllNotFoundException($"FMOD library not found at \"{path}\". Check that the FMOD folder was copied next to the game.");

            return NativeLibrary.Load(path);
        }

        private static string GetPath(string name)
        {
            // The macOS libraries are universal (Intel and Apple Silicon), the others are x64 only.
            string folder = Path.Combine(AppContext.BaseDirectory, "FMOD", "64");

            if (OperatingSystem.IsWindows())
                return Path.Combine(folder, name + ".dll");

            if (OperatingSystem.IsMacOS())
                return Path.Combine(folder, "lib" + name + ".dylib");

            if (OperatingSystem.IsLinux())
                return Path.Combine(folder, "lib" + name + ".so.13");

            throw new PlatformNotSupportedException("FMOD is only set up for Windows, macOS and Linux.");
        }
    }
}
