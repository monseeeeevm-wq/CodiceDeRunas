using UnityEngine;
using CodiceDeRunas.Core;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Movimiento 2D top-down del mago con teclado (WASD / Flechas), empuje y ralentización.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerTopDownController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private Vector2 minBounds = new Vector2(-8f, -4.2f);
        [SerializeField] private Vector2 maxBounds = new Vector2(8f, 4.2f);
        [SerializeField] private LevelStateController stateController;

        private Rigidbody2D rb;
        private SpriteRenderer spriteRenderer;
        private Vector2 moveInput;
        private Vector2 knock;
        private float slowTimer;
        private float bobTimer;
        private Vector3 baseScale;

        public float TotalDistanceMoved { get; private set; }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            spriteRenderer = GetComponent<SpriteRenderer>();
            baseScale = transform.localScale;
        }

        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
        }

        public void Knockback(Vector2 v) { knock = v; }
        public void ApplySlow(float seconds) { slowTimer = Mathf.Max(slowTimer, seconds); }

        private void Update()
        {
            if (slowTimer > 0f) slowTimer -= Time.deltaTime;

            if (stateController != null && stateController.CurrentState != GameState.Playing)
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
        }

        private void FixedUpdate()
        {
            float mult = slowTimer > 0f ? 0.5f : 1f;
            Vector2 prevPos = rb.position;
            Vector2 vel = moveInput * (moveSpeed * mult) + knock;
            knock = Vector2.Lerp(knock, Vector2.zero, 10f * Time.fixedDeltaTime);

            Vector2 nextPos = prevPos + vel * Time.fixedDeltaTime;
            nextPos.x = Mathf.Clamp(nextPos.x, minBounds.x, maxBounds.x);
            nextPos.y = Mathf.Clamp(nextPos.y, minBounds.y, maxBounds.y);

            rb.MovePosition(nextPos);
            TotalDistanceMoved += Vector2.Distance(prevPos, nextPos);
        }
    }
}
