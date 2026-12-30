using System;
using System.IO;

namespace SolidsInfiniteStorage
{
    /// <summary>
    /// Registers the English texts and replaces them with a translation if there is one.
    /// </summary>
    internal static class ModLocalization
    {
        private const string TranslationsFolder = "translations";

        internal static void Load()
        {
            // The order matters: register the texts, overwrite them, then publish the keys.
            Localization.RegisterForTranslation(typeof(STRINGS));
            LoadTranslation(Localization.GetLocale()?.Code);
            LocString.CreateLocStringKeys(typeof(STRINGS), null);
        }

        private static void LoadTranslation(string code)
        {
            string file = FindTranslation(code);
            if (file == null)
            {
                return; // English
            }

            try
            {
                Localization.OverloadStrings(Localization.LoadStringsFile(file, false));
            }
            catch (Exception e)
            {
                // A damaged translation must not keep the game from starting.
                Debug.LogWarning("[SolidsInfiniteStorage] Could not load " + file + ": " + e);
            }
        }

        /// <summary>
        /// Finds the file for a language code, for example "de" or "pt_BR". Language mods choose
        /// their codes freely, so upper and lower case, "-" and "_" are treated alike. Without
        /// an exact match, any file of the same base language is used ("pt" finds "pt_BR").
        /// </summary>
        private static string FindTranslation(string code)
        {
            string folder = Path.Combine(Mod.ContentPath, TranslationsFolder);
            if (string.IsNullOrEmpty(code) || !Directory.Exists(folder))
            {
                return null;
            }

            code = code.Replace('-', '_');
            string related = null;
            foreach (string file in Directory.GetFiles(folder, "*.po"))
            {
                string candidate = Path.GetFileNameWithoutExtension(file);
                if (candidate.Equals(code, StringComparison.OrdinalIgnoreCase))
                {
                    return file;
                }

                if (BaseLanguage(candidate).Equals(BaseLanguage(code), StringComparison.OrdinalIgnoreCase))
                {
                    related = file;
                }
            }

            return related;
        }

        private static string BaseLanguage(string code)
        {
            return code.Split('_')[0];
        }
    }
}
