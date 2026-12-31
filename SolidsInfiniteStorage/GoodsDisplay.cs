namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Shows the goods behind the glass only while there is something in the storage.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class GoodsDisplay : KMonoBehaviour
    {
        private static readonly KAnimHashedString Goods = new KAnimHashedString("goods");

        private bool? shown;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.OnStorageChange, Refresh);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Refresh(null); // a loaded storage is already filled
        }

        private void Refresh(object data)
        {
            bool filled = !GetComponent<Storage>().IsEmpty();
            if (shown != filled)
            {
                shown = filled;
                GetComponent<KBatchedAnimController>().SetSymbolVisiblity(Goods, filled);
            }
        }
    }
}
