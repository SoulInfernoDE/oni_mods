using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TUNING;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The basin also takes bottled liquids and gases. They are loose items only: Duplicants must not fill new
    /// bottles for it at a pump, that would never end with this much room.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class Bottles : KMonoBehaviour
    {
        private static readonly HashSet<Tag> Categories = new HashSet<Tag>(STORAGEFILTERS.LIQUIDS.Concat(STORAGEFILTERS.GASES));

        /// <summary>Everything the regular bin takes, followed by bottles.</summary>
        internal static List<Tag> AddTo(List<Tag> filters)
        {
            return filters.Concat(Categories).ToList();
        }

        internal static bool IsCategory(Tag tag)
        {
            return Categories.Contains(tag);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            StorageLocker locker = GetComponent<StorageLocker>();
            // The game's parameter means the opposite of its name: false adds the tag to the forbidden ones.
            locker.UpdateForbiddenTag(GameTags.LiquidSource, false);
            locker.UpdateForbiddenTag(GameTags.GasSource, false);
        }
    }

    /// <summary>
    /// Lists bottles in the filter window below the ordinary materials, where the game also puts eggs and clothes.
    /// "All" does not select what is there.
    /// </summary>
    [HarmonyPatch(typeof(TreeFilterableSideScreen), "AddRow")]
    internal static class TreeFilterableSideScreen_AddRow_Patch
    {
        private static void Postfix(Tag rowTag, TreeFilterable ___targetFilterable, TreeFilterableSideScreenRow __result)
        {
            if (Bottles.IsCategory(rowTag) && ___targetFilterable != null && InfiniteBuilding.Is(___targetFilterable))
            {
                __result.standardCommodity = false;
            }
        }
    }

    /// <summary>
    /// A storage that accepts everything also accepts newly discovered materials. This leaves bottles out of that:
    /// they are never selected on their own, and leaving them out does not stop the rest from being added.
    /// </summary>
    [HarmonyPatch(typeof(TreeFilterable), "OnDiscover")]
    internal static class TreeFilterable_OnDiscover_Patch
    {
        private static void Prefix(Storage ___storage, out List<Tag> __state)
        {
            __state = null;
            if (___storage != null && InfiniteBuilding.Is(___storage))
            {
                __state = ___storage.storageFilters;
                ___storage.storageFilters = __state.Where(tag => !Bottles.IsCategory(tag)).ToList();
            }
        }

        private static void Finalizer(Storage ___storage, List<Tag> __state)
        {
            if (__state != null)
            {
                ___storage.storageFilters = __state;
            }
        }
    }

    /// <summary>
    /// The game copies filters without asking whether the other building can store these things. A regular bin would
    /// then collect water. This removes what does not belong there, as the game does itself when a save is loaded.
    /// </summary>
    [HarmonyPatch(typeof(TreeFilterable), "OnCopySettings")]
    internal static class TreeFilterable_OnCopySettings_Patch
    {
        private static readonly Action<TreeFilterable> RemoveIncorrectAcceptedTags =
            AccessTools.MethodDelegate<Action<TreeFilterable>>(AccessTools.Method(typeof(TreeFilterable), "RemoveIncorrectAcceptedTags"));

        private static void Postfix(TreeFilterable __instance, object data)
        {
            if (data is GameObject source && source.TryGetComponent(out TreeFilterable other) && InfiniteBuilding.Is(other))
            {
                RemoveIncorrectAcceptedTags(__instance);
            }
        }
    }
}
