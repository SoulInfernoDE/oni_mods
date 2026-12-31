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

        /// <summary>
        /// The opening of the hatch, in tiles above the lower edge of the top tile. Things go in and come out here.
        /// </summary>
        internal const float HatchHeight = 0.75f;

        // Where the game aims at a storage without an offset, see Workable.GetTargetPoint.
        private const float DefaultAimHeight = 0.65f;

        internal static readonly Tag Basin = new Tag(InfiniteStorageConfig.ID);
        internal static readonly Tag FoodChamber = new Tag(InfiniteFoodStorageConfig.ID);

        /// <summary>Food does not spoil, nothing gives off gas, melts or changes its temperature.</summary>
        internal static readonly List<Storage.StoredItemModifier> FullProtection = new List<Storage.StoredItemModifier>
        {
            Storage.StoredItemModifier.Hide,
            Storage.StoredItemModifier.Seal,
            Storage.StoredItemModifier.Insulate,
            Storage.StoredItemModifier.Preserve
        };

        internal static bool Is(Component component)
        {
            Tag prefab = component.PrefabID();
            return prefab == Basin || prefab == FoodChamber;
        }

        /// <summary>One of the two storages or a transport container.</summary>
        internal static bool Protects(Storage storage)
        {
            return Is(storage) || storage.TryGetComponent(out TransportContainer _);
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
        /// The outer walls disappear next to the buildings in <paramref name="openTowards"/>.
        /// </summary>
        internal static void AddStorage(GameObject go, int height, List<Tag> filters, List<Storage.StoredItemModifier> protection, params Tag[] openTowards)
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
            // Duplicants aim at the open hatch instead of the bottom tile. See Intake for the way out.
            storage.gunTargetOffset = new Vector2(0f, height - 1 + HatchHeight - DefaultAimHeight);

            go.AddOrGet<TreeFilterable>();
            // Same group as the regular bins, so settings can be copied between them.
            go.AddOrGet<CopyBuildingSettings>().copyGroupTag = GameTags.StorageLocker;
            go.AddOrGet<StorageLocker>();
            go.AddOrGet<UserNameable>();
            go.AddOrGetDef<RocketUsageRestriction.Def>();

            go.AddOrGet<Interior>();
            go.AddOrGet<Intake>();
            go.AddOrGet<Hatch>();
            go.AddOrGet<PackContents>();
            go.AddOrGet<FetchContainer>();
            go.AddOrGet<AnimTileable>().tags = openTowards;
        }
    }
}
