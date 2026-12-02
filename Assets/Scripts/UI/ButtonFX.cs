using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CodiceDeRunas.UI
{
    /// <summary>
    /// Animación de escala al pasar el mouse o presionar un botón. Funciona con el juego en pausa.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public float hoverScale = 1.06f;
        public float pressScale = 0.96f;

        private float target = 1f;
        private float current = 1f;
        private bool hovering;

        public void OnPointerEnter(PointerEventData e) { hovering = true; target = hoverScale; }
        public void OnPointerExit(PointerEventData e) { hovering = false; target = 1f; }
        public void OnPointerDown(PointerEventData e) { target = pressScale; }
        public void OnPointerUp(PointerEventData e) { target = hovering ? hoverScale : 1f; }

        private void OnEnable()
        {
            current = 1f;
            target = 1f;
            transform.localScale = Vector3.one;
        }

        private void Update()
        {
            current = Mathf.Lerp(current, target, 1f - Mathf.Exp(-16f * Time.unscaledDeltaTime));
            transform.localScale = Vector3.one * current;
        }
    }
}
