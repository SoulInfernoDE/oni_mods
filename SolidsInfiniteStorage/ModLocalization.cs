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
        /// Finds the file for a language code, for example "pt_BR" or "de". A regional code
        /// without a file of its own falls back to its base language.
        /// </summary>
        private static string FindTranslation(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            code = code.Replace('-', '_');
            string folder = Path.Combine(Mod.ContentPath, TranslationsFolder);
            foreach (string candidate in new[] { code, code.Split('_')[0] })
            {
                string file = Path.Combine(folder, candidate + ".po");
                if (File.Exists(file))
                {
                    return file;
                }
            }

            return null;
        }
    }
}
