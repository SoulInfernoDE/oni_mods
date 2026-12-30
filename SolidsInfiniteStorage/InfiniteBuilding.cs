using System.Collections.Generic;
using TUNING;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// What the two infinite storages have in common.
    /// </summary>
    internal static class InfiniteBuilding
    {
        /// <summary>
        /// One million tonnes: far more than an asteroid holds, yet small enough for float
        /// arithmetic without NaN or infinity. See <see cref="Storage_MassStored_Patch"/>.
        /// </summary>
        internal const float CapacityKg = 1e9f;

        private static readonly Tag Basin = new Tag(InfiniteStorageConfig.ID);
        private static readonly Tag FoodChamber = new Tag(InfiniteFoodStorageConfig.ID);

        internal static bool Is(Component component)
        {
            Tag prefab = component.PrefabID();
            return prefab == Basin || prefab == FoodChamber;
        }

        internal static BuildingDef CreateDef(string id, int height, string anim)
        {
            BuildingDef def = BuildingTemplates.CreateBuildingDef(
                id: id,
                width: 1,
                height: height,
                anim: anim,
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

        /// <summary>
        /// Adds the components of the game's own storage bin, plus the few of this mod.
        /// </summary>
        internal static void AddStorage(GameObject go, List<Tag> filters, List<Storage.StoredItemModifier> protection)
        {
            Prioritizable.AddRef(go);

            go.AddOrGet<PileDropper>(); // before Storage, see there
            go.AddOrGet<CapacityLimitKeeper>(); // before StorageLocker, see there
            Storage storage = go.AddOrGet<Storage>();
            storage.capacityKg = CapacityKg;
            storage.showInUI = true;
            storage.allowItemRemoval = true;
            storage.showDescriptor = true;
            storage.storageFilters = filters;
            storage.storageFullMargin = STORAGE.STORAGE_LOCKER_FILLED_MARGIN;
            storage.fetchCategory = Storage.FetchCategory.GeneralStorage;
            storage.showCapacityStatusItem = true;
            storage.showCapacityAsMainStatus = true;
            storage.SetDefaultStoredItemModifiers(protection);

            go.AddOrGet<TreeFilterable>();
            // Same group as the regular bins, so settings can be copied between all of them.
            go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.StorageLocker;
            go.AddOrGet<StorageLocker>();
            go.AddOrGet<UserNameable>();
            go.AddOrGetDef<RocketUsageRestriction.Def>();

            // Hides the outer walls where another infinite storage stands next to this one.
            go.AddOrGet<AnimTileable>().tags = new[] { Basin, FoodChamber };
        }
    }
}
