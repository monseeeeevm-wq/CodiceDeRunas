using System.Collections;
using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Puerta rúnica: desaparece con un destello al abrirse.
    /// </summary>
    public class RuneGate : MonoBehaviour
    {
        public void Open()
        {
            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            SpriteRenderer sr = GetComponent<SpriteRenderer>();

            SimpleParticleBurst.Spawn(transform.position + Vector3.up * 1.2f, new Color(0.7f, 0.5f, 1f), 40);
            CameraShake.Shake(0.3f, 0.6f);

            float t = 0f;
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                if (sr != null) sr.color = new Color(1f, 1f, 1f, 1f - t / 1.2f);
                yield return null;
            }
            Destroy(gameObject);
        }
    }
}
