using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level2
{
    /// <summary>
    /// Orbe de maná que recarga munición al recogerlo.
    /// </summary>
    public class AmmoPickup : MonoBehaviour
    {
        public Level2Manager manager;
        public int amount = 3;
        private Vector3 start;
        private bool taken;
        private float life = 14f;

        private void Start() { start = transform.position; }

        private void Update()
        {
            transform.position = start + new Vector3(0f, Mathf.Sin(Time.time * 3f) * 0.12f, 0f);
            life -= Time.deltaTime;
            if (life < 3f) GetComponent<SpriteRenderer>().enabled = Mathf.Sin(Time.time * 20f) > 0f;
            if (life <= 0f) { manager?.PickupGone(); Destroy(gameObject); }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (taken || other.GetComponent<MagicShooterController>() == null) return;
            taken = true;
            AudioManager.Instance?.PlayCollect();
            SimpleParticleBurst.Spawn(transform.position, new Color(1f, 0.5f, 0.9f), 14);
            manager?.AddAmmo(amount);
            manager?.PickupGone();
            Destroy(gameObject);
        }
    }
}
