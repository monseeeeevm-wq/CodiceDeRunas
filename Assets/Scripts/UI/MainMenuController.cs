using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Controla el Menú Principal: Jugar, Continuar, Opciones, Créditos y Salir.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Botones Principales")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Text progressSummaryText;

        [Header("Subpaneles")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private GameObject creditsPanel;

        private void Start()
        {
            Time.timeScale = 1f;
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMusic(AudioManager.Instance.bgmMenuExplore);
            }

            RefreshProgressUI();
            ShowMainPanel();
        }

        private void RefreshProgressUI()
        {
            int unlocked = SaveSystem.GetUnlockedLevel();
            int totalBest = SaveSystem.GetTotalHighScore();

            if (continueButton != null)
            {
                continueButton.interactable = SaveSystem.HasSavedProgress() || unlocked > 1;
            }

            if (progressSummaryText != null)
            {
                progressSummaryText.text = $"Nivel desbloqueado: {unlocked}/3  |  Puntaje máximo total: {totalBest}";
            }
        }

        public void OnPlayNewGame()
        {
            AudioManager.Instance?.PlayClick();
            SceneLoader.LoadLevelByIndex(1);
        }

        public void OnContinueGame()
        {
            AudioManager.Instance?.PlayClick();
            int unlocked = SaveSystem.GetUnlockedLevel();
            SceneLoader.LoadLevelByIndex(unlocked);
        }

        public void OnOpenOptions()
        {
            AudioManager.Instance?.PlayClick();
            if (mainPanel != null) mainPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(true);
            if (creditsPanel != null) creditsPanel.SetActive(false);
        }

        public void OnOpenCredits()
        {
            AudioManager.Instance?.PlayClick();
            if (mainPanel != null) mainPanel.SetActive(false);
            if (optionsPanel != null) optionsPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(true);
        }

        public void ShowMainPanel()
        {
            if (mainPanel != null) mainPanel.SetActive(true);
            if (optionsPanel != null) optionsPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
        }

        public void OnBackFromSubPanel()
        {
            AudioManager.Instance?.PlayClick();
            ShowMainPanel();
        }

        public void OnQuitGame()
        {
            AudioManager.Instance?.PlayClick();
            SceneLoader.QuitGame();
        }
    }
}
