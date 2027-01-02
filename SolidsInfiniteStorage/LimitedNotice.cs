using System.Collections;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Tells the player once per start of the game if some parts of the mod stay off, see <see cref="Compatibility"/>.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class LimitedNotice : KMonoBehaviour
    {
        internal const string ModName = "Infinite Storage & Food Chamber";

        private static bool told;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            if (told || !Compatibility.IsLimited)
            {
                return;
            }

            told = true;
            Compatibility.Run(nameof(LimitedNotice), () => Game.Instance.StartCoroutine(Tell())); // not here: this building may be gone by then
        }

        private static IEnumerator Tell()
        {
            // Real time: the game is paused after loading, and its own clock stands still then.
            yield return new WaitForSecondsRealtime(1f);
            if (Compatibility.IsLost)
            {
                yield break; // LostNotice says something else
            }

            Compatibility.Run(nameof(LimitedNotice), () => KMod.Manager.Dialog(title: ModName, text: STRINGS.UI.SOLIDSINFINITESTORAGE.LIMITED));
        }
    }
}
