using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Espectro de sombra: patrulla, persigue al jugador y le quita corazones al tocarlo.
    /// </summary>
    public class ShadowWisp : MonoBehaviour
    {
        public Transform target;
        public float speed = 1.5f;
        public float chaseSpeed = 2.3f;
        public float chaseRange = 4.5f;
        public bool alwaysChase = false;
        public bool killable = false;
        public Vector2[] patrol;
        public System.Action<ShadowWisp> onKilled;

        private int wp;
        private float bobSeed;
        private SpriteRenderer sr;
        private Vector3 baseScale;

        private void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            if (GetComponent<Rigidbody2D>() == null)
            {
                Rigidbody2D rb = gameObject.AddComponent<Rigidbody2D>();
                rb.bodyType = RigidbodyType2D.Kinematic;
                rb.gravityScale = 0f;
            }
            baseScale = transform.localScale;
            bobSeed = Random.value * 10f;
        }

        private void Update()
        {
            Vector3 pos = transform.position;
            Vector3 dest = pos;
            float spd = speed;

            bool chase = false;
            if (target != null)
            {
                float d = Vector2.Distance(pos, target.position);
                chase = alwaysChase || d < chaseRange;
            }

            if (chase)
            {
                dest = target.position;
                spd = chaseSpeed;
            }
            else if (patrol != null && patrol.Length > 0)
            {
                dest = patrol[wp];
                if (Vector2.Distance(pos, dest) < 0.15f) wp = (wp + 1) % patrol.Length;
            }

            transform.position = Vector3.MoveTowards(pos, new Vector3(dest.x, dest.y, 0f), spd * Time.deltaTime);

            if (sr != null && Mathf.Abs(dest.x - pos.x) > 0.02f) sr.flipX = dest.x < pos.x;

            float s = 1f + Mathf.Sin(Time.time * 4f + bobSeed) * 0.07f;
            transform.localScale = new Vector3(baseScale.x * s, baseScale.y * (2f - s), baseScale.z);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            PlayerHealth ph = other.GetComponent<PlayerHealth>();
            if (ph != null) ph.Damage(transform.position);
        }

        public void Kill()
        {
            onKilled?.Invoke(this);
            SimpleParticleBurst.Spawn(transform.position, new Color(0.7f, 0.3f, 1f), 22);
            AudioManager.Instance?.PlayHitGood();
            Destroy(gameObject);
        }
    }
}
