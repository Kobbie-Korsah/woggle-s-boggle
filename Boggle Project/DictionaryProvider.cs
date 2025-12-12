using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Boggle_Project
{
    /// <summary>
    /// Loads and caches the dictionary so it is read only once per process.
    /// </summary>
    internal static class DictionaryProvider
    {
        private const int MinimumWordLength = 3;

        private static readonly Lazy<HashSet<string>> LazyWords =
            new Lazy<HashSet<string>>(LoadWords, isThreadSafe: true);

        public static HashSet<string> ValidWords => LazyWords.Value;

        private static HashSet<string> LoadWords()
        {
            var words = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string[] possiblePaths =
            {
                // Common locations to find the bundled dictionary file.
                "words.txt",
                Path.Combine(Application.StartupPath, "words.txt"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "words.txt"),
                Path.Combine(Directory.GetCurrentDirectory(), "words.txt"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\words.txt")
            };

            string dictionaryPath = possiblePaths.FirstOrDefault(File.Exists);
            if (dictionaryPath == null)
            {
                MessageBox.Show(
                    "words.txt file not found. Place it next to the .sln or the executable.",
                    "Dictionary Missing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return words;
            }

            try
            {
                foreach (string line in File.ReadLines(dictionaryPath))
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length >= MinimumWordLength)
                    {
                        words.Add(trimmed.ToUpperInvariant());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dictionary: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return words;
        }
    }
}
