using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Halo de luz que pulsa detrás del objeto. Se crea solo al iniciar.
    /// </summary>
    public class GlowPulse : MonoBehaviour
    {
        public Color color = new Color(0.4f, 0.9f, 1f, 1f);
        public float size = 2f;
        public float speed = 2f;
        public float minAlpha = 0.25f;
        public float maxAlpha = 0.55f;

        private SpriteRenderer glowRenderer;
        private SpriteRenderer parentRenderer;
        private float phase;

        private void Awake()
        {
            phase = Random.value * 6.28f;
            parentRenderer = GetComponent<SpriteRenderer>();

            GameObject go = new GameObject("Glow");
            go.transform.SetParent(transform, false);
            glowRenderer = go.AddComponent<SpriteRenderer>();
            glowRenderer.sprite = GlowSprite.Get();
            glowRenderer.sortingOrder = parentRenderer != null ? parentRenderer.sortingOrder - 1 : 0;
            glowRenderer.color = color;
        }

        private void Update()
        {
            float k = 0.5f + 0.5f * Mathf.Sin(Time.time * speed + phase);
            if (parentRenderer != null) glowRenderer.sortingOrder = parentRenderer.sortingOrder - 1;
            float a = Mathf.Lerp(minAlpha, maxAlpha, k);
            glowRenderer.color = new Color(color.r, color.g, color.b, a);

            float parentScale = Mathf.Max(0.01f, transform.lossyScale.x);
            float s = size * Mathf.Lerp(0.92f, 1.08f, k) / parentScale;
            glowRenderer.transform.localScale = Vector3.one * s;
        }
    }
}
