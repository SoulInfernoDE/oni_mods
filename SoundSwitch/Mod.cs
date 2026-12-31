using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace SoundSwitch
{
    /// <summary>
    /// Entry point of the mod.
    /// </summary>
    public sealed class SoundSwitchMod : UserMod2
    {
        /// <summary>
        /// The options in effect. Never null, so the patches can rely on it.
        /// </summary>
        internal static SoundSwitchConfig Settings { get; set; } = new SoundSwitchConfig();

        /// <summary>
        /// Folder the game loaded this mod from.
        /// </summary>
        internal static string ContentPath { get; private set; }

        public override void OnLoad(Harmony harmony)
        {
            ContentPath = path;
            base.OnLoad(harmony); // applies all [HarmonyPatch] classes of this assembly

            PUtil.InitLibrary(true); // also logs the mod's name and version
            new POptions().RegisterOptions(this, typeof(SoundSwitchConfig));

            // Null if the file is missing or damaged; the defaults stay in effect then.
            Settings = POptions.ReadSettings<SoundSwitchConfig>() ?? Settings;
        }
    }
}
