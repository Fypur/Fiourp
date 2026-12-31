#if DEBUG
using System;
using System.Reflection.Metadata;

[assembly: MetadataUpdateHandler(typeof(Fiourp.UIHotReload))]

namespace Fiourp
{
    public static class UIHotReload
    {
        private static volatile bool codeReloaded;

        //Called by dotnet watch when code is saved, on another thread
        public static void UpdateApplication(Type[] updatedTypes)
            => codeReloaded = true;

        public static void Update()
        {
            if (!codeReloaded)
                return;

            codeReloaded = false;
            UI.RebuildMenus();
        }
    }
}
#endif
