using HarmonyLib;
using TUNING;
using UnityEngine;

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
        private const string Category = "Base";
        private const string Subcategory = "storage";

        private static void Postfix()
        {
            ModUtil.AddBuildingToPlanScreen(Category, InfiniteStorageConfig.ID, Subcategory, StorageLockerConfig.ID);
            // The build menu looks up the subcategory name here and logs a warning without it.
            BUILDINGS.PLANSUBCATEGORYSORTING[InfiniteStorageConfig.ID] = Subcategory;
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
    /// 2,147,483 kg. The building would then report a wrong mass and remaining capacity. Its float
    /// sum also drifts by many tonnes over thousands of piles. This corrects the result for the
    /// infinite storage only; other storages keep theirs.
    /// </summary>
    [HarmonyPatch(typeof(Storage), nameof(Storage.MassStored))]
    internal static class Storage_MassStored_Patch
    {
        private const float MaxRoundableKg = 2147483f;

        private static void Postfix(Storage __instance, ref float __result)
        {
            // Runs very often, so all regular storages leave here after one comparison. The
            // result itself is no reliable sign of an overflow, that depends on the processor.
            if (__instance.capacityKg < MaxRoundableKg || __instance.PrefabID() != InfiniteStorageConfig.PrefabTag)
            {
                return;
            }

            double mass = 0.0;
            foreach (GameObject item in __instance.items)
            {
                if (item != null && item.TryGetComponent(out PrimaryElement element))
                {
                    mass += (double)element.Units * element.MassPerUnit;
                }
            }

            if (mass >= MaxRoundableKg)
            {
                __result = (float)mass;
            }
        }
    }

    /// <summary>
    /// Shows large capacity limits of the infinite storage as plain numbers. The game would
    /// display the default limit as "1E+09".
    /// </summary>
    [HarmonyPatch(typeof(CapacityControlSideScreen), "UpdateMaxCapacityLabel")]
    internal static class CapacityControlSideScreen_UpdateMaxCapacityLabel_Patch
    {
        private static void Postfix(IUserControlledCapacity ___target, KNumberInputField ___numberInput)
        {
            if (___target is StorageLocker locker && locker.PrefabID() == InfiniteStorageConfig.PrefabTag)
            {
                // Formatting a double keeps all digits, a float would be cut after seven.
                ___numberInput.SetDisplayValue(((double)___target.UserMaxCapacity).ToString("0.#"));
            }
        }
    }
}
