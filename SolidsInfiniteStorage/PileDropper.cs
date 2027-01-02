using System.Collections.Generic;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Empties the storage when the building is destroyed. The game would do that itself, but it
    /// adds up all remaining piles after each one it drops, which takes three seconds with 3,000
    /// piles. This hands the piles to the game's own drop code one at a time, ten times as fast.
    /// It has to subscribe before <see cref="Storage"/>, which reacts to the same event: add it to the
    /// building first and do not reference Storage with [MyCmpReq], that would initialise it early.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class PileDropper : KMonoBehaviour
    {
        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.QueueDestroyObject, Compatibility.Guard(nameof(PileDropper), DropPiles));
        }

        private void DropPiles(object data)
        {
            Storage storage = GetComponent<Storage>();
            List<GameObject> piles = storage.items;
            List<GameObject> single = new List<GameObject>(1);
            int next = 0;
            try
            {
                storage.items = single;
                while (next < piles.Count)
                {
                    single.Clear();
                    single.Add(piles[next]);
                    next++;
                    // The game would open canisters here. With this much gas that could ruin a whole colony.
                    storage.DropAll(vent_gas: false);
                }
            }
            finally
            {
                // Empty by now. After an error the game drops the rest right afterwards.
                storage.items = piles.GetRange(next, piles.Count - next);
            }
        }
    }
}
