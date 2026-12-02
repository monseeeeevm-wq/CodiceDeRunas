using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Gestiona el guardado persistente de progreso y preferencias en PlayerPrefs.
    /// </summary>
    public static class SaveSystem
    {
        private const string KeyUnlockedLevel = "CDR_UnlockedLevel";
        private const string KeyHighScorePrefix = "CDR_HighScore_L";
        private const string KeyMusicVolume = "CDR_MusicVolume";
        private const string KeySfxVolume = "CDR_SfxVolume";

        public static int GetUnlockedLevel()
        {
            return Mathf.Clamp(PlayerPrefs.GetInt(KeyUnlockedLevel, 1), 1, 3);
        }

        public static void UnlockLevel(int levelIndex)
        {
            int current = GetUnlockedLevel();
            if (levelIndex > current && levelIndex <= 3)
            {
                PlayerPrefs.SetInt(KeyUnlockedLevel, levelIndex);
                PlayerPrefs.Save();
            }
        }

        public static int GetHighScore(int levelIndex)
        {
            return PlayerPrefs.GetInt(KeyHighScorePrefix + levelIndex, 0);
        }

        public static void SaveHighScore(int levelIndex, int score)
        {
            int best = GetHighScore(levelIndex);
            if (score > best)
            {
                PlayerPrefs.SetInt(KeyHighScorePrefix + levelIndex, score);
                PlayerPrefs.Save();
            }
        }

        public static int GetTotalHighScore()
        {
            return GetHighScore(1) + GetHighScore(2) + GetHighScore(3);
        }

        public static bool HasSavedProgress()
        {
            return PlayerPrefs.HasKey(KeyUnlockedLevel) || GetTotalHighScore() > 0;
        }

        public static float GetMusicVolume()
        {
            return PlayerPrefs.GetFloat(KeyMusicVolume, 0.7f);
        }

        public static void SetMusicVolume(float volume)
        {
            PlayerPrefs.SetFloat(KeyMusicVolume, Mathf.Clamp01(volume));
            PlayerPrefs.Save();
        }

        public static float GetSfxVolume()
        {
            return PlayerPrefs.GetFloat(KeySfxVolume, 0.85f);
        }

        public static void SetSfxVolume(float volume)
        {
            PlayerPrefs.SetFloat(KeySfxVolume, Mathf.Clamp01(volume));
            PlayerPrefs.Save();
        }

        public static void ResetProgress()
        {
            PlayerPrefs.DeleteKey(KeyUnlockedLevel);
            for (int i = 1; i <= 3; i++)
            {
                PlayerPrefs.DeleteKey(KeyHighScorePrefix + i);
            }
            PlayerPrefs.Save();
        }
    }
}
