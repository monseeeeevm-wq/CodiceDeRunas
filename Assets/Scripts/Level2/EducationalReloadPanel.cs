using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level2
{
    /// <summary>
    /// Mini-pausa educativa ("Recarga") al fallar un tiro: muestra la pista correcta.
    /// </summary>
    public class EducationalReloadPanel : MonoBehaviour
    {
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Text hintText;
        [SerializeField] private Button continueButton;

        public bool IsOpen { get; private set; }
        private System.Action onClosed;

        private void Awake()
        {
            if (panelRoot != null) panelRoot.SetActive(false);
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(Close);
            }
        }

        private void Update()
        {
            if (IsOpen && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
            {
                Close();
            }
        }

        public void Show(string hint, System.Action closedCallback)
        {
            IsOpen = true;
            onClosed = closedCallback;
            Time.timeScale = 0f;

            if (hintText != null) hintText.text = hint;
            if (panelRoot != null) panelRoot.SetActive(true);
        }

        public void Close()
        {
            if (!IsOpen) return;
            AudioManager.Instance?.PlayClick();
            IsOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
            Time.timeScale = 1f;
            onClosed?.Invoke();
        }
    }
}
