using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level2
{
    /// <summary>
    /// Proyectil de maná: acierta objetivos, destruye espectros y se apaga contra los obstáculos.
    /// </summary>
    public class MagicProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 12f;
        [SerializeField] private float lifeTime = 2.5f;

        private Vector2 direction;
        private Level2Manager manager;
        private bool hitProcessed;

        public void Initialize(Vector2 dir, Level2Manager level2Manager)
        {
            direction = dir.normalized;
            manager = level2Manager;
            GlowPulse g = gameObject.AddComponent<GlowPulse>();
            g.color = new Color(0.4f, 0.9f, 1f);
            g.size = 1.1f;
            g.speed = 12f;
            g.minAlpha = 0.4f;
            g.maxAlpha = 0.7f;
            Destroy(gameObject, lifeTime);
        }

        private void Update()
        {
            transform.position += (Vector3)(direction * (speed * Time.deltaTime));
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hitProcessed) return;

            TargetConcept target = other.GetComponent<TargetConcept>();
            if (target != null)
            {
                hitProcessed = true;
                target.OnHitByPlayer(manager);
                Destroy(gameObject);
                return;
            }

            ShadowWisp wisp = other.GetComponent<ShadowWisp>();
            if (wisp != null)
            {
                hitProcessed = true;
                if (wisp.killable) wisp.Kill();
                Destroy(gameObject);
                return;
            }

            if (!other.isTrigger && other.GetComponent<MagicShooterController>() == null)
            {
                hitProcessed = true;
                SimpleParticleBurst.Spawn(transform.position, new Color(0.5f, 0.9f, 1f), 6);
                Destroy(gameObject);
            }
        }
    }
}
