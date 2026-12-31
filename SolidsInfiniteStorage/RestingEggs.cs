using HarmonyLib;
using Klei.AI;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Eggs rest in the basin and in a transport container, as they do when buried in solid material. In any storage
    /// they stop incubating, but the game also lets them die within ten cycles there. This cancels out that loss.
    /// </summary>
    [HarmonyPatch(typeof(IncubationMonitor.Instance), "UpdateIncubationState")]
    internal static class IncubationMonitor_UpdateIncubationState_Patch
    {
        private const string ID = "SolidsInfiniteStorageResting";

        /// <summary>The loss per second in the game's own effect for stored eggs, the other way round.</summary>
        private const float Gain = 1f / 60f;

        // The game calls this whenever an egg is stored, taken out or loaded.
        private static void Postfix(IncubationMonitor.Instance __instance, bool stored)
        {
            Effects effects = __instance.gameObject.GetComponent<Effects>();
            Storage storage = stored ? __instance.GetStorage() : null;
            if (storage == null || !InfiniteBuilding.Protects(storage))
            {
                effects.Remove(ID);
            }
            else if (!effects.HasEffect(ID))
            {
                effects.Add(Create(), should_save: false);
            }
        }

        private static Effect Create()
        {
            string name = STRINGS.CREATURES.MODIFIERS.SOLIDSINFINITESTORAGE.RESTING;
            Effect effect = new Effect(ID, name, STRINGS.CREATURES.MODIFIERS.SOLIDSINFINITESTORAGE.RESTING_TOOLTIP, 0f,
                show_in_ui: true, trigger_floating_text: false, is_bad: false);
            effect.Add(new AttributeModifier(Db.Get().Amounts.Viability.deltaAttribute.Id, Gain, name));
            return effect;
        }
    }
}
