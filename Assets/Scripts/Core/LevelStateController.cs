using UnityEngine;
using UnityEngine.UI;

namespace CodiceDeRunas.Core
{
    public enum GameState
    {
        Playing,
        Paused,
        LevelComplete,
        GameOver
    }

    /// <summary>
    /// Controla los cuatro estados obligatorios de cada nivel:
    /// Jugar, Pausado, Fin del Nivel y Game Over.
    /// </summary>
    public class LevelStateController : MonoBehaviour
    {
        [Header("Configuración del Nivel")]
        [SerializeField] private int levelIndex = 1;
        [SerializeField] private string nextSceneName = SceneLoader.Level2Scene;

        [Header("Paneles de Estado")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject optionsSubPanel;
        [SerializeField] private GameObject levelCompletePanel;
        [SerializeField] private GameObject gameOverPanel;

        [Header("Textos de Fin de Nivel y Game Over")]
        [SerializeField] private Text completeScoreText;
        [SerializeField] private Text completeTimeText;
        [SerializeField] private Text completeBestScoreText;
        [SerializeField] private Text gameOverReasonText;
        [SerializeField] private Button nextLevelButton;

        public GameState CurrentState { get; private set; } = GameState.Playing;
        public int Score { get; private set; }
        public float ElapsedTime { get; private set; }

        public event System.Action<int> OnScoreChanged;
        public event System.Action<GameState> OnStateChanged;

        private void Start()
        {
            SetState(GameState.Playing);
            PlayLevelMusic();
        }

        private void Update()
        {
            if (CurrentState == GameState.Playing)
            {
                ElapsedTime += Time.deltaTime;
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (CurrentState == GameState.Playing)
                {
                    PauseGame();
                }
                else if (CurrentState == GameState.Paused)
                {
                    ResumeGame();
                }
            }
        }

        private void PlayLevelMusic()
        {
            if (AudioManager.Instance == null) return;
            if (levelIndex == 1) AudioManager.Instance.PlayMusic(AudioManager.Instance.bgmMenuExplore);
            else if (levelIndex == 2) AudioManager.Instance.PlayMusic(AudioManager.Instance.bgmAction);
            else AudioManager.Instance.PlayMusic(AudioManager.Instance.bgmPuzzle);
        }

        public void AddScore(int amount)
        {
            Score = Mathf.Max(0, Score + amount);
            OnScoreChanged?.Invoke(Score);
        }

        public void SetState(GameState newState)
        {
            CurrentState = newState;
            Time.timeScale = (newState == GameState.Playing) ? 1f : 0f;

            if (pausePanel != null) pausePanel.SetActive(newState == GameState.Paused);
            if (optionsSubPanel != null) optionsSubPanel.SetActive(false);
            if (levelCompletePanel != null) levelCompletePanel.SetActive(newState == GameState.LevelComplete);
            if (gameOverPanel != null) gameOverPanel.SetActive(newState == GameState.GameOver);

            OnStateChanged?.Invoke(newState);
        }

        public void PauseGame()
        {
            if (CurrentState != GameState.Playing) return;
            AudioManager.Instance?.PlayClick();
            SetState(GameState.Paused);
        }

        public void ResumeGame()
        {
            if (CurrentState != GameState.Paused) return;
            AudioManager.Instance?.PlayClick();
            SetState(GameState.Playing);
        }

        public void OpenOptionsInPause()
        {
            AudioManager.Instance?.PlayClick();
            if (optionsSubPanel != null) optionsSubPanel.SetActive(true);
        }

        public void CloseOptionsInPause()
        {
            AudioManager.Instance?.PlayClick();
            if (optionsSubPanel != null) optionsSubPanel.SetActive(false);
        }

        public void RestartLevel()
        {
            AudioManager.Instance?.PlayClick();
            SceneLoader.ReloadCurrentScene();
        }

        public void ReturnToMainMenu()
        {
            AudioManager.Instance?.PlayClick();
            SceneLoader.LoadScene(SceneLoader.MainMenuScene);
        }

        public void CompleteLevel()
        {
            if (CurrentState != GameState.Playing) return;

            SaveSystem.SaveHighScore(levelIndex, Score);
            if (levelIndex < 3)
            {
                SaveSystem.UnlockLevel(levelIndex + 1);
            }

            AudioManager.Instance?.PlayVictory();
            SetState(GameState.LevelComplete);

            if (completeScoreText != null)
                completeScoreText.text = $"Puntaje: {Score}";

            if (completeTimeText != null)
                completeTimeText.text = $"Tiempo: {FormatTime(ElapsedTime)}";

            if (completeBestScoreText != null)
                completeBestScoreText.text = $"Récord: {SaveSystem.GetHighScore(levelIndex)}";

            if (nextLevelButton != null)
                nextLevelButton.gameObject.SetActive(!string.IsNullOrEmpty(nextSceneName));
        }

        public void TriggerGameOver(string reason = "Has agotado tus oportunidades.")
        {
            if (CurrentState != GameState.Playing) return;

            AudioManager.Instance?.PlayGameOver();
            CameraShake.Shake(0.35f, 0.5f);
            SetState(GameState.GameOver);

            if (gameOverReasonText != null)
                gameOverReasonText.text = reason;
        }

        public void LoadNextLevel()
        {
            AudioManager.Instance?.PlayClick();
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneLoader.LoadScene(nextSceneName);
            }
            else
            {
                SceneLoader.LoadScene(SceneLoader.MainMenuScene);
            }
        }

        public static string FormatTime(float seconds)
        {
            int mins = Mathf.FloorToInt(seconds / 60f);
            int secs = Mathf.FloorToInt(seconds % 60f);
            return $"{mins:00}:{secs:00}";
        }
    }
}
