using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Reliquia de maná recolectable.
    /// </summary>
    public class RelicPickup : MonoBehaviour
    {
        public Level1Manager manager;
        private Vector3 start;
        private float seed;
        private bool taken;

        private void Start()
        {
            start = transform.position;
            seed = Random.value * 6f;
        }

        private void Update()
        {
            transform.position = start + new Vector3(0f, Mathf.Sin(Time.time * 2.5f + seed) * 0.12f, 0f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (taken || other.GetComponent<PlayerTopDownController>() == null) return;
            taken = true;
            AudioManager.Instance?.PlayCollect();
            SimpleParticleBurst.Spawn(transform.position, new Color(0.3f, 0.9f, 1f), 18);
            manager?.OnRelicCollected();
            Destroy(gameObject);
        }
    }
}
