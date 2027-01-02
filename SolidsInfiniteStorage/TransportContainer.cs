using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The two transport containers: one item each that holds the whole contents of a storage, however much that is.
    /// </summary>
    public sealed class TransportContainerConfig : IMultiEntityConfig
    {
        /// <summary>Prefab IDs. They are written to save files and must never change.</summary>
        public const string SolidsID = "SolidsInfiniteStorageContainer";
        public const string FoodID = "SolidsInfiniteStorageFoodContainer";

        /// <summary>Always the same, or nobody could carry it.</summary>
        internal const float Mass = 100f;

        public List<GameObject> CreatePrefabs()
        {
            // An exception here would keep the game from loading any item at all.
            List<GameObject> containers = new List<GameObject>();
            void Add(string id, System.Func<string> name, System.Func<string> description, string anim)
            {
                try
                {
                    containers.Add(Create(id, name, description, anim));
                }
                catch (System.Exception e)
                {
                    Compatibility.Lose("Container", e);
                }
            }

            Add(SolidsID, () => STRINGS.ITEMS.SOLIDSINFINITESTORAGECONTAINER.NAME, () => STRINGS.ITEMS.SOLIDSINFINITESTORAGECONTAINER.DESC, "solids_infinite_container_kanim");
            Add(FoodID, () => STRINGS.ITEMS.SOLIDSINFINITESTORAGEFOODCONTAINER.NAME, () => STRINGS.ITEMS.SOLIDSINFINITESTORAGEFOODCONTAINER.DESC, "solids_infinite_food_container_kanim");
            return containers;
        }

        private static GameObject Create(string id, System.Func<string> nameText, System.Func<string> descriptionText, string anim)
        {
            string name = Compatibility.Get("Name of the container", nameText, "Transport Container");
            string description = Compatibility.Get("Description of the container", descriptionText, "");
            KAnimFile picture = Compatibility.Get("Picture of the container", () => Assets.GetAnim(anim), null);
            if (picture == null)
            {
                picture = Resources.FindObjectsOfTypeAll<KAnimFile>().First(file => file.name == anim);
            }

            List<Tag> tags = Compatibility.Get("Tags of the container", () => new List<Tag>
            {
                GameTags.IgnoreMaterialCategory, // no regular storage takes it
                GameTags.Garbage, // a storage set to "Sweep Only" may fetch it too
            }, null);
            GameObject go = null;
            // With a second way, for the same reason as the buildings.
            if (!Compatibility.Run("Transport container", () => go = EntityTemplates.CreateLooseEntity(id, name, description, Mass, unitMass: true, picture, "object",
                Grid.SceneLayer.Ore, EntityTemplates.CollisionShape.RECTANGLE, 0.8f, 0.8f, isPickupable: true, additionalTags: tags)))
            {
                go = (GameObject)Compatibility.Call(typeof(EntityTemplates), "CreateLooseEntity", new Dictionary<string, object>
                {
                    ["id"] = id,
                    ["name"] = name,
                    ["desc"] = description,
                    ["mass"] = Mass,
                    ["unitMass"] = true,
                    ["anim"] = picture,
                    ["initialAnim"] = "object",
                    ["sceneLayer"] = Grid.SceneLayer.Ore,
                    ["collisionShape"] = EntityTemplates.CollisionShape.RECTANGLE,
                    ["width"] = 0.8f,
                    ["height"] = 0.8f,
                    ["isPickupable"] = true,
                    ["additionalTags"] = tags,
                });
            }

            Compatibility.Add(go, nameof(PileDropper)); // before Storage, see there
            Storage storage = Compatibility.Ensure<Storage>(go);
            Compatibility.Run("Capacity", () => storage.capacityKg = InfiniteBuilding.CapacityKg);
            Compatibility.Run("Protection of the contents", () => storage.SetDefaultStoredItemModifiers(Protection.Full()));
            Compatibility.Run("Contents in the window", () => storage.showInUI = true);
            Compatibility.Run("Locked contents", () => storage.allowItemRemoval = false); // nobody can use what is inside
            Compatibility.Run("Sweep Only", () => storage.allowSettingOnlyFetchMarkedItems = false);
            Compatibility.Add(go, nameof(TransportContainer));
            InfiniteBuilding.AddProtection(go);
            return go;
        }

        public void OnPrefabInit(GameObject go)
        {
        }

        public void OnSpawn(GameObject go)
        {
            Compatibility.Run("Whole container", () => go.GetComponent<Pickupable>().MinTakeAmount = true); // always as a whole
        }
    }

    [SkipSaveFileSerialization]
    public sealed class TransportContainer : KMonoBehaviour
    {
        private static readonly List<TransportContainer> All = new List<TransportContainer>();

        /// <summary>The kind of container that belongs to a storage.</summary>
        internal static Tag KindFor(Component storage)
        {
            return storage.PrefabID() == Ours.FoodChamber ? TransportContainerConfig.FoodID : TransportContainerConfig.SolidsID;
        }

        /// <summary>Whether a container for this storage exists on the same asteroid.</summary>
        internal static bool ExistsFor(KMonoBehaviour storage)
        {
            Tag kind = KindFor(storage);
            int world = storage.GetMyWorldId();
            return All.Exists(container => container != null && container.PrefabID() == kind && container.GetMyWorldId() == world);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            All.Add(this);
        }

        protected override void OnCleanUp()
        {
            All.Remove(this);
            base.OnCleanUp();
        }

        protected override void OnLoadLevel()
        {
            All.Remove(this);
            base.OnLoadLevel();
        }

        /// <summary>
        /// Moves everything from one storage to the other. The game would look through all piles again for each one
        /// it moves, which takes minutes with thousands of them. This hands them over one at a time instead.
        /// </summary>
        internal static void MoveContents(Storage from, Storage to)
        {
            CallOffPickups(from);
            List<GameObject> piles = from.items;
            List<GameObject> stored = to.items;
            List<GameObject> source = new List<GameObject>(1);
            List<GameObject> target = new List<GameObject>(1);
            int next = 0;
            try
            {
                from.items = source;
                to.items = target;
                while (next < piles.Count)
                {
                    GameObject pile = piles[next];
                    next++;
                    if (pile == null)
                    {
                        continue;
                    }

                    source.Clear();
                    source.Add(pile);
                    from.Transfer(pile, to, block_events: true, hide_popups: true);
                    stored.AddRange(target);
                    target.Clear();
                    pile.Trigger((int)GameHashes.OnStore, to); // blocked above together with the slow events
                }
            }
            finally
            {
                from.items = piles.GetRange(next, piles.Count - next);
                to.items = stored;
            }

            from.Trigger((int)GameHashes.OnStorageChange);
            to.Trigger((int)GameHashes.OnStorageChange);
        }

        /// <summary>
        /// Whoever is about to take something from this storage drops that errand and looks for a new one. They would
        /// follow their goods into the container otherwise and take them out there.
        /// </summary>
        private static void CallOffPickups(Storage storage)
        {
            List<Pickupable> reserved = storage.items.Where(pile => pile != null).Select(pile => pile.GetComponent<Pickupable>())
                .Where(pickupable => pickupable != null && pickupable.ReservedAmount > 0f).ToList();
            if (reserved.Count == 0)
            {
                return;
            }

            foreach (ChoreDriver driver in FindObjectsByType<ChoreDriver>(FindObjectsSortMode.None))
            {
                if (driver.TryGetComponent(out KPrefabID carrier) && reserved.Exists(pickupable => pickupable.FindReservedAmount(carrier.InstanceID) > 0f))
                {
                    driver.StopChore();
                }
            }
        }
    }
}
