using KSerialization;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The button "Pack Contents" of a storage: a Duplicant puts everything into one transport container.
    /// </summary>
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class PackContents : Workable
    {
        private const float Seconds = 10f;

        [Serialize]
        private bool ordered;

        private Chore chore;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Compatibility.Run(nameof(PackContents), () =>
            {
                SetOffsetTable(OffsetGroups.InvertedStandardTable);
                workerStatusItem = Db.Get().DuplicantStatusItems.Emptying;
                synchronizeAnims = false;
                SetWorkTime(Seconds);
                Subscribe((int)GameHashes.RefreshUserMenu, Compatibility.Guard(nameof(PackContents), AddButton));
            });
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Compatibility.Run(nameof(PackContents), () =>
            {
                if (ordered)
                {
                    Order();
                }
            });
        }

        public override Vector3 GetTargetPoint()
        {
            return Grid.CellToPosCCC(GetCell(), Grid.SceneLayer.Building);
        }

        private void AddButton(object data)
        {
            if (chore != null)
            {
                Add(STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.CANCELPACKING, STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.CANCELPACKING_TOOLTIP, Cancel);
            }
            else if (!GetComponent<Storage>().IsEmpty())
            {
                Add(STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.PACK, STRINGS.UI.USERMENUACTIONS.SOLIDSINFINITESTORAGE.PACK_TOOLTIP, Order);
            }
        }

        private void Add(string text, string tooltip, System.Action onClick)
        {
            Game.Instance.userMenu.AddButton(gameObject, new KIconButtonMenu.ButtonInfo("action_empty_contents", text, () => Compatibility.Run(nameof(PackContents), onClick), tooltipText: tooltip));
        }

        internal void Order()
        {
            ordered = true;
            chore = new WorkChore<PackContents>(Db.Get().ChoreTypes.EmptyStorage, this, only_when_operational: false);
        }

        private void Cancel()
        {
            ordered = false;
            chore.Cancel("Packing cancelled");
            chore = null;
            ShowProgressBar(false);
        }

        protected override void OnCompleteWork(WorkerBase worker)
        {
            base.OnCompleteWork(worker);
            Compatibility.Run(nameof(PackContents), Pack);
        }

        private void Pack()
        {
            ordered = false;
            chore = null;
            Storage storage = GetComponent<Storage>();
            if (storage.IsEmpty())
            {
                return;
            }

            GameObject container = GameUtil.KInstantiate(Assets.GetPrefab(TransportContainer.KindFor(this)),
                Grid.CellToPosCCC(GetCell(), Grid.SceneLayer.Ore), Grid.SceneLayer.Ore);
            container.SetActive(true);
            TransportContainer.MoveContents(storage, container.GetComponent<Storage>());
        }
    }
}
