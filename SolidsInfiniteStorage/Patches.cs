using HarmonyLib;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Loads the texts of the mod as soon as the game knows the selected language.
    /// </summary>
    [HarmonyPatch(typeof(Localization), nameof(Localization.Initialize))]
    internal static class Localization_Initialize_Patch
    {
        private static void Postfix()
        {
            ModLocalization.Load();
        }
    }

    /// <summary>
    /// Adds the building to the build menu, right behind the regular storage bin.
    /// </summary>
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class GeneratedBuildings_LoadGeneratedBuildings_Patch
    {
        private static void Postfix()
        {
            ModUtil.AddBuildingToPlanScreen("Base", InfiniteStorageConfig.ID, "storage", StorageLockerConfig.ID);
        }
    }

    /// <summary>
    /// Unlocks the building with the research of the Smart Storage Bin.
    /// </summary>
    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    internal static class Db_Initialize_Patch
    {
        private const string TechId = "SmartStorage";

        private static void Postfix(Db __instance)
        {
            Tech tech = __instance.Techs.TryGet(TechId);
            if (tech != null)
            {
                tech.unlockedItemIDs.Add(InfiniteStorageConfig.ID);
            }
            else
            {
                // Without a technology the building is simply available from the start.
                Debug.LogWarning("[SolidsInfiniteStorage] Technology " + TechId + " not found.");
            }
        }
    }

    /// <summary>
    /// The game rounds the stored mass through a 32-bit integer of grams, which overflows above
    /// 2,147,483 kg. The building would then report a wrong mass and remaining capacity. This
    /// corrects the result for the infinite storage only; other storages keep theirs.
    /// </summary>
    [HarmonyPatch(typeof(Storage), nameof(Storage.MassStored))]
    internal static class Storage_MassStored_Patch
    {
        private const float MaxRoundableKg = 2147483f;

        private static readonly Tag PrefabTag = new Tag(InfiniteStorageConfig.ID);

        private static void Postfix(Storage __instance, ref float __result)
        {
            // An overflow yields the smallest integer on x86 and the largest one on ARM. This
            // method runs very often, so every plausible result leaves here at once.
            if (__result >= 0f && __result < MaxRoundableKg)
            {
                return;
            }

            if (__instance.PrefabID() == PrefabTag)
            {
                __result = __instance.ExactMassStored();
            }
        }
    }
}
