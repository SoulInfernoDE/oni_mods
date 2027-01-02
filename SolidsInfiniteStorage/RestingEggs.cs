using HarmonyLib;
using Klei.AI;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Eggs rest in the basin and in a transport container, as they do when buried in solid material. In any storage
    /// they stop incubating, but the game also lets them die within ten cycles there. This cancels out that loss.
    /// </summary>
    internal static class RestingEggs
    {
        private const string ID = "SolidsInfiniteStorageResting";

        /// <summary>The loss per second in the game's own effect for stored eggs, the other way round.</summary>
        private const float Gain = 1f / 60f;

        internal static void Update(GameObject egg, Storage storage)
        {
            Effects effects = egg.GetComponent<Effects>();
            if (storage == null || !Ours.Protects(storage))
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

    /// <summary>The game comes here whenever an egg is stored, taken out or loaded.</summary>
    [HarmonyPatch(typeof(IncubationMonitor.Instance), "UpdateIncubationState")]
    internal static class IncubationMonitor_UpdateIncubationState_Patch
    {
        private static void Postfix(IncubationMonitor.Instance __instance, bool stored)
        {
            Compatibility.Run(Mod.Eggs, () => RestingEggs.Update(__instance.gameObject, stored ? __instance.GetStorage() : null));
        }
    }

    /// <summary>
    /// The second way, only for builds of the game in which the patch above does not fit: without it, the eggs in a
    /// storage would die within ten cycles.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class EggKeeper : KMonoBehaviour
    {
        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.OnStorageChange, Compatibility.Guard(nameof(EggKeeper), Changed));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            GameScheduler.Instance.ScheduleNextGameTick("SolidsInfiniteStorage.EggKeeper", Compatibility.Guard(nameof(EggKeeper), Changed));
        }

        private void Changed(object data)
        {
            if (this == null)
            {
                return; // demolished in the meantime
            }

            if (data is GameObject item && item != null)
            {
                Update(item);
                return;
            }

            foreach (GameObject stored in GetComponent<Storage>().items)
            {
                if (stored != null)
                {
                    Update(stored);
                }
            }
        }

        private static void Update(GameObject item)
        {
            if (item.HasTag(GameTags.Egg) && item.TryGetComponent(out Pickupable pickupable))
            {
                RestingEggs.Update(item, pickupable.storage);
            }
        }
    }
}
