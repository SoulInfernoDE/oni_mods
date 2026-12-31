using System.Collections.Generic;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace SoundSwitch
{
    /// <summary>
    /// The mod's options. PLib shows them in the Mods menu and stores them in
    /// mods/config/SoundSwitch/config.json. The [Option] texts are keys, see Strings.cs.
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    [ConfigFile("config.json", true, true)]
    public sealed class SoundSwitchConfig : IOptions
    {
        [Option("STRINGS.SOUNDSWITCH.OPTIONS.DISABLEHOVER.NAME", "STRINGS.SOUNDSWITCH.OPTIONS.DISABLEHOVER.TOOLTIP")]
        [JsonProperty]
        public bool DisableMouseoverSound { get; set; } = true;

        /// <summary>
        /// Silence wins over <see cref="ReplaceClickWithMouseover"/>.
        /// </summary>
        [Option("STRINGS.SOUNDSWITCH.OPTIONS.DISABLECLICK.NAME", "STRINGS.SOUNDSWITCH.OPTIONS.DISABLECLICK.TOOLTIP")]
        [JsonProperty]
        public bool DisableClickSound { get; set; } = false;

        [Option("STRINGS.SOUNDSWITCH.OPTIONS.REPLACECLICK.NAME", "STRINGS.SOUNDSWITCH.OPTIONS.REPLACECLICK.TOOLTIP")]
        [JsonProperty]
        public bool ReplaceClickWithMouseover { get; set; } = true;

        public IEnumerable<IOptionsEntry> CreateOptions()
        {
            return new IOptionsEntry[0]; // no options besides the properties above
        }

        /// <summary>
        /// Called by PLib on the object it has just saved. Makes the change take effect at once.
        /// </summary>
        public void OnOptionsChanged()
        {
            SoundSwitchMod.Settings = this;
        }
    }
}
