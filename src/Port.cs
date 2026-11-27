using System.Collections.Generic;
using MateriaLib;
using MelonLoader;

namespace CGNiksCustomMaterialVariants
{
    internal static class Port
    {
        internal const string Version = "1.0.0";

        internal const string Release = "v7";

        static readonly List<uint> added = new List<uint>();

        static MelonLogger.Instance log;

        internal static bool Init(MelonLogger.Instance logger)
        {
            log = logger;
            log.Msg(Plat.Build + " build of CGNik's CGNiksCustomMaterialVariants " + Release + ", player side only: the server picks each item's material");
            MateriaLib.Main.PostSetupIngots += Check;
            return true;
        }

        internal static void Added(uint hash)
        {
            added.Add(hash);
        }

        static void Check()
        {
            int found = 0;
            foreach (uint hash in added)
            {
                PhysicalMaterial material = Plat.Find(hash);
                if (material == null)
                {
                    log.Error("material " + hash + " is not in the game's material list");
                    continue;
                }
                found++;
                log.Msg("material " + hash + " " + material.name + ": " + Plat.Look(material));
            }
            log.Msg(found + " of " + added.Count + " materials are in the game's list");
        }
    }
}
