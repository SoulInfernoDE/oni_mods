using System.Collections;
using UnityEngine;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Warns in every loaded colony when a storage or container could not even be created a second way. The game leaves
    /// out what it does not know, so saving would lose it for good. Not part of a building: that may be what is missing.
    /// </summary>
    internal sealed class LostNotice : MonoBehaviour
    {
        private const string Part = nameof(LostNotice);

        private IEnumerator Start()
        {
            while (true)
            {
                yield return new WaitUntil(InColony);
                yield return new WaitForSecondsRealtime(1f);
                Compatibility.Run(Part, () => KMod.Manager.Dialog(title: LimitedNotice.ModName, text: STRINGS.UI.SOLIDSINFINITESTORAGE.LOST));
                yield return new WaitWhile(InColony);
            }
        }

        private static bool InColony()
        {
            return Compatibility.Get(Part, () => Game.Instance != null && Game.Instance.GameStarted(), false);
        }
    }
}
