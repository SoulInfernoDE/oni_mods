using HarmonyLib;
using KMod;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Entry point of the mod.
    /// </summary>
    public sealed class Mod : UserMod2
    {
        internal const string Intake = "Intake";
        internal const string Hatch = "Hatch";
        internal const string Eggs = "Resting eggs";

        /// <summary>
        /// Folder the game loaded this mod from.
        /// </summary>
        internal static string ContentPath { get; private set; }

        /// <summary>
        /// Not the game's PatchAll: one patch that no longer fits would make it switch off the whole mod, see
        /// <see cref="Compatibility"/>. What happens without each part is listed in docs/DEVELOPMENT.md.
        /// </summary>
        public override void OnLoad(Harmony harmony)
        {
            ContentPath = Compatibility.Get("Folder", () => path, System.IO.Path.GetDirectoryName(typeof(Mod).Assembly.Location));

            void Patch(string part, string[] patches, params string[] needs) => Compatibility.Patch(harmony, part, patches, needs);

            Patch("Texts", new[] { "Localization_Initialize_Patch" }, "ModLocalization");
            Patch("Build menu", new[] { "GeneratedBuildings_LoadGeneratedBuildings_Patch" });
            Patch("Research", new[] { "Db_Initialize_Patch" });
            Patch("Stored mass", new[] { "Storage_MassStored_Patch" }, "Ours");
            Patch("Capacity field", new[] { "CapacityControlSideScreen_UpdateMaxCapacityLabel_Patch" }, "Ours");
            // Where somebody has to stand and where the goods are must match.
            Patch(Intake, new[] { "Workable_GetCell_Patch", "Workable_GetOffsets_Patch" }, "Intake");
            if (Compatibility.IsActive(Intake))
            {
                Patch("Deliveries by Auto-Sweepers", new[] { "FetchChore_Constructor_Patch" });
                Patch("Search of Auto-Sweepers", new[] { "ChoreConsumer_EvaluateDelivery_Patch" });
            }

            Patch(Hatch, new[] { "StandardWorker_StartWork_Patch", "StandardWorker_InternalStopWork_Patch" }, "Hatch");
            Patch("Bottles in the filter", new[] { "TreeFilterableSideScreen_AddRow_Patch" }, "Bottles", "Ours");
            Patch("Bottles among new materials", new[] { "TreeFilterable_OnDiscover_Patch" }, "Bottles", "Ours");
            Patch("Bottles in copied settings", new[] { "TreeFilterable_OnCopySettings_Patch" }, "Bottles", "Ours");
            Patch(Eggs, new[] { "IncubationMonitor_UpdateIncubationState_Patch" }, "RestingEggs", "Ours");
        }
    }
}
