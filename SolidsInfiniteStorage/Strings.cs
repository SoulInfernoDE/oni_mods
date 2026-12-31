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
                    public static LocString NAME = global::STRINGS.UI.FormatAsLink("Infinite Storage Basin", InfiniteStorageConfig.ID);

                    public static LocString DESC = "There is always room for one more boulder. Nobody has ever found the bottom.";

                    public static LocString EFFECT = "Stores a practically unlimited amount of the "
                        + global::STRINGS.UI.FormatAsLink("Solid", "ELEMENTS_SOLID")
                        + " materials of your choosing.\n\nThe liquid keeps them from giving off gas and from melting.\n\nAlso takes bottled liquids and gases once you select them.\n\nConnects to adjacent infinite storages. Does not accept food or critters.";
                }

                public static class SOLIDSINFINITESTORAGEFOOD
                {
                    public static LocString NAME = global::STRINGS.UI.FormatAsLink("Infinite Food Chamber", InfiniteFoodStorageConfig.ID);

                    public static LocString DESC = "Cold, dark and full of carbon dioxide. The leftovers have never felt better.";

                    public static LocString EFFECT = "Stores a practically unlimited amount of "
                        + global::STRINGS.UI.FormatAsLink("Food", "FOOD")
                        + ".\n\nCold carbon dioxide keeps it from spoiling. Needs no power.\n\nConnects to adjacent infinite storages.";
                }
            }
        }
    }
}
