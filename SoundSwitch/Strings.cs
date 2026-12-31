namespace SoundSwitch
{
    /// <summary>
    /// English base texts. The class names form the string keys used in SoundSwitchConfig,
    /// for example STRINGS.SOUNDSWITCH.OPTIONS.DISABLEHOVER.NAME, so they must stay as they are.
    /// Translations are in translations/[language code].po.
    /// </summary>
    public static class STRINGS
    {
        public static class SOUNDSWITCH
        {
            public static class OPTIONS
            {
                public static class DISABLEHOVER
                {
                    public static LocString NAME = "Turn off hover sound";
                    public static LocString TOOLTIP = "No sound when the mouse pointer moves over objects.";
                }

                public static class DISABLECLICK
                {
                    public static LocString NAME = "Turn off click sound";
                    public static LocString TOOLTIP = "No sound at all when you select an object. No replacement is played either.";
                }

                public static class REPLACECLICK
                {
                    public static LocString NAME = "Replace click sound with hover sound";
                    public static LocString TOOLTIP = "Plays the hover sound when you select an object. Has no effect while the click sound is turned off.";
                }
            }
        }
    }
}
