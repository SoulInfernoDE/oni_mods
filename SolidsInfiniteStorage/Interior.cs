using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// What can be seen behind the glass: the liquid or carbon dioxide, always moving, and the goods, only while
    /// something is stored. It is a second animation behind the building, like the level of a tank in the game's own
    /// buildings, so it keeps moving while the hatch opens and closes.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class Interior : KMonoBehaviour
    {
        private static readonly KAnimHashedString Goods = new KAnimHashedString("goods");
        private static readonly KAnimHashedString Bottles = new KAnimHashedString("bottles");
        private static readonly KAnimHashedString BottlesInGoods = new KAnimHashedString("bottles_in_goods");

        private KBatchedAnimController inside;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.OnStorageChange, Compatibility.Guard(nameof(Interior), ShowGoods));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Compatibility.Run(nameof(Interior), () =>
            {
                inside = new MeterController(GetComponent<KBatchedAnimController>(), "inside_target", "inside",
                    Meter.Offset.Behind, Grid.SceneLayer.NoLayer, "inside_target").meterController;
                inside.Play("inside", KAnim.PlayMode.Loop);
                inside.gameObject.Subscribe((int)GameHashes.ControllerVisibilityChanged, Compatibility.Guard(nameof(Interior), Synchronise));
                Synchronise(null);
                ShowGoods(null); // a loaded storage is already filled
            });
        }

        /// <summary>
        /// All storages show the same moment, so the surface runs on from one to the next without a step. Animations
        /// stand still while they are out of view, that is why this is repeated whenever one comes back.
        /// </summary>
        private void Synchronise(object data)
        {
            if (inside != null && inside.CurrentAnim != null)
            {
                inside.SetElapsedTime(Time.time % inside.CurrentAnim.totalTime);
            }
        }

        private void ShowGoods(object data)
        {
            if (inside == null)
            {
                return;
            }

            bool solids = false;
            bool bottles = false;
            foreach (GameObject item in GetComponent<Storage>().items)
            {
                if (item != null && item.TryGetComponent(out PrimaryElement element))
                {
                    // Food and seeds count as solid too.
                    bool bottled = element.Element.IsLiquid || element.Element.IsGas;
                    bottles |= bottled;
                    solids |= !bottled;
                    if (solids && bottles)
                    {
                        break;
                    }
                }
            }

            inside.SetSymbolVisiblity(Goods, solids);
            // Together with solids they stick out of the pile, in front of it they would hide it.
            inside.SetSymbolVisiblity(Bottles, bottles && !solids);
            inside.SetSymbolVisiblity(BottlesInGoods, bottles && solids);
        }
    }
}
