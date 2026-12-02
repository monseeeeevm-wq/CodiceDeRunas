using UnityEngine;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Cámara: sigue al jugador con suavidad (opcional) y tiembla con los impactos.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake instance;

        private Vector3 basePos;
        private float magnitude;
        private float duration = 0.01f;
        private float timeLeft;

        private Transform target;
        private Vector2 minPos;
        private Vector2 maxPos;

        private void Awake()
        {
            instance = this;
            basePos = transform.position;
        }

        public static void Shake(float mag = 0.2f, float dur = 0.25f)
        {
            if (instance == null) return;
            instance.magnitude = mag;
            instance.duration = Mathf.Max(0.01f, dur);
            instance.timeLeft = dur;
        }

        public static void SetFollow(Transform t, Vector2 min, Vector2 max)
        {
            if (instance == null) return;
            instance.target = t;
            instance.minPos = min;
            instance.maxPos = max;
            if (t != null)
            {
                instance.basePos = new Vector3(
                    Mathf.Clamp(t.position.x, min.x, max.x),
                    Mathf.Clamp(t.position.y, min.y, max.y),
                    instance.basePos.z);
            }
        }

        private void LateUpdate()
        {
            if (target != null)
            {
                Vector3 goal = new Vector3(
                    Mathf.Clamp(target.position.x, minPos.x, maxPos.x),
                    Mathf.Clamp(target.position.y, minPos.y, maxPos.y),
                    basePos.z);
                basePos = Vector3.Lerp(basePos, goal, 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime));
            }

            Vector3 offset = Vector3.zero;
            if (timeLeft > 0f)
            {
                timeLeft -= Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(timeLeft / duration);
                Vector2 o = Random.insideUnitCircle * (magnitude * k);
                offset = new Vector3(o.x, o.y, 0f);
            }
            transform.position = basePos + offset;
        }
    }
}
