using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level3
{
    public enum RuneShape
    {
        Source,
        Sink,
        Straight,
        Corner,
        Tee
    }

    /// <summary>
    /// Pieza individual del circuito rúnico en Nivel 3.
    /// Permite rotar con clic izquierdo e intercambiar con clic derecho.
    /// </summary>
    public class RuneTile : MonoBehaviour
    {
        public int gridX;
        public int gridY;
        public RuneShape shape;
        public string stepLabel;
        public bool isLocked; // Fuente A y Destino B están fijos

        private int rotationSteps; // 0, 1, 2, 3 (x90 grados horario)
        private SpriteRenderer sr;
        private RuneCircuitManager manager;
        private Text labelText;

        private static readonly Color UnpoweredColor = new Color(0.65f, 0.7f, 0.85f, 1f);
        private static readonly Color PoweredColor = new Color(0.35f, 1f, 0.95f, 1f);
        private static readonly Color SelectedColor = new Color(1f, 0.85f, 0.35f, 1f);

        public void Initialize(int x, int y, RuneShape tileShape, string label, int initialRot, bool locked, Sprite sprite, RuneCircuitManager circuitManager)
        {
            gridX = x;
            gridY = y;
            shape = tileShape;
            stepLabel = label;
            isLocked = locked;
            manager = circuitManager;

            sr = GetComponent<SpriteRenderer>();
            if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 5;

            if (GetComponent<BoxCollider2D>() == null)
            {
                BoxCollider2D col = gameObject.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1.6f, 1.6f);
            }

            SetRotation(initialRot);
            EnsureLabel();
        }

        public bool isRelay;
        private SpriteRenderer relayGem;
        private float flashTimer;
        private bool lastPowered;

        public int RotationSteps { get { return rotationSteps; } }

        public void SetRelay(Sprite gem)
        {
            isRelay = true;
            GameObject g = new GameObject("RelayGem");
            g.transform.SetParent(transform, false);
            relayGem = g.AddComponent<SpriteRenderer>();
            relayGem.sprite = gem;
            relayGem.sortingOrder = 8;
            g.transform.localScale = Vector3.one * 0.8f;
            g.transform.rotation = Quaternion.identity;
            SetVisualState(false);
        }

        public void Flash() { flashTimer = 2f; }

        private void Update()
        {
            if (flashTimer > 0f)
            {
                flashTimer -= Time.deltaTime;
                if (sr != null) sr.color = Mathf.Sin(Time.time * 14f) > 0f ? SelectedColor : Color.white;
                if (flashTimer <= 0f) SetVisualState(lastPowered);
            }
        }

        public void SetRotation(int steps)
        {
            rotationSteps = ((steps % 4) + 4) % 4;
            transform.rotation = Quaternion.Euler(0f, 0f, -rotationSteps * 90f);
            if (labelText != null)
            {
                labelText.transform.rotation = Quaternion.identity;
            }
            if (relayGem != null) relayGem.transform.rotation = Quaternion.identity;
        }

        /// <summary>
        /// Devuelve qué lados están abiertos: [0]=Up, [1]=Right, [2]=Down, [3]=Left.
        /// </summary>
        public bool[] GetOpenings()
        {
            bool[] baseOpen;
            switch (shape)
            {
                case RuneShape.Source:
                    baseOpen = new[] { false, true, false, false }; // Sale por la derecha
                    break;
                case RuneShape.Sink:
                    baseOpen = new[] { false, false, false, true }; // Entra por la izquierda
                    break;
                case RuneShape.Straight:
                    baseOpen = new[] { false, true, false, true }; // Izquierda-Derecha
                    break;
                case RuneShape.Corner:
                    baseOpen = new[] { true, true, false, false }; // Arriba-Derecha
                    break;
                case RuneShape.Tee:
                    baseOpen = new[] { true, true, false, true }; // Izquierda-Arriba-Derecha
                    break;
                default:
                    baseOpen = new[] { false, false, false, false };
                    break;
            }

            bool[] rotated = new bool[4];
            for (int i = 0; i < 4; i++)
            {
                rotated[(i + rotationSteps) % 4] = baseOpen[i];
            }
            return rotated;
        }

        public void SetVisualState(bool powered, bool selected = false)
        {
            if (sr == null) return;
            lastPowered = powered;
            if (relayGem != null) relayGem.color = powered ? Color.white : new Color(0.4f, 0.4f, 0.55f, 1f);
            if (flashTimer > 0f) return;
            if (isLocked) { sr.color = Color.white; return; }
            if (selected) sr.color = SelectedColor;
            else sr.color = powered ? PoweredColor : UnpoweredColor;
        }

        private void OnMouseOver()
        {
            if (isLocked || manager == null) return;

            if (Input.GetMouseButtonDown(0))
            {
                SetRotation(rotationSteps + 1);
                AudioManager.Instance?.PlayRotate();
                manager.OnTileModified();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                manager.SelectTileForSwap(this);
            }
        }

        private void EnsureLabel()
        {
            if (string.IsNullOrEmpty(stepLabel)) return;

            GameObject canvasGo = new GameObject("StepCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvasGo.transform.localPosition = new Vector3(0f, -0.98f, 0f);
            Canvas c = canvasGo.AddComponent<Canvas>();
            c.renderMode = RenderMode.WorldSpace;
            c.sortingOrder = 15;
            RectTransform rt = canvasGo.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(200f, 50f);
            canvasGo.transform.localScale = Vector3.one * 0.01f;

            GameObject txtGo = new GameObject("StepText");
            txtGo.transform.SetParent(canvasGo.transform, false);
            labelText = txtGo.AddComponent<Text>();
            labelText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelText.fontSize = 24;
            labelText.alignment = TextAnchor.MiddleCenter;
            labelText.color = Color.white;
            labelText.text = stepLabel;
            labelText.horizontalOverflow = HorizontalWrapMode.Overflow;

            Outline outline = txtGo.AddComponent<Outline>();
            outline.effectColor = Color.black;
            outline.effectDistance = new Vector2(1.5f, -1.5f);
        }
    }
}
