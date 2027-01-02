using System.Collections.Generic;
using System.Linq;
using KSerialization;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The button "Fetch Container" of a storage: Duplicants bring a transport container, which is unpacked here.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class FetchContainer : KMonoBehaviour
    {
        [Serialize]
        private bool ordered;

        private Chore chore;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.RefreshUserMenu, Compatibility.Guard(nameof(FetchContainer), AddButton));
            Subscribe((int)GameHashes.OnStorageChange, Compatibility.Guard(nameof(FetchContainer), OnStored));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Compatibility.Run(nameof(FetchContainer), () =>
            {
                if (ordered)
                {
                    Order();
                }

                // A container that arrived right before the game was saved.
                GameScheduler.Instance.ScheduleNextGameTick("SolidsInfiniteStorage.FetchContainer", Compatibility.Guard(nameof(FetchContainer), Unpack));
            });
        }

        protected override void OnCleanUp()
        {
            chore?.Cancel("Storage removed");
            base.OnCleanUp();
        }

        private void AddButton(object data)
        {
            if (chore != null)
            {
                Add(STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.CANCELFETCHING, STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.CANCELFETCHING_TOOLTIP, Cancel);
            }
            else if (TransportContainer.ExistsFor(this))
            {
                Add(STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.FETCH, STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.FETCH_TOOLTIP, Order);
            }
        }

        private void Add(string text, string tooltip, System.Action onClick)
        {
            Game.Instance.userMenu.AddButton(gameObject, new KIconButtonMenu.ButtonInfo("action_bottler_delivery", text, () => Compatibility.Run(nameof(FetchContainer), onClick), tooltipText: tooltip));
        }

        internal void Order()
        {
            ordered = true;
            chore = new FetchChore(Db.Get().ChoreTypes.StorageFetch, GetComponent<Storage>(), TransportContainerConfig.Mass,
                new HashSet<Tag> { TransportContainer.KindFor(this) }, FetchChore.MatchCriteria.MatchID, Tag.Invalid,
                on_complete: Finished, operational_requirement: Operational.State.None);
        }

        private void Cancel()
        {
            ordered = false;
            chore.Cancel("Fetching cancelled");
            chore = null;
        }

        private void Finished(Chore finished)
        {
            ordered = false;
            chore = null;
        }

        private void OnStored(object data)
        {
            if (data is GameObject item && item != null && item.TryGetComponent(out TransportContainer _))
            {
                // Not right away: the game is still busy with this delivery.
                GameScheduler.Instance.ScheduleNextGameTick("SolidsInfiniteStorage.FetchContainer", Compatibility.Guard(nameof(FetchContainer), Unpack));
            }
        }

        private void Unpack(object data)
        {
            if (this == null)
            {
                return; // demolished in the meantime
            }

            Storage storage = GetComponent<Storage>();
            foreach (GameObject item in storage.items.Where(item => item != null && item.TryGetComponent(out TransportContainer _)).ToList())
            {
                storage.Drop(item);
                Storage contents = item.GetComponent<Storage>();
                if (storage.MassStored() + contents.MassStored() > storage.capacityKg)
                {
                    continue; // does not fit, stays closed next to the storage
                }

                // Select the goods first, or the storage would throw them out again.
                TreeFilterable filter = GetComponent<TreeFilterable>();
                HashSet<Tag> selected = new HashSet<Tag>(filter.GetTags());
                selected.UnionWith(contents.items.Where(pile => pile != null).Select(pile => pile.PrefabID()));
                filter.UpdateFilters(selected);

                TransportContainer.MoveContents(contents, storage);
                if (TryGetComponent(out Intake intake))
                {
                    intake.MoveAll(null);
                }

                Util.KDestroyGameObject(item);
            }
        }
    }
}
