using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level2
{
    public enum TargetBehavior
    {
        PatrolHorizontal,
        DescendSlow,
        ZigZag
    }

    /// <summary>
    /// Objetivo en Nivel 2 con comportamiento programado y concepto/tarea evaluable.
    /// </summary>
    public class TargetConcept : MonoBehaviour
    {
        [Header("Datos del Concepto")]
        public string conceptLabel = "2 + 2 = 4";
        public bool isCorrectTarget = true;
        public string educationalHint = "Dispara solo a las afirmaciones o fórmulas verdaderas.";

        [Header("Comportamiento")]
        public TargetBehavior behavior = TargetBehavior.PatrolHorizontal;
        public float speed = 2.2f;
        public float horizontalLimit = 7.5f;

        private Vector3 startPos;
        private float direction = 1f;
        private float timeAlive;
        private Text worldLabel;

        public void Configure(string label, bool isCorrect, string hint, TargetBehavior beh, float moveSpeed, Sprite sprite)
        {
            conceptLabel = label;
            isCorrectTarget = isCorrect;
            educationalHint = hint;
            behavior = beh;
            speed = moveSpeed;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null && sprite != null) sr.sprite = sprite;

            EnsureWorldLabel();
            if (worldLabel != null) worldLabel.text = conceptLabel;
        }

        private void Start()
        {
            startPos = transform.position;
            EnsureWorldLabel();
            if (worldLabel != null) worldLabel.text = conceptLabel;
        }

        private void Update()
        {
            timeAlive += Time.deltaTime;

            switch (behavior)
            {
                case TargetBehavior.PatrolHorizontal:
                    transform.position += Vector3.right * (direction * speed * Time.deltaTime);
                    if (transform.position.x > horizontalLimit) direction = -1f;
                    else if (transform.position.x < -horizontalLimit) direction = 1f;
                    break;

                case TargetBehavior.DescendSlow:
                    transform.position += Vector3.down * (speed * 0.45f * Time.deltaTime);
                    if (transform.position.y < -4.5f)
                    {
                        transform.position = new Vector3(Random.Range(-horizontalLimit, horizontalLimit), 4.2f, 0f);
                    }
                    break;

                case TargetBehavior.ZigZag:
                    float x = startPos.x + Mathf.Sin(timeAlive * speed) * 2.5f;
                    float y = transform.position.y - (speed * 0.35f * Time.deltaTime);
                    if (y < -4.5f) y = 4.2f;
                    transform.position = new Vector3(Mathf.Clamp(x, -horizontalLimit, horizontalLimit), y, 0f);
                    break;
            }
        }

        public void OnHitByPlayer(Level2Manager manager)
        {
            if (isCorrectTarget)
            {
                AudioManager.Instance?.PlayHitGood();
                SimpleParticleBurst.Spawn(transform.position, Color.cyan, 16);
                manager?.RegisterCorrectHit();
                Destroy(gameObject);
            }
            else
            {
                AudioManager.Instance?.PlayHitBad();
                SimpleParticleBurst.Spawn(transform.position, Color.red, 22);
                CameraShake.Shake(0.25f, 0.3f);
                manager?.RegisterWrongHit(educationalHint);
                Destroy(gameObject);
            }
        }

        private void EnsureWorldLabel()
        {
            if (worldLabel != null) return;
            worldLabel = GetComponentInChildren<Text>();
            if (worldLabel != null) return;

            GameObject canvasGo = new GameObject("LabelCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.transform.localPosition = new Vector3(0f, 0.72f, 0f);
            Canvas c = canvasGo.AddComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            c.sortingOrder = 700;
            RectTransform rt = canvasGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(240f, 60f);
            canvasGo.transform.localScale = Vector3.one * 0.012f;

            GameObject txtGo = new GameObject("Label");
            txtGo.transform.SetParent(canvasGo.transform, false);
            worldLabel = txtGo.AddComponent<Text>();
            worldLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            worldLabel.fontSize = 26;
            worldLabel.alignment = TextAnchor.MiddleCenter;
            worldLabel.color = Color.white;
            worldLabel.horizontalOverflow = HorizontalWrapMode.Overflow;
            worldLabel.verticalOverflow = VerticalWrapMode.Overflow;

            Outline outline = txtGo.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }
    }
}
