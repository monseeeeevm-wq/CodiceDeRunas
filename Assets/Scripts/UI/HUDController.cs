using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Actualiza en tiempo real el HUD del nivel (corazones, puntaje, objetivo, info extra y tiempo).
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private LevelStateController stateController;
        [SerializeField] private Text scoreText;
        [SerializeField] private Text objectiveText;
        [SerializeField] private Text extraInfoText;
        [SerializeField] private Text timeText;
        [SerializeField] private Transform heartsContainer;
        [SerializeField] private Sprite heartFullSprite;
        [SerializeField] private Sprite heartEmptySprite;

        private readonly List<Image> heartIcons = new List<Image>();

        private void Start()
        {
            if (stateController != null)
            {
                stateController.OnScoreChanged += UpdateScore;
                UpdateScore(stateController.Score);
            }
        }

        private void OnDestroy()
        {
            if (stateController != null)
            {
                stateController.OnScoreChanged -= UpdateScore;
            }
        }

        private void Update()
        {
            if (stateController != null && timeText != null)
            {
                timeText.text = $"Tiempo: {LevelStateController.FormatTime(stateController.ElapsedTime)}";
            }
        }

        public void SetHearts(int current, int max)
        {
            if (heartsContainer == null) return;

            Sprite full = heartFullSprite != null ? heartFullSprite : SpriteLibrary.Get("heart_full");
            Sprite empty = heartEmptySprite != null ? heartEmptySprite : SpriteLibrary.Get("heart_empty");

            while (heartIcons.Count < max)
            {
                GameObject go = new GameObject($"Heart_{heartIcons.Count}");
                go.transform.SetParent(heartsContainer, false);
                RectTransform rt = go.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(36f, 36f);
                rt.anchoredPosition = new Vector2(heartIcons.Count * 40f, 0f);
                Image img = go.AddComponent<Image>();
                img.preserveAspect = true;
                heartIcons.Add(img);
            }

            for (int i = 0; i < heartIcons.Count; i++)
            {
                heartIcons[i].gameObject.SetActive(i < max);
                if (i < max)
                {
                    heartIcons[i].sprite = i < current ? full : empty;
                    heartIcons[i].color = Color.white;
                }
            }
        }

        public void UpdateScore(int newScore)
        {
            if (scoreText != null)
                scoreText.text = $"Puntaje: {newScore}";
        }

        public void SetObjectiveText(string message)
        {
            if (objectiveText != null)
                objectiveText.text = message;
        }

        public void SetExtraInfoText(string message)
        {
            if (extraInfoText != null)
                extraInfoText.text = message;
        }
    }
}
