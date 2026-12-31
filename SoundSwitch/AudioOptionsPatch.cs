using System;
using System.Reflection;
using HarmonyLib;
using PeterHan.PLib.Options;
using UnityEngine;
using UnityEngine.UI;

namespace SoundSwitch
{
    /// <summary>
    /// Adds the mod's options to the game's own audio options, which can also be opened while playing.
    /// Every new row is a copy of the row "Mute when out of focus", so it looks like the others.
    /// If the game changes this screen, only these rows are missing; everything else keeps working.
    /// </summary>
    [HarmonyPatch]
    internal static class AudioOptionsScreen_OnSpawn_Patch
    {
        private const string TemplateField = "muteOnFocusLostToggle";

        internal static MethodBase TargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(AudioOptionsScreen), "OnSpawn");
        }

        internal static bool Prepare()
        {
            bool found = TargetMethod() != null && AccessTools.DeclaredField(typeof(AudioOptionsScreen), TemplateField) != null;
            if (!found)
            {
                Debug.LogWarning("[SoundSwitch] The game's audio options have changed; the options are only in the Mods menu.");
            }

            return found;
        }

        internal static void Postfix(AudioOptionsScreen __instance)
        {
            GameObject lastRow = Traverse.Create(__instance).Field<GameObject>(TemplateField).Value;
            GameObject template = lastRow;
            try
            {
                lastRow = AddRow(template, lastRow, STRINGS.SOUNDSWITCH.OPTIONS.DISABLEHOVER.NAME, STRINGS.SOUNDSWITCH.OPTIONS.DISABLEHOVER.TOOLTIP,
                    s => s.DisableMouseoverSound, (s, on) => s.DisableMouseoverSound = on);
                lastRow = AddRow(template, lastRow, STRINGS.SOUNDSWITCH.OPTIONS.DISABLECLICK.NAME, STRINGS.SOUNDSWITCH.OPTIONS.DISABLECLICK.TOOLTIP,
                    s => s.DisableClickSound, (s, on) => s.DisableClickSound = on);
                AddRow(template, lastRow, STRINGS.SOUNDSWITCH.OPTIONS.REPLACECLICK.NAME, STRINGS.SOUNDSWITCH.OPTIONS.REPLACECLICK.TOOLTIP,
                    s => s.ReplaceClickWithMouseover, (s, on) => s.ReplaceClickWithMouseover = on);
                FitOnScreen((RectTransform)__instance.transform);
            }
            catch (Exception e)
            {
                // The audio options themselves must always open.
                Debug.LogWarning("[SoundSwitch] Could not add the options to the audio options: " + e);
            }
        }

        /// <summary>
        /// The new rows make the window taller. On small screens, or with a large UI scale, its title bar would leave
        /// the screen: then the window is centred with its title bar and, only if that is not enough, made smaller.
        /// </summary>
        private static void FitOnScreen(RectTransform window)
        {
            const float Margin = 4f;
            LayoutRebuilder.ForceRebuildLayoutImmediate(window);
            float screen = ((RectTransform)window.GetComponentInParent<Canvas>().rootCanvas.transform).rect.height;
            Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(window);
            if (bounds.max.y + Margin <= screen / 2f && bounds.min.y - Margin >= -screen / 2f)
            {
                return;
            }

            float scale = Mathf.Min(1f, (screen - 2f * Margin) / bounds.size.y);
            window.localScale = new Vector3(scale, scale, 1f);
            window.anchoredPosition = new Vector2(window.anchoredPosition.x, -bounds.center.y * scale);
        }

        private static GameObject AddRow(GameObject template, GameObject after, string label, string tooltip,
            Func<SoundSwitchConfig, bool> get, Action<SoundSwitchConfig, bool> set)
        {
            GameObject row = Util.KInstantiateUI(template, template.transform.parent.gameObject, true);
            try
            {
                row.name = "SoundSwitchOption";
                row.transform.SetSiblingIndex(after.transform.GetSiblingIndex() + 1);

                HierarchyReferences parts = row.GetComponent<HierarchyReferences>();
                GameObject checkMark = parts.GetReference("CheckMark").gameObject;
                GameObject button = parts.GetReference("Button").gameObject;
                LocText text = parts.GetReference<LocText>("Label");
                text.SetText(label);
                text.textWrappingMode = TMPro.TextWrappingModes.NoWrap; // the label is narrow, but there is room beside it
                button.GetComponent<ToolTip>().SetSimpleTooltip(tooltip);
                checkMark.SetActive(get(SoundSwitchMod.Settings));
                button.GetComponent<KButton>().onClick += delegate
                {
                    SoundSwitchConfig settings = SoundSwitchMod.Settings;
                    set(settings, !get(settings));
                    POptions.WriteSettings(settings); // the same file as the options in the Mods menu
                    checkMark.SetActive(get(settings));
                };
                return row;
            }
            catch
            {
                UnityEngine.Object.Destroy(row); // no half-finished row
                throw;
            }
        }
    }
}
