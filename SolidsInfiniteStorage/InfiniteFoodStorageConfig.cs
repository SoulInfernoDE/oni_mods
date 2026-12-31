using System.Collections.Generic;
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

        private static readonly List<Storage.StoredItemModifier> Protection = new List<Storage.StoredItemModifier>
        {
            Storage.StoredItemModifier.Hide,
            Storage.StoredItemModifier.Seal,
            Storage.StoredItemModifier.Insulate,
            Storage.StoredItemModifier.Preserve // stops food from spoiling
        };

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef def = InfiniteBuilding.CreateDef(ID, Height, "solids_infinite_food_kanim");
            def.AddSearchTerms(global::STRINGS.SEARCH_TERMS.FRIDGE);
            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            // The chamber is higher than the basin, so it keeps its wall there and only opens
            // towards other chambers.
            InfiniteBuilding.AddStorage(go, Height, STORAGEFILTERS.FOOD, Protection, InfiniteBuilding.FoodChamber);
            // Only between chambers: the filter of a bin with solids would make this one throw out its food.
            go.AddOrGet<CopyBuildingSettings>().copyGroupTag = InfiniteBuilding.FoodChamber;
            go.AddOrGet<TreeFilterable>().allResourceFilterLabelString =
                global::STRINGS.UI.UISIDESCREENS.TREEFILTERABLESIDESCREEN.ALLBUTTON_EDIBLES;
            go.AddOrGet<StorageLocker>().choreTypeID = Db.Get().ChoreTypes.FoodFetch.Id;
            // Counts as the refrigerator a kitchen needs.
            go.GetComponent<KPrefabID>().AddTag(RoomConstraints.ConstraintTags.KitchenRefrigerator);
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            go.AddOrGetDef<StorageController.Def>();
        }
    }
}
