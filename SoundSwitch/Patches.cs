using System;
using HarmonyLib;
using UnityEngine;

namespace SoundSwitch
{
    // Harmony matches these names, so they must stay the same as in the game: the parameters
    // playAudio, skipSound and new_selected, and after ___ the fields previousSelection and
    // playedSoundThisFrame. Checked against build 766861.

    /// <summary>
    /// Sound when the pointer moves over an object.
    /// </summary>
    [HarmonyPatch(typeof(KSelectable), nameof(KSelectable.Hover))]
    internal static class KSelectable_Hover_Patch
    {
        internal static void Prefix(ref bool playAudio)
        {
            if (SoundSwitchMod.Settings.DisableMouseoverSound)
            {
                playAudio = false;
            }
        }
    }

    /// <summary>
    /// Sound when an object is selected.
    /// </summary>
    [HarmonyPatch(typeof(SelectTool), nameof(SelectTool.Select), typeof(KSelectable), typeof(bool))]
    internal static class SelectTool_Select_Patch
    {
        private const string HoverSound = "object_mouseover";

        /// <param name="skipSound">Set to true to suppress the game's own click sound.</param>
        /// <param name="__state">Whether this suppresses a sound the game would have played.</param>
        internal static void Prefix(SelectTool __instance, KSelectable new_selected, KSelectable ___previousSelection,
            ref bool skipSound, out bool __state)
        {
            __state = false;
            SoundSwitchConfig settings = SoundSwitchMod.Settings;
            if (skipSound || (!settings.DisableClickSound && !settings.ReplaceClickWithMouseover))
            {
                return;
            }

            skipSound = true;

            // The game is silent if the selection stays the same or no info card is shown.
            SelectToolHoverTextCard card = __instance.GetComponent<SelectToolHoverTextCard>();
            __state = new_selected != ___previousSelection && card != null && card.recentNumberOfDisplayedSelectables != 0;
        }

        internal static void Postfix(SelectTool __instance, KSelectable new_selected, ref bool ___playedSoundThisFrame,
            bool __state)
        {
            // The game does not select objects on other asteroids, and is silent then, too.
            if (!__state || new_selected == null || __instance.selected != new_selected)
            {
                return;
            }

            // Selecting resets the hovered object. Without this, the game would play the hover
            // sound for the same object right after the click.
            ___playedSoundThisFrame = true;

            if (SoundSwitchMod.Settings.DisableClickSound)
            {
                return;
            }

            try
            {
                string sound = GlobalAssets.GetSound(HoverSound, false);
                if (!string.IsNullOrEmpty(sound))
                {
                    KFMOD.PlayOneShot(sound, Vector3.zero, 1f);
                }
            }
            catch (Exception e)
            {
                // A missing sound must not break selecting objects.
                Debug.LogWarning("[SoundSwitch] Could not play the hover sound: " + e);
            }
        }
    }

    /// <summary>
    /// Loads the mod's texts as soon as the game knows its language.
    /// </summary>
    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    internal static class Localization_Initialize_Patch
    {
        internal static void Postfix()
        {
            ModLocalization.Load();
        }
    }
}
