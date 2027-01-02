using System.Collections.Generic;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Cools everything in the food chamber down to -20 °C over time. All food of the game counts as deep frozen below
    /// -18 °C. The game's refrigerator leaves this to the simulation, but that ignores insulated items, and without
    /// insulation the cold would leak into the room. This uses the same formula, only for piles that are still warm:
    /// once everything is cold, nothing runs any more.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class Cooling : KMonoBehaviour, IGameObjectEffectDescriptor
    {
        private const float Temperature = 253.15f;

        /// <summary>As in the refrigerator, in kilograms of a material with heat capacity 1 per second.</summary>
        private const float Conductivity = 1000f;

        /// <summary>Piles of more than about 55 t would take several cycles, so they cool faster than that.</summary>
        private const float SlowestSeconds = 190f;

        private const float Interval = 1f;
        private const float CloseEnough = 0.05f;

        private readonly HashSet<PrimaryElement> warm = new HashSet<PrimaryElement>();
        private Storage storage;
        private SchedulerHandle next;
        private float lastStep;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            storage = GetComponent<Storage>();
            Subscribe((int)GameHashes.OnStorageChange, Compatibility.Guard(nameof(Cooling), Changed));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Compatibility.Run(nameof(Cooling), () =>
            {
                // Contents of a loaded save spawn after the building. They go on from the temperature they had.
                GameScheduler.Instance.ScheduleNextGameTick("SolidsInfiniteStorage.Cooling", Compatibility.Guard(nameof(Cooling), CheckAll));
            });
        }

        protected override void OnCleanUp()
        {
            next.ClearScheduler();
            base.OnCleanUp();
        }

        /// <summary>The line below "Effects" in the build menu, the database and the window of the building.</summary>
        public void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
        {
            SimulatedTemperatureAdjuster.CollectDescriptors(Temperature, descriptors);
        }

        private void Changed(object data)
        {
            GameObject item = data as GameObject;
            if (item == null || !item.TryGetComponent(out Pickupable pickupable))
            {
                CheckAll(null); // a whole container was unpacked, or the item is gone already
            }
            else if (pickupable.wasAbsorbed)
            {
                // It became part of a pile of its kind, which may be a little warmer now.
                foreach (GameObject pile in storage.items)
                {
                    if (pile != null && pile.PrefabID() == pickupable.KPrefabID.PrefabTag)
                    {
                        Check(pile);
                    }
                }
            }
            else if (pickupable.storage == storage)
            {
                Check(item); // new, or something was taken from it
            }
        }

        private void CheckAll(object data)
        {
            if (this == null || storage == null)
            {
                return; // demolished in the meantime
            }

            foreach (GameObject item in storage.items)
            {
                if (item != null)
                {
                    Check(item);
                }
            }
        }

        private void Check(GameObject item)
        {
            if (!item.TryGetComponent(out PrimaryElement pile))
            {
                return;
            }

            SetTemperature(pile, pile.Temperature); // insulates it again, see there
            if (Mathf.Abs(pile.Temperature - Temperature) > CloseEnough && warm.Add(pile) && warm.Count == 1)
            {
                lastStep = GameClock.Instance.GetTime();
                next = GameScheduler.Instance.Schedule("SolidsInfiniteStorage.Cooling", Interval, Compatibility.Guard(nameof(Cooling), Step));
            }
        }

        private void Step(object data)
        {
            next = default;
            float now = GameClock.Instance.GetTime();
            float seconds = now - lastStep;
            lastStep = now;
            warm.RemoveWhere(pile => !IsStillWarm(pile, seconds));
            if (warm.Count > 0)
            {
                next = GameScheduler.Instance.Schedule("SolidsInfiniteStorage.Cooling", Interval, Compatibility.Guard(nameof(Cooling), Step));
            }
        }

        private bool IsStillWarm(PrimaryElement pile, float seconds)
        {
            if (pile == null || !pile.TryGetComponent(out Pickupable pickupable) || pickupable.storage != storage)
            {
                return false; // taken out, with the temperature it has reached
            }

            float duration = Mathf.Clamp(pile.Mass * pile.Element.specificHeatCapacity / Conductivity, 0.01f, SlowestSeconds);
            float difference = (pile.Temperature - Temperature) * Mathf.Exp(-seconds / duration);
            bool done = Mathf.Abs(difference) <= CloseEnough;
            SetTemperature(pile, done ? Temperature : Temperature + difference);
            return !done;
        }

        private static void SetTemperature(PrimaryElement pile, float temperature)
        {
            pile.Temperature = temperature;
            // Every change of mass or temperature makes the game exchange heat with the room again, although the item
            // is insulated. Without heat capacity it does not, that is how the game itself insulates stored items.
            if (pile.TryGetComponent(out SimTemperatureTransfer transfer) && !transfer.enabled && Sim.IsValidHandle(transfer.SimHandle))
            {
                SimMessages.SetElementChunkData(transfer.SimHandle, temperature, 0f);
            }
        }
    }
}
