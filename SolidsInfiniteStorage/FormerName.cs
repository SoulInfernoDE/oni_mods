using System.Collections.Generic;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// The game saves the name of every storage, even if the player never changed it. Those built before version 1.4.0
    /// would therefore keep the former name of the building. Names given by the player are left alone.
    /// </summary>
    [SkipSaveFileSerialization]
    public sealed class FormerName : KMonoBehaviour
    {
        private static readonly HashSet<string> Names = new HashSet<string>
        {
            "Infinite Storage Basin", "Unendliches Lagerbecken", "Estanque de almacenamiento infinito", "Bassin de stockage infini",
            "無限収納水槽", "무한 저장 수조", "Tanque de armazenamento infinito", "Бесконечный резервуар-хранилище", "无限存储池",
        };

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Compatibility.Run(nameof(FormerName), () =>
            {
                UserNameable nameable = GetComponent<UserNameable>();
                if (!string.IsNullOrEmpty(nameable.savedName) && Names.Contains(global::STRINGS.UI.StripLinkFormatting(nameable.savedName)))
                {
                    nameable.SetName(GetComponent<Building>().Def.Name);
                }
            });
        }
    }
}
