using UnityEngine;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Hace girar lentamente un elemento de UI (anillo rúnico decorativo).
    /// </summary>
    public class UIRotate : MonoBehaviour
    {
        public float degreesPerSecond = 6f;

        private void Update()
        {
            transform.Rotate(0f, 0f, degreesPerSecond * Time.unscaledDeltaTime);
        }
    }
}
