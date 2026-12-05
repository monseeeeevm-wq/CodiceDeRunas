using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level2
{
    /// <summary>
    /// Controla al mago en Nivel 2: movimiento WASD/Flechas, empuje, apuntado con Mouse y disparo con munición limitada.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MagicShooterController : MonoBehaviour
    {
        [Header("Movimiento y Disparo")]
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private Vector2 minBounds = new Vector2(-8.2f, -4.2f);
        [SerializeField] private Vector2 maxBounds = new Vector2(8.2f, 4.2f);
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Sprite projectileSprite;
        [SerializeField] private float fireCooldown = 0.25f;

        [Header("Referencias")]
        [SerializeField] private LevelStateController stateController;
        [SerializeField] private Level2Manager level2Manager;

        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Camera mainCam;
        private Vector2 moveInput;
        private Vector2 knock;
        private float nextFireTime;
        private float bobTimer;
        private Vector3 baseScale;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            spriteRenderer = GetComponent<SpriteRenderer>();
            baseScale = transform.localScale;
            mainCam = Camera.main;
        }

        public void Knockback(Vector2 v)
        {
            knock = v;
        }

        private void Update()
        {
            if (stateController != null && stateController.CurrentState != GameState.Playing)
            {
                moveInput = Vector2.zero;
                return;
            }

            if (level2Manager != null && level2Manager.IsEducationalPauseActive)
            {
                moveInput = Vector2.zero;
                return;
            }

            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            moveInput = new Vector2(h, v).normalized;

            if (spriteRenderer != null && Mathf.Abs(h) > 0.05f)
            {
                spriteRenderer.flipX = h < 0f;
            }

            if (moveInput.sqrMagnitude > 0.01f)
            {
                bobTimer += Time.deltaTime * 12f;
                float stretch = 1f + Mathf.Sin(bobTimer) * 0.06f;
                transform.localScale = new Vector3(baseScale.x * stretch, baseScale.y * (2f - stretch), baseScale.z);
            }
            else
            {
                transform.localScale = Vector3.Lerp(transform.localScale, baseScale, Time.deltaTime * 10f);
            }

            if ((Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)) && Time.time >= nextFireTime)
            {
                TryShoot();
            }
        }

        private void FixedUpdate()
        {
            if (stateController != null && stateController.CurrentState != GameState.Playing)
                return;

            Vector2 vel = moveInput * moveSpeed + knock;
            knock = Vector2.Lerp(knock, Vector2.zero, 10f * Time.fixedDeltaTime);

            Vector2 next = rb.position + vel * Time.fixedDeltaTime;
            next.x = Mathf.Clamp(next.x, minBounds.x, maxBounds.x);
            next.y = Mathf.Clamp(next.y, minBounds.y, maxBounds.y);
            rb.MovePosition(next);
        }

        private void TryShoot()
        {
            if (level2Manager == null || !level2Manager.TryConsumeAmmo())
                return;

            nextFireTime = Time.time + fireCooldown;
            AudioManager.Instance?.PlayShoot();

            Vector2 dir = Vector2.up;
            if (mainCam != null)
            {
                Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
                mouseWorld.z = 0f;
                Vector2 toMouse = (mouseWorld - transform.position);
                if (toMouse.sqrMagnitude > 0.05f)
                {
                    dir = toMouse.normalized;
                }
            }

            GameObject projGo = projectilePrefab != null
                ? Instantiate(projectilePrefab, transform.position + (Vector3)(dir * 0.6f), Quaternion.identity)
                : CreateFallbackProjectile(transform.position + (Vector3)(dir * 0.6f));

            MagicProjectile proj = projGo.GetComponent<MagicProjectile>();
            if (proj == null) proj = projGo.AddComponent<MagicProjectile>();
            proj.Initialize(dir, level2Manager);
        }

        private GameObject CreateFallbackProjectile(Vector3 pos)
        {
            GameObject go = new GameObject("MagicProjectile");
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = projectileSprite;
            sr.sortingOrder = 550;
            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.25f;
            Rigidbody2D prb = go.AddComponent<Rigidbody2D>();
            prb.gravityScale = 0f;
            return go;
        }
    }
}
