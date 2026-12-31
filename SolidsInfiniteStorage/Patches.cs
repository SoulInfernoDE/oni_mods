using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
            if (__instance.capacityKg < MaxRoundableKg || !(InfiniteBuilding.Is(__instance) || __instance.TryGetComponent(out TransportContainer _)))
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

    /// <summary>
    /// Deliveries go to the intake on top of the infinite storages, see <see cref="Intake"/>.
    /// </summary>
    [HarmonyPatch(typeof(Workable), nameof(Workable.GetCell))]
    internal static class Workable_GetCell_Patch
    {
        private static void Postfix(Workable __instance, ref int __result)
        {
            if ((__instance is Storage || __instance is PackContents) && Intake.TryGetCell(__instance, out int cell))
            {
                __result = cell;
            }
        }
    }

    /// <summary>
    /// The places from which Duplicants reach the intake.
    /// </summary>
    [HarmonyPatch(typeof(Workable), nameof(Workable.GetOffsets), new System.Type[0])]
    internal static class Workable_GetOffsets_Patch
    {
        private static void Postfix(Workable __instance, ref IReadOnlyList<CellOffset> __result)
        {
            if ((__instance is Storage || __instance is PackContents) && Intake.TryGetCell(__instance, out int cell))
            {
                __result = __instance.GetOffsets(cell);
            }
        }
    }

    /// <summary>
    /// The game files a delivery under the bottom tile of its destination. Auto-Sweepers search
    /// for deliveries by tile, so those to an infinite storage are filed under the intake instead.
    /// </summary>
    [HarmonyPatch]
    internal static class FetchChore_Constructor_Patch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.GetDeclaredConstructors(typeof(FetchChore), searchForStatic: false).Single();
        }

        private static void Postfix(FetchChore __instance, HandleVector<int>.Handle ___partitionerEntry)
        {
            if (Intake.TryGetCell(__instance.destination, out int cell))
            {
                GameScenePartitioner.Instance.UpdatePosition(___partitionerEntry, cell);
            }
        }
    }

    /// <summary>
    /// While searching, Auto-Sweepers skip deliveries whose bottom tile they cannot reach. This
    /// adds the skipped ones if they can reach the intake.
    /// </summary>
    [HarmonyPatch]
    internal static class ChoreConsumer_EvaluateDelivery_Patch
    {
        private static MethodBase TargetMethod()
        {
            // A lambda, so its own name is not reliable. The game keeps it in this field.
            return (AccessTools.Field(typeof(ChoreConsumer), "FindNextChoreEvaluateEntryHelper")?.GetValue(null) as System.Delegate)?.Method;
        }

        private static bool Prepare()
        {
            if (TargetMethod() != null)
            {
                return true;
            }

            Debug.LogWarning("[SolidsInfiniteStorage] The game's delivery search has changed. Auto-Sweepers must reach the bottom tile of the infinite storages.");
            return false;
        }

        private static void Postfix(object __0, ChoreConsumer __1)
        {
            if (!(__0 is FetchChore delivery) || delivery.isNull || !Intake.TryGetCell(delivery.destination, out int intake))
            {
                return;
            }

            ChoreConsumerState state = __1.consumerState;
            if (state.solidTransferArm.IsCellReachable(intake) && !state.solidTransferArm.IsCellReachable(Grid.PosToCell(delivery.destination)))
            {
                ChoreConsumer.PreconditionSnapshot found = __1.GetLastPreconditionSnapshot();
                delivery.CollectChoresFromGlobalChoreProvider(state, found.succeededContexts, found.failedContexts, is_attempting_override: false);
            }
        }
    }
}
