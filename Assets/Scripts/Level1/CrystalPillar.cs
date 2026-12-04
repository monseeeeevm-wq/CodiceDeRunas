using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Cristal Guía: se activa con E o Espacio estando cerca.
    /// </summary>
    public class CrystalPillar : MonoBehaviour
    {
        public Level1Manager manager;
        public Color litGlow = Color.cyan;
        public bool Active { get; private set; }
        private SpriteRenderer sr;
        private GlowPulse glowPulse;

        private void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            sr.color = new Color(0.55f, 0.55f, 0.7f, 1f);

            glowPulse = gameObject.AddComponent<GlowPulse>();
            glowPulse.color = litGlow;
            glowPulse.size = 2.4f;
            glowPulse.speed = 1.6f;
            glowPulse.minAlpha = 0.14f;
            glowPulse.maxAlpha = 0.3f;
        }

        public void Activate()
        {
            if (Active) return;
            Active = true;
            sr.color = Color.white;

            if (glowPulse == null) glowPulse = gameObject.AddComponent<GlowPulse>();
            glowPulse.color = litGlow;
            glowPulse.size = 3.8f;
            glowPulse.speed = 2.4f;
            glowPulse.minAlpha = 0.45f;
            glowPulse.maxAlpha = 0.85f;

            AudioManager.Instance?.PlayInteract();
            SimpleParticleBurst.Spawn(transform.position + Vector3.up * 0.8f, litGlow, 30);
            CameraShake.Shake(0.1f, 0.2f);
            manager?.OnCrystalActivated();
        }
    }
}
