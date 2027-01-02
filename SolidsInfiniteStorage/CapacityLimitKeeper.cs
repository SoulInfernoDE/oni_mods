namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Keeps the capacity limit of the infinite storage when settings are copied to it. A regular
    /// bin would otherwise pass on its 20 t. Filters and priority are still copied.
    /// Must be added before <see cref="StorageLocker"/>: handlers run in the order in which they
    /// subscribe, so one runs before the game copies the limit and the other one after it.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class CapacityLimitKeeper : KMonoBehaviour
    {
        private float limit;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.CopySettings, Compatibility.Guard(nameof(CapacityLimitKeeper), RememberLimit));
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Subscribe((int)GameHashes.CopySettings, Compatibility.Guard(nameof(CapacityLimitKeeper), RestoreLimit));
        }

        private void RememberLimit(object data)
        {
            limit = GetComponent<StorageLocker>().UserMaxCapacity;
        }

        private void RestoreLimit(object data)
        {
            GetComponent<StorageLocker>().UserMaxCapacity = limit;
        }
    }
}
