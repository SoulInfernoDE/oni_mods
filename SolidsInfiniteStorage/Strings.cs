namespace SolidsInfiniteStorage
{
    /// <summary>
    /// English base texts. The class names form the string keys, so they must stay as they are:
    /// STRINGS.BUILDINGS.PREFABS.[upper-case prefab ID].[NAME, DESC or EFFECT].
    /// Translations are in translations/[language code].po.
    /// </summary>
    public static class STRINGS
    {
        public static class ITEMS
        {
            public static class SOLIDSINFINITESTORAGECONTAINER
            {
                public static LocString NAME = "Transport Container";

                public static LocString DESC = "Holds the entire contents of an infinite storage. Nobody asks how.\n\nNothing in it can be used until it has been unpacked in an infinite storage.";
            }

            public static class SOLIDSINFINITESTORAGEFOODCONTAINER
            {
                public static LocString NAME = "Food Transport Container";

                public static LocString DESC = "Holds the entire contents of an infinite food chamber, still chilled.\n\nNothing in it can be used until it has been unpacked in an infinite food chamber.";
            }
        }

        public static class CREATURES
        {
            public static class MODIFIERS
            {
                public static class SOLIDSINFINITESTORAGE
                {
                    public static LocString RESTING = "Resting";

                    public static LocString RESTING_TOOLTIP = "This egg rests in an infinite storage. It loses no viability and does not hatch until it is taken out.";
                }
            }
        }

        public static class UI
        {
            public static class SOLIDSINFINITESTORAGE
            {
                public static LocString LIMITED = "This version of the mod does not fully fit this build of the game. What does not fit is switched off until the mod is updated.\n\nYour storages and everything in them are still there. You can keep playing and saving. Please do not turn off the mod.";

                public static LocString LOST = "This version of the mod does not fit this build of the game. Some of its storages or containers are missing.\n\nDo not save: what is in them would be lost for good. Quit the game before the next cycle begins, because it saves on its own then, and wait until the mod is updated.";
            }

            public static class USERMENUACTIONS
            {
                public static class SOLIDSINFINITESTORAGE
                {
                    public static LocString PACK = "Pack Contents";

                    public static LocString PACK_TOOLTIP = "A Duplicant packs everything in here into one transport container. Then this storage can be demolished without losing anything.\n\nNothing in the container can be used until it has been unpacked in another infinite storage of the same kind.";

                    public static LocString CANCELPACKING = "Cancel Packing";

                    public static LocString CANCELPACKING_TOOLTIP = "The contents stay in this storage.";

                    public static LocString FETCH = "Fetch Container";

                    public static LocString FETCH_TOOLTIP = "Duplicants bring a transport container here. It is unpacked right away, and its goods are selected in the filter.";

                    public static LocString CANCELFETCHING = "Cancel Fetching";

                    public static LocString CANCELFETCHING_TOOLTIP = "The transport container stays where it is.";
                }
            }
        }

        public static class BUILDINGS
        {
            public static class PREFABS
            {
                public static class SOLIDSINFINITESTORAGE
                {
                    public static LocString NAME = global::STRINGS.UI.FormatAsLink("Infinite Storage", InfiniteStorageConfig.ID);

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
