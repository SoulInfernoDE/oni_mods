using TUNING;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The infinite storage bin. The game finds this class by itself because it derives from
    /// <see cref="IBuildingConfig"/>. Components and settings follow the regular storage bin.
    /// </summary>
    public sealed class InfiniteStorageConfig : IBuildingConfig
    {
        /// <summary>
        /// Prefab ID. It is written to save files and must never change.
        /// </summary>
        public const string ID = "SolidsInfiniteStorage";

        /// <summary>
        /// One million tonnes: far more than an asteroid holds, yet small enough for float
        /// arithmetic without NaN or infinity. See <see cref="Storage_MassStored_Patch"/>.
        /// </summary>
        public const float CapacityKg = 1e9f;

        internal static readonly Tag PrefabTag = new Tag(ID);

        private const string Anim = "storagelocker_kanim";

        public override BuildingDef CreateBuildingDef()
        {
            BuildingDef def = BuildingTemplates.CreateBuildingDef(
                id: ID,
                width: 1,
                height: 2,
                anim: Anim,
                hitpoints: 30,
                construction_time: 10f,
                construction_mass: BUILDINGS.CONSTRUCTION_MASS_KG.TIER4,
                construction_materials: MATERIALS.REFINED_METALS,
                melting_point: 1600f,
                build_location_rule: BuildLocationRule.OnFloor,
                decor: BUILDINGS.DECOR.PENALTY.TIER1,
                noise: NOISE_POLLUTION.NONE);
            def.Floodable = false;
            def.Overheatable = false;
            def.AudioCategory = "Metal";
            def.AddSearchTerms(global::STRINGS.SEARCH_TERMS.STORAGE);
            return def;
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            Prioritizable.AddRef(go);

            go.AddOrGet<PileDropper>(); // before Storage, see there
            go.AddOrGet<CapacityLimitKeeper>(); // before StorageLocker, see there
            Storage storage = go.AddOrGet<Storage>();
            storage.capacityKg = CapacityKg;
            storage.showInUI = true;
            storage.allowItemRemoval = true;
            storage.showDescriptor = true;
            storage.storageFilters = STORAGEFILTERS.STORAGE_LOCKERS_STANDARD;
            storage.storageFullMargin = STORAGE.STORAGE_LOCKER_FILLED_MARGIN;
            storage.fetchCategory = Storage.FetchCategory.GeneralStorage;
            storage.showCapacityStatusItem = true;
            storage.showCapacityAsMainStatus = true;

            go.AddOrGet<TreeFilterable>();
            // Same group as the regular bins, so settings can be copied between both kinds.
            go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.StorageLocker;
            go.AddOrGet<StorageLocker>();
            go.AddOrGet<UserNameable>();
            go.AddOrGetDef<RocketUsageRestriction.Def>();
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            go.AddOrGetDef<StorageController.Def>();
        }
    }
}
