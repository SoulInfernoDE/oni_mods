using System.Collections.Generic;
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
            return InfiniteBuilding.CreateDef(ID, Height, "solids_infinite_basin_kanim", () => BUILDINGS.DECOR.PENALTY.TIER1);
        }

        public override void ConfigureBuildingTemplate(GameObject go, Tag prefab_tag)
        {
            // Below the liquid nothing gives off gas or exchanges heat, so nothing melts either.
            bool complete = true;
            InfiniteBuilding.AddStorage(go, Height, () => Filters(out complete), () => Storage.StandardInsulatedStorage,
                Ours.Basin, Ours.FoodChamber);
            if (!complete)
            {
                InfiniteBuilding.KeepUnfiltered(go);
            }

            Compatibility.Add(go, nameof(Bottles));
            Compatibility.Add(go, nameof(FormerName));
        }

        private static List<Tag> Filters(out bool complete)
        {
            // Everything the regular bin takes, followed by bottles.
            List<Tag> filters = new List<Tag>(STORAGEFILTERS.STORAGE_LOCKERS_STANDARD);
            complete = Compatibility.Run("Bottled liquids", () => filters.AddRange(STORAGEFILTERS.LIQUIDS));
            complete &= Compatibility.Run("Bottled gases", () => filters.AddRange(STORAGEFILTERS.GASES));
            return filters;
        }

        public override void DoPostConfigureComplete(GameObject go)
        {
        }
    }
}
