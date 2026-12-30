using HarmonyLib;
using KMod;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Entry point of the mod.
    /// </summary>
    public sealed class Mod : UserMod2
    {
        /// <summary>
        /// Folder the game loaded this mod from.
        /// </summary>
        internal static string ContentPath { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            ContentPath = path;
            base.OnLoad(harmony); // applies all [HarmonyPatch] classes of this assembly
        }
    }
}
