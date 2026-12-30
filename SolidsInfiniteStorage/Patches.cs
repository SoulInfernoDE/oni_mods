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
    /// Adds the buildings to the build menu, each right behind the game's own counterpart.
    /// </summary>
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class GeneratedBuildings_LoadGeneratedBuildings_Patch
    {
        private const string Subcategory = "storage";

        private static void Postfix()
        {
            Add("Base", InfiniteStorageConfig.ID, StorageLockerConfig.ID);
            Add("Food", InfiniteFoodStorageConfig.ID, RefrigeratorConfig.ID);
        }

        private static void Add(string category, string id, string behind)
        {
            ModUtil.AddBuildingToPlanScreen(category, id, Subcategory, behind);
            // The build menu looks up the subcategory name here and logs a warning without it.
            BUILDINGS.PLANSUBCATEGORYSORTING[id] = Subcategory;
        }
    }

    /// <summary>
    /// Unlocks each building together with a similar one of the game.
    /// </summary>
    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    internal static class Db_Initialize_Patch
    {
        private static void Postfix(Db __instance)
        {
            UnlockWith(__instance.Techs, InfiniteStorageConfig.ID, StorageLockerSmartConfig.ID);
            UnlockWith(__instance.Techs, InfiniteFoodStorageConfig.ID, RefrigeratorConfig.ID);
        }

        private static void UnlockWith(Database.Techs techs, string id, string similar)
        {
            Tech tech = techs.resources.Find(t => t.unlockedItemIDs.Contains(similar));
            if (tech != null)
            {
                tech.unlockedItemIDs.Add(id);
            }
            else
            {
                // Without a technology the building is simply available from the start.
                Debug.LogWarning("[SolidsInfiniteStorage] No technology unlocks " + similar + ".");
            }
        }
    }

    /// <summary>
    /// The game rounds the stored mass through a 32-bit integer of grams, which overflows above
    /// 2,147,483 kg. The building would then report a wrong mass and remaining capacity. Its float
    /// sum also drifts by many tonnes over thousands of piles. This corrects the result for the
    /// infinite storages only; others keep theirs.
    /// </summary>
    [HarmonyPatch(typeof(Storage), nameof(Storage.MassStored))]
    internal static class Storage_MassStored_Patch
    {
        private const float MaxRoundableKg = 2147483f;

        private static void Postfix(Storage __instance, ref float __result)
        {
            // Runs very often, so all regular storages leave here after one comparison. The
            // result itself is no reliable sign of an overflow, that depends on the processor.
            if (__instance.capacityKg < MaxRoundableKg || !InfiniteBuilding.Is(__instance))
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
    /// Shows large capacity limits of the infinite storages as plain numbers. The game would
    /// display the default limit as "1E+09".
    /// </summary>
    [HarmonyPatch(typeof(CapacityControlSideScreen), "UpdateMaxCapacityLabel")]
    internal static class CapacityControlSideScreen_UpdateMaxCapacityLabel_Patch
    {
        private static void Postfix(IUserControlledCapacity ___target, KNumberInputField ___numberInput)
        {
            if (___target is StorageLocker locker && InfiniteBuilding.Is(locker))
            {
                // Formatting a double keeps all digits, a float would be cut after seven.
                ___numberInput.SetDisplayValue(((double)___target.UserMaxCapacity).ToString("0.#"));
            }
        }
    }
}
