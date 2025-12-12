
using System;

namespace Boggle_Project
{
    public static class GameSettings
    {
        // Game modes: track whether player chose single- or two-player flow
        public enum GameMode
        {
            SinglePlayer,
            TwoPlayer
        }

        // Difficulty presets the settings screen can apply
        public enum Difficulty
        {
            Easy,      // 60 seconds per round
            Medium,    // 30 seconds per round
            Hard,      // 15 seconds per round
            Custom     // User-defined
        }
        // Currently selected mode (used by menus and forms).
        public static GameMode CurrentGameMode { get; set; } = GameMode.SinglePlayer;

        // Currently selected difficulty preset.
        public static Difficulty CurrentDifficulty { get; set; } = Difficulty.Custom;

        // Round duration (seconds) configurable via preset or custom value
        private static int roundDurationSeconds = 15; // Default: 3 minutes
        public static int RoundDurationSeconds
        {
            get { return roundDurationSeconds; }
            set
            {
                if (value > 0)
                    roundDurationSeconds = value;
            }
        }

        // Total number of rounds for multiplayer sessions
        private static int totalRounds = 3; // Default: 3 rounds
        public static int TotalRounds
        {
            get { return totalRounds; }
            set
            {
                if (value > 0)
                    totalRounds = value;
            }
        }

        // Screenshot 8 (lines 42-80): ApplyDifficulty preset switch.
        // Apply difficulty preset
        public static void ApplyDifficulty(Difficulty diff)
        {
            CurrentDifficulty = diff;

            switch (diff)
            {
                case Difficulty.Easy:
                    RoundDurationSeconds = 60; // 60 seconds
                    TotalRounds = 3;
                    break;

                case Difficulty.Medium:
                    RoundDurationSeconds = 30; // 130 seconds
                    TotalRounds = 3;
                    break;

                case Difficulty.Hard:
                    RoundDurationSeconds = 15; // 15 seconds
                    TotalRounds = 3;
                    break;

                case Difficulty.Custom:
                    // Keep current custom settings
                    // (your original 3 minutes default, or whatever user sets)
                    break;
            }
        }

        // Screenshot 9 (lines 83-90): SetCustomSettings helper.
        // Set custom settings
        public static void SetCustomSettings(int secondsPerRound, int rounds)
        {
            // Mark difficulty as custom and apply both values.
            CurrentDifficulty = Difficulty.Custom;
            RoundDurationSeconds = secondsPerRound;
            TotalRounds = rounds;
        }

        // Reset to defaults
        public static void ResetToDefaults()
        {
            CurrentGameMode = GameMode.SinglePlayer;
            CurrentDifficulty = Difficulty.Custom;
            RoundDurationSeconds = 3 * 60; // Back to your original 3 minutes
            TotalRounds = 3;
        }
    }
}
