using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Ordena sprites por altura (Y) para dar profundidad en vista top-down.
    /// </summary>
    public class YSort : MonoBehaviour
    {
        public float offset = 0f;
        public bool isStatic = false;
        private SpriteRenderer sr;

        private void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            Apply();
        }

        private void LateUpdate()
        {
            if (!isStatic) Apply();
        }

        private void Apply()
        {
            if (sr != null) sr.sortingOrder = -Mathf.RoundToInt((transform.position.y + offset) * 20f);
        }
    }
}
