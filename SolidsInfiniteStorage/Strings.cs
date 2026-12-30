namespace SolidsInfiniteStorage
{
    /// <summary>
    /// English base texts. The class names form the string keys, so they must stay as they are:
    /// STRINGS.BUILDINGS.PREFABS.[upper-case prefab ID].[NAME, DESC or EFFECT].
    /// Translations are in translations/[language code].po.
    /// </summary>
    public static class STRINGS
    {
        public static class BUILDINGS
        {
            public static class PREFABS
            {
                public static class SOLIDSINFINITESTORAGE
                {
                    public static LocString NAME = global::STRINGS.UI.FormatAsLink("Infinite Storage Bin", InfiniteStorageConfig.ID);

                    public static LocString DESC = "There is always room for one more boulder. Nobody has ever found the back wall.";

                    public static LocString EFFECT = "Stores a practically unlimited amount of the "
                        + global::STRINGS.UI.FormatAsLink("Solid", "ELEMENTS_SOLID")
                        + " materials of your choosing.\n\nDoes not accept food or critters.";
                }
            }
        }
    }
}
