using TUNING;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The chamber for food, filled with cold carbon dioxide.
    /// </summary>
    public sealed class InfiniteFoodStorageConfig : IBuildingConfig
    {
        /// <summary>
        /// Prefab ID. It is written to save files and must never change.
        /// </summary>
        public const string ID = "SolidsInfiniteStorageFood";

        private const int Height = 3;

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef def = InfiniteBuilding.CreateDef(ID, Height, "solids_infinite_food_kanim", () => BUILDINGS.DECOR.BONUS.TIER1);
            Compatibility.Run("Search terms", () => def.AddSearchTerms(global::STRINGS.SEARCH_TERMS.FRIDGE));
            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            // The chamber is higher than the basin, so it keeps its wall there and only opens
            // towards other chambers.
            InfiniteBuilding.AddStorage(go, Height, () => STORAGEFILTERS.FOOD, Protection.Full, Ours.FoodChamber);
            Compatibility.Add(go, nameof(Cooling));
            // Only between chambers: the filter of a bin with solids would make this one throw out its food.
            Compatibility.Run("Copy settings", () => Compatibility.Ensure<CopyBuildingSettings>(go).copyGroupTag = Ours.FoodChamber);
            Compatibility.Run("Filter label", () => Compatibility.Ensure<TreeFilterable>(go).allResourceFilterLabelString =
                global::STRINGS.UI.UISIDESCREENS.TREEFILTERABLESIDESCREEN.ALLBUTTON_EDIBLES);
            Compatibility.Run("Food errands", () => Compatibility.Ensure<StorageLocker>(go).choreTypeID = Db.Get().ChoreTypes.FoodFetch.Id);
            // Counts as the refrigerator a kitchen needs.
            Compatibility.Run("Kitchen", () => go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.KitchenRefrigerator));
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
        }
    }
}
