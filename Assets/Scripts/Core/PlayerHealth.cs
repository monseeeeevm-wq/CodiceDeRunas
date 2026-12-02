using UnityEngine;
using CodiceDeRunas.Level1;
using CodiceDeRunas.Level2;
using CodiceDeRunas.UI;

namespace CodiceDeRunas.Core
{
    /// <summary>
    /// Corazones del jugador: recibe daño, parpadea y activa Game Over al llegar a cero.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        public int Hearts { get; private set; }
        public int MaxHearts { get; private set; }

        [SerializeField] private float invulnerableTime = 1.4f;

        private LevelStateController state;
        private HUDController hud;
        private SpriteRenderer sr;
        private float invuln;

        public void Init(LevelStateController s, HUDController h, int max)
        {
            state = s;
            hud = h;
            MaxHearts = max;
            Hearts = max;
            sr = GetComponent<SpriteRenderer>();
            if (hud != null) hud.SetHearts(Hearts, MaxHearts);
        }

        private void Update()
        {
            if (invuln > 0f)
            {
                invuln -= Time.deltaTime;
                if (sr != null)
                {
                    float a = invuln > 0f ? (Mathf.Sin(Time.time * 40f) > 0f ? 1f : 0.3f) : 1f;
                    sr.color = new Color(1f, 1f, 1f, a);
                }
            }
        }

        public bool Damage(Vector2 sourcePos)
        {
            if (invuln > 0f) return false;
            if (state != null && state.CurrentState != GameState.Playing) return false;

            Hearts = Mathf.Max(0, Hearts - 1);
            invuln = invulnerableTime;
            hud?.SetHearts(Hearts, MaxHearts);

            AudioManager.Instance?.PlayHitBad();
            CameraShake.Shake(0.25f, 0.3f);
            SimpleParticleBurst.Spawn(transform.position, new Color(1f, 0.3f, 0.45f), 16);

            Vector2 dir = ((Vector2)transform.position - sourcePos).normalized;
            PlayerTopDownController mover = GetComponent<PlayerTopDownController>();
            if (mover != null)
            {
                mover.Knockback(dir * 7f);
            }
            else
            {
                MagicShooterController shooter = GetComponent<MagicShooterController>();
                if (shooter != null)
                {
                    shooter.Knockback(dir * 7f);
                }
            }

            if (Hearts <= 0)
            {
                state?.TriggerGameOver("Las sombras te alcanzaron. ¡Inténtalo de nuevo!");
            }
            return true;
        }
    }
}
