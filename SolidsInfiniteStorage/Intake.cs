using System.Collections.Generic;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Makes the top tile of the building the place where things are delivered and picked up. The
    /// game always uses the bottom tile, which would be out of reach in a storage sunk into the floor.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class Intake : KMonoBehaviour
    {
        // Looked up very often by the patches below, so without any component search.
        private static readonly Dictionary<Workable, int> Cells = new Dictionary<Workable, int>();

        private Storage storage;
        private Workable packing;
        private int cell;

        internal static bool TryGetCell(Workable workable, out int cell)
        {
            cell = Grid.InvalidCell;
            return (object)workable != null && Cells.TryGetValue(workable, out cell);
        }

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.OnStorageChange, Compatibility.Guard(nameof(Intake), MoveToIntake));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Compatibility.Run(nameof(Intake), () =>
            {
                storage = GetComponent<Storage>();
                cell = Grid.OffsetCell(Grid.PosToCell(this), 0, GetComponent<Building>().Def.HeightInCells - 1);
                Cells[storage] = cell;
                packing = GetComponent(nameof(PackContents)) as Workable;
                if (packing != null)
                {
                    Cells[packing] = cell;
                }

                // Contents of a loaded save spawn after the building and return to the bottom tile then.
                GameScheduler.Instance.ScheduleNextGameTick("SolidsInfiniteStorage.Intake", Compatibility.Guard(nameof(Intake), MoveAll));
            });
        }

        protected override void OnCleanUp()
        {
            Forget();
            base.OnCleanUp();
        }

        protected override void OnLoadLevel()
        {
            Forget();
            base.OnLoadLevel();
        }

        private void Forget()
        {
            if ((object)storage != null)
            {
                Cells.Remove(storage);
            }

            if ((object)packing != null)
            {
                Cells.Remove(packing);
            }
        }

        internal void MoveAll(object data)
        {
            if (this == null || storage == null)
            {
                return; // demolished in the meantime
            }

            foreach (GameObject item in storage.items)
            {
                MoveToIntake(item);
            }
        }

        private void MoveToIntake(object data)
        {
            GameObject item = data as GameObject;
            if (storage == null || item == null || !item.TryGetComponent(out Pickupable pickupable) || pickupable.storage != storage)
            {
                return;
            }

            if (pickupable.cachedCell != cell)
            {
                // Whoever takes something aims at the item itself, so it lies where deliveries go in.
                Vector3 hatch = Grid.CellToPosCBC(cell, Grid.SceneLayer.Move);
                hatch.y += InfiniteBuilding.HatchHeight;
                item.transform.SetPosition(hatch);
                pickupable.UpdateCachedCell(cell);
            }
        }
    }
}
