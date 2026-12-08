using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Portal de salida del Nivel 1. Se desbloquea al completar las misiones guiadas.
    /// </summary>
    public class Level1Portal : MonoBehaviour
    {
        [SerializeField] private LevelStateController stateController;
        private bool unlocked;
        private SpriteRenderer sr;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            SetUnlocked(false);
        }

        public void Init(LevelStateController s)
        {
            stateController = s;
        }

        private void Update()
        {
            if (unlocked)
            {
                transform.Rotate(0f, 0f, 45f * Time.deltaTime);
            }
        }

        public void SetUnlocked(bool value)
        {
            unlocked = value;
            if (sr != null)
            {
                sr.color = value ? Color.white : new Color(0.5f, 0.5f, 0.5f, 0.35f);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!unlocked) return;
            if (other.GetComponent<PlayerTopDownController>() != null)
            {
                SimpleParticleBurst.Spawn(transform.position, Color.cyan, 24);
                stateController?.CompleteLevel();
            }
        }
    }
}
