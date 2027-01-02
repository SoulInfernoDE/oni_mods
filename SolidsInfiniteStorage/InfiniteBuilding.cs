using System;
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

        /// <summary>
        /// The buildings must exist whatever happens: without them, the game drops their contents when it loads a
        /// colony. So every step here is on its own, and the first one has a second way.
        /// </summary>
        internal static BuildingDef CreateDef(string id, int height, string anim, Func<EffectorValues> decor)
        {
            float[] mass = Compatibility.Get("Building costs", () => BUILDINGS.CONSTRUCTION_MASS_KG.TIER4, new[] { 400f });
            string[] materials = Compatibility.Get("Building material", () => MATERIALS.REFINED_METALS, new[] { "RefinedMetal" });
            EffectorValues effect = Compatibility.Get("Decor", decor, default);
            EffectorValues noise = Compatibility.Get("Noise", () => NOISE_POLLUTION.NONE, default);
            BuildingDef def = null;
            if (!Compatibility.Run("Building definition", () => def = BuildingTemplates.CreateBuildingDef(
                id: id,
                width: 1,
                height: height,
                anim: anim,
                hitpoints: 30,
                construction_time: 10f,
                construction_mass: mass,
                construction_materials: materials,
                melting_point: 1600f,
                build_location_rule: BuildLocationRule.OnFloor,
                decor: effect,
                noise: noise)))
            {
                def = CreateDefByNames(new Dictionary<string, object>
                {
                    ["id"] = id,
                    ["width"] = 1,
                    ["height"] = height,
                    ["anim"] = anim,
                    ["hitpoints"] = 30,
                    ["construction_time"] = 10f,
                    ["construction_mass"] = mass,
                    ["construction_materials"] = materials,
                    ["melting_point"] = 1600f,
                    ["build_location_rule"] = BuildLocationRule.OnFloor,
                    ["decor"] = effect,
                    ["noise"] = noise,
                });
            }

            Compatibility.Run("Flooding", () => def.Floodable = false);
            Compatibility.Run("Overheating", () => def.Overheatable = false);
            Compatibility.Run("Sound", () => def.AudioCategory = "Metal");
            Compatibility.Run("Search terms", () => def.AddSearchTerms(global::STRINGS.SEARCH_TERMS.STORAGE));
            return def;
        }

        private static BuildingDef CreateDefByNames(Dictionary<string, object> values)
        {
            try
            {
                return (BuildingDef)Compatibility.Call(typeof(BuildingTemplates), "CreateBuildingDef", values);
            }
            catch (Exception e)
            {
                Compatibility.Lose("Building", e);
                throw; // the game goes on with the next building
            }
        }

        /// <summary>
        /// Adds the components of the game's own storage bin, plus the few of this mod.
        /// The outer walls disappear next to the buildings in <paramref name="openTowards"/>.
        /// </summary>
        internal static void AddStorage(GameObject go, int height, Func<List<Tag>> filters, Func<List<Storage.StoredItemModifier>> protection, params Tag[] openTowards)
        {
            Compatibility.Run("Priority", () => Prioritizable.AddRef(go));

            Compatibility.Add(go, nameof(PileDropper)); // before Storage, see there
            Compatibility.Add(go, nameof(CapacityLimitKeeper)); // before StorageLocker, see there
            Storage storage = Compatibility.Ensure<Storage>(go);
            Compatibility.Run("Capacity", () => storage.capacityKg = CapacityKg);
            Compatibility.Run("Protection of the contents", () => storage.SetDefaultStoredItemModifiers(protection()));
            bool filtered = Compatibility.Run("Filters", () => storage.storageFilters = filters());
            Compatibility.Run("Removal", () => storage.allowItemRemoval = true);
            Compatibility.Run("Contents in the window", () => storage.showInUI = true);
            Compatibility.Run("Description", () => storage.showDescriptor = true);
            Compatibility.Run("Margin", () => storage.storageFullMargin = STORAGE.STORAGE_LOCKER_FILLED_MARGIN);
            Compatibility.Run("Fetch category", () => storage.fetchCategory = Storage.FetchCategory.GeneralStorage);
            Compatibility.Run("Status", () =>
            {
                storage.showCapacityStatusItem = true;
                storage.showCapacityAsMainStatus = true;
            });

            Compatibility.Ensure<TreeFilterable>(go);
            if (!filtered)
            {
                KeepUnfiltered(go);
            }

            // Same group as the regular bins, so settings can be copied between them.
            Compatibility.Run("Copy settings", () => Compatibility.Ensure<CopyBuildingSettings>(go).copyGroupTag = GameTags.StorageLocker);
            Compatibility.Ensure<StorageLocker>(go);
            Compatibility.Run("Names", () => Compatibility.Ensure<UserNameable>(go));
            Compatibility.Run("Rockets", () => go.AddOrGetDef<RocketUsageRestriction.Def>());

            Compatibility.Add(go, nameof(Interior));
            if (Compatibility.IsActive(Mod.Intake) && Compatibility.Add(go, nameof(Intake)))
            {
                // Duplicants aim at the open hatch instead of the bottom tile. See Intake for the way out.
                Compatibility.Run("Aim", () => storage.gunTargetOffset = new Vector2(0f, height - 1 + HatchHeight - DefaultAimHeight));
            }

            if (!Compatibility.IsActive(Mod.Hatch) || !Compatibility.Add(go, nameof(Hatch)))
            {
                Compatibility.Run("Hatch of the game", () => go.AddOrGetDef<StorageController.Def>());
            }

            Compatibility.Add(go, nameof(PackContents), nameof(TransportContainer), nameof(TransportContainerConfig));
            Compatibility.Add(go, nameof(FetchContainer), nameof(TransportContainer), nameof(TransportContainerConfig));
            Compatibility.Run("Joined walls", () => Compatibility.Ensure<AnimTileable>(go).tags = openTowards);
            AddProtection(go);
            Compatibility.Add(go, nameof(LimitedNotice));
        }

        /// <summary>
        /// For when the filters are incomplete: the game takes what is not listed for unwanted and would throw it out
        /// when it loads a colony.
        /// </summary>
        internal static void KeepUnfiltered(GameObject go)
        {
            Compatibility.Run("Contents without filters", () => go.GetComponent<TreeFilterable>().dropIncorrectOnFilterChange = false);
        }

        /// <summary>What a transport container needs as well.</summary>
        internal static void AddProtection(GameObject go)
        {
            if (!Compatibility.IsActive(Mod.Eggs))
            {
                Compatibility.Add(go, nameof(EggKeeper), nameof(RestingEggs), nameof(Ours));
            }
        }
    }

    /// <summary>Which buildings and containers belong to this mod. On its own, because nearly every part needs it.</summary>
    internal static class Ours
    {
        internal static readonly Tag Basin = new Tag(InfiniteStorageConfig.ID);
        internal static readonly Tag FoodChamber = new Tag(InfiniteFoodStorageConfig.ID);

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
    }

    /// <summary>On its own, so that a change there cannot affect the buildings themselves.</summary>
    internal static class Protection
    {
        /// <summary>Food does not spoil, nothing gives off gas, melts or changes its temperature.</summary>
        internal static List<Storage.StoredItemModifier> Full()
        {
            return new List<Storage.StoredItemModifier>
            {
                Storage.StoredItemModifier.Hide,
                Storage.StoredItemModifier.Seal,
                Storage.StoredItemModifier.Insulate,
                Storage.StoredItemModifier.Preserve
            };
        }
    }
}
