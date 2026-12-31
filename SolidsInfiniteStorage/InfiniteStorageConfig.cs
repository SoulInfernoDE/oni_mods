using TUNING;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The storage basin for solid materials. The game finds this class by itself because it
    /// derives from <see cref="IBuildingConfig"/>.
    /// </summary>
    public sealed class InfiniteStorageConfig : IBuildingConfig
    {
        /// <summary>
        /// Prefab ID. It is written to save files and must never change.
        /// </summary>
        public const string ID = "SolidsInfiniteStorage";

        private const int Height = 2;

        public override BuildingDef CreateBuildingDef()
        {
            return InfiniteBuilding.CreateDef(ID, Height, "solids_infinite_basin_kanim");
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            // Below the liquid nothing gives off gas or exchanges heat, so nothing melts either.
            InfiniteBuilding.AddStorage(go, Height, Bottles.AddTo(STORAGEFILTERS.STORAGE_LOCKERS_STANDARD), Storage.StandardInsulatedStorage,
                InfiniteBuilding.Basin, InfiniteBuilding.FoodChamber);
            go.AddOrGet<Bottles>();
            go.AddOrGet<FormerName>();
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
            go.AddOrGetDef<StorageController.Def>();
        }
    }
}
