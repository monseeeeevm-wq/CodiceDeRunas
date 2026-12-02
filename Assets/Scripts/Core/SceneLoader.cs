using UnityEngine;
using UnityEngine.SceneManagement;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Centraliza los nombres de escenas y la navegación entre niveles y menús.
    /// </summary>
    public static class SceneLoader
    {
        public const string SplashScene = "SplashScene";
        public const string MainMenuScene = "MainMenuScene";
        public const string Level1Scene = "Level1_Exploracion";
        public const string Level2Scene = "Level2_ZonaDeFuego";
        public const string Level3Scene = "Level3_Puzzle";

        public static void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public static void LoadLevelByIndex(int levelIndex)
        {
            switch (levelIndex)
            {
                case 1:
                    LoadScene(Level1Scene);
                    break;
                case 2:
                    LoadScene(Level2Scene);
                    break;
                case 3:
                    LoadScene(Level3Scene);
                    break;
                default:
                    LoadScene(MainMenuScene);
                    break;
            }
        }

        public static void ReloadCurrentScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public static void QuitGame()
        {
            Application.Quit();
        }
    }
}
