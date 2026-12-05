using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;
using CodiceDeRunas.UI;

namespace CodiceDeRunas.Level2
{
    [System.Serializable]
    public struct ConceptPrompt
    {
        public string label;
        public bool isCorrect;
        public string hint;
        public ConceptPrompt(string l, bool c, string h) { label = l; isCorrect = c; hint = h; }
    }

    /// <summary>
    /// Nivel 2 - Brecha de las Sombras: arena con 3 oleadas. Dispara solo a los conceptos
    /// verdaderos, esquiva o destruye espectros y recoge maná para no quedarte sin munición.
    /// </summary>
    public class Level2Manager : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private LevelStateController stateController;
        [SerializeField] private HUDController hud;
        [SerializeField] private EducationalReloadPanel reloadPanel;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private Transform player;
        [SerializeField] private Text bannerText;

        [Header("Sprites de Objetivos")]
        [SerializeField] private Sprite goodOrbSprite;
        [SerializeField] private Sprite badOrbSprite;

        private const int Waves = 3;
        private readonly int[] needed = { 4, 5, 6 };
        private readonly float[] wispInterval = { 7f, 5.5f, 4.5f };
        private readonly int[] wispMax = { 2, 3, 4 };
        private readonly float[] wispSpeed = { 1.7f, 2.1f, 2.5f };
        private const int MaxMistakes = 3;
        private const int AmmoPerWave = 14;

        private int wave;
        private int remainingAmmo;
        private int correctHits;
        private int mistakes;
        private bool transitioning;
        private float wispTimer;
        private float springTimer;
        private int pickupsAlive;

        private readonly List<GameObject> targets = new List<GameObject>();
        private readonly List<ShadowWisp> wisps = new List<ShadowWisp>();

        public bool IsEducationalPauseActive { get { return reloadPanel != null && reloadPanel.IsOpen; } }

        private static readonly ConceptPrompt[] Pool =
        {
            new ConceptPrompt("FPS = cuadros/seg", true, "Correcto: FPS mide los cuadros por segundo."),
            new ConceptPrompt("Collider = colisión", true, "Correcto: el Collider detecta choques."),
            new ConceptPrompt("Sprite = imagen 2D", true, "Correcto: un Sprite es una imagen 2D."),
            new ConceptPrompt("Vector3 = X, Y, Z", true, "Correcto: Vector3 tiene 3 coordenadas."),
            new ConceptPrompt("Update = cada frame", true, "Correcto: Update corre en cada frame."),
            new ConceptPrompt("Prefab = molde", true, "Correcto: un Prefab es un molde reutilizable."),
            new ConceptPrompt("Rigidbody = física", true, "Correcto: Rigidbody aplica física."),
            new ConceptPrompt("timeScale 0 = pausa", true, "Correcto: Time.timeScale = 0 pausa el juego."),
            new ConceptPrompt("1 Byte = 8 bits", true, "Correcto: un byte tiene 8 bits."),
            new ConceptPrompt("RGB = Rojo-Verde-Azul", true, "Correcto: RGB es Red, Green, Blue."),
            new ConceptPrompt("C# es un lenguaje", true, "Correcto: C# es un lenguaje de programación."),
            new ConceptPrompt("Git guarda versiones", true, "Correcto: Git guarda el historial de cambios."),
            new ConceptPrompt("Trigger no choca", true, "Correcto: un Trigger detecta sin bloquear."),
            new ConceptPrompt("Pixel = punto de color", true, "Correcto: un píxel es un punto de color."),
            new ConceptPrompt("AudioClip = sonido", true, "Correcto: un AudioClip contiene el sonido."),
            new ConceptPrompt("1 Byte = 2 bits", false, "Pista: 1 byte equivale a 8 bits."),
            new ConceptPrompt("Update corre 1 vez", false, "Pista: Update corre en cada frame."),
            new ConceptPrompt("Sprite = sonido", false, "Pista: un Sprite es una imagen 2D."),
            new ConceptPrompt("Vector2 tiene Z", false, "Pista: Vector2 solo tiene X e Y."),
            new ConceptPrompt("timeScale 0 acelera", false, "Pista: timeScale 0 pausa el tiempo."),
            new ConceptPrompt("RGB = Rojo-Amarillo", false, "Pista: RGB es Rojo, Verde y Azul."),
            new ConceptPrompt("Git borra tu código", false, "Pista: Git guarda versiones, no las borra."),
            new ConceptPrompt("Collider = música", false, "Pista: un Collider detecta colisiones."),
            new ConceptPrompt("C# es una imagen", false, "Pista: C# es un lenguaje de programación."),
            new ConceptPrompt("Loop infinito acelera", false, "Pista: un loop infinito congela el juego.")
        };

        private void Start()
        {
            BuildArena();
            health.Init(stateController, hud, 4);
            CameraShake.SetFollow(null, Vector2.zero, Vector2.zero);
            StartWave(0);
        }

        // ---------------------------------------------------------- arena
        private void BuildArena()
        {
            WorldKit.Ground("ground_cavern", new Vector2(26f, 16f));
            WorldKit.Walls(new Vector2(8.8f, 4.7f));

            // Borde de estalagmitas
            for (float x = -9.5f; x <= 9.5f; x += 2.3f)
            {
                WorldKit.Prop("stalagmite", new Vector2(x, 5.2f), 1.3f, 0.5f);
                WorldKit.Prop("stalagmite", new Vector2(x + 1.1f, -5.2f), 1.2f, 0.5f);
            }
            for (float y = -4.2f; y <= 4.2f; y += 2.4f)
            {
                WorldKit.Prop("stalagmite", new Vector2(-9.4f, y), 1.2f, 0.5f);
                WorldKit.Prop("stalagmite", new Vector2(9.4f, y + 0.6f), 1.2f, 0.5f);
            }

            // Obstáculos internos
            Vector2[] rocks = { new Vector2(-4.5f, 1.3f), new Vector2(4.2f, -1.2f), new Vector2(0f, 2.8f), new Vector2(-6f, -2.6f), new Vector2(6.3f, 2.8f) };
            foreach (Vector2 r in rocks) WorldKit.Prop("rock_dark", r, 1.2f, 0.65f, new Vector2(0f, 0.4f));
            WorldKit.Prop("stalagmite", new Vector2(2f, -2.8f), 1.1f, 0.5f);
            WorldKit.Prop("stalagmite", new Vector2(-2.2f, -0.5f), 1f, 0.5f);

            // Braseros en las esquinas
            Vector2[] braz = { new Vector2(-8f, 3.9f), new Vector2(8f, 3.9f), new Vector2(-8f, -3.7f), new Vector2(8f, -3.7f) };
            foreach (Vector2 b in braz)
            {
                GameObject g = WorldKit.Prop("brazier", b, 1f, 0.3f);
                GlowPulse gp = g.AddComponent<GlowPulse>();
                gp.color = new Color(1f, 0.6f, 0.25f);
                gp.size = 5f;
                gp.speed = 6f;
                gp.minAlpha = 0.18f;
                gp.maxAlpha = 0.4f;
            }
        }

        // ---------------------------------------------------------- oleadas
        private void StartWave(int w)
        {
            wave = w;
            correctHits = 0;
            remainingAmmo = AmmoPerWave;
            wispTimer = 2f;
            springTimer = 10f;
            transitioning = false;

            SpawnWaveTargets();
            UpdateHUD();
            StartCoroutine(Announce($"Oleada {wave + 1} de {Waves}", 2.2f));
        }

        private void SpawnWaveTargets()
        {
            List<ConceptPrompt> good = new List<ConceptPrompt>();
            List<ConceptPrompt> bad = new List<ConceptPrompt>();
            foreach (ConceptPrompt p in Pool) { if (p.isCorrect) good.Add(p); else bad.Add(p); }
            Shuffle(good);
            Shuffle(bad);

            int idx = 0;
            for (int i = 0; i < needed[wave] + 1; i++) SpawnTarget(good[i], idx++);
            for (int i = 0; i < 3 + wave; i++) SpawnTarget(bad[i], idx++);
        }

        private static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                T t = list[i]; list[i] = list[j]; list[j] = t;
            }
        }

        private void SpawnTarget(ConceptPrompt prompt, int index)
        {
            GameObject go = new GameObject($"Target_{index}");
            go.transform.position = new Vector3(Random.Range(-6.5f, 6.5f), Random.Range(-2.5f, 3.6f), 0f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 300;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.5f;

            TargetConcept tc = go.AddComponent<TargetConcept>();
            TargetBehavior beh = (TargetBehavior)(index % 3);
            float spd = 1.8f + wave * 0.5f + (index % 3) * 0.4f;
            tc.Configure(prompt.label, prompt.isCorrect, prompt.hint, beh, spd, prompt.isCorrect ? goodOrbSprite : badOrbSprite);

            GlowPulse glow = go.AddComponent<GlowPulse>();
            glow.color = prompt.isCorrect ? new Color(0.3f, 0.9f, 1f) : new Color(1f, 0.25f, 0.35f);
            glow.size = 1.9f;
            glow.speed = 3f;
            targets.Add(go);
        }

        private IEnumerator Announce(string text, float seconds)
        {
            if (bannerText == null) yield break;
            bannerText.text = text;
            yield return new WaitForSeconds(seconds);
            if (bannerText.text == text) bannerText.text = "";
        }

        // ---------------------------------------------------------- bucle
        private void Update()
        {
            if (stateController.CurrentState != GameState.Playing || transitioning) return;

            wispTimer -= Time.deltaTime;
            if (wispTimer <= 0f)
            {
                wispTimer = wispInterval[wave];
                wisps.RemoveAll(w => w == null);
                if (wisps.Count < wispMax[wave]) SpawnWisp();
            }

            springTimer -= Time.deltaTime;
            if (springTimer <= 0f)
            {
                springTimer = 9f;
                if (remainingAmmo <= 5 && pickupsAlive < 2) SpawnPickup(new Vector2(Random.Range(-7f, 7f), Random.Range(-3.5f, 3.5f)));
            }
        }

        private void SpawnWisp()
        {
            Vector2 pos;
            int side = Random.Range(0, 4);
            if (side == 0) pos = new Vector2(-8f, Random.Range(-3.5f, 3.5f));
            else if (side == 1) pos = new Vector2(8f, Random.Range(-3.5f, 3.5f));
            else if (side == 2) pos = new Vector2(Random.Range(-7f, 7f), 4f);
            else pos = new Vector2(Random.Range(-7f, 7f), -4f);

            GameObject w = new GameObject("ShadowWisp");
            w.transform.position = pos;
            SpriteRenderer sr = w.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Get("wisp_shadow");
            sr.sortingOrder = 310;
            CircleCollider2D col = w.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            ShadowWisp sw = w.AddComponent<ShadowWisp>();
            sw.target = player;
            sw.alwaysChase = true;
            sw.killable = true;
            sw.chaseSpeed = wispSpeed[wave];
            sw.onKilled = OnWispKilled;
            GlowPulse g = w.AddComponent<GlowPulse>();
            g.color = new Color(0.8f, 0.3f, 1f);
            g.size = 2.4f;
            g.speed = 2f;
            wisps.Add(sw);
        }

        private void OnWispKilled(ShadowWisp w)
        {
            stateController.AddScore(40);
            if (Random.value < 0.45f) SpawnPickup(w.transform.position);
        }

        private void SpawnPickup(Vector2 pos)
        {
            GameObject p = new GameObject("AmmoPickup");
            p.transform.position = new Vector3(Mathf.Clamp(pos.x, -7.5f, 7.5f), Mathf.Clamp(pos.y, -3.8f, 3.8f), 0f);
            SpriteRenderer sr = p.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Get("ammo_orb");
            sr.sortingOrder = 290;
            CircleCollider2D col = p.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            AmmoPickup ap = p.AddComponent<AmmoPickup>();
            ap.manager = this;
            pickupsAlive++;
        }

        public void PickupGone() { pickupsAlive = Mathf.Max(0, pickupsAlive - 1); }

        public void AddAmmo(int n)
        {
            remainingAmmo += n;
            UpdateHUD();
        }

        // ---------------------------------------------------------- reglas (llamadas por jugador/objetivos)
        public bool TryConsumeAmmo()
        {
            if (remainingAmmo <= 0)
            {
                if (bannerText != null) bannerText.text = "¡Sin maná! Recoge orbes rosas o destruye espectros.";
                return false;
            }
            remainingAmmo--;
            UpdateHUD();
            return true;
        }

        public void RegisterCorrectHit()
        {
            correctHits++;
            remainingAmmo += 2;
            stateController.AddScore(150);
            UpdateHUD();
            if (correctHits >= needed[wave]) StartCoroutine(WaveCleared());
        }

        public void RegisterWrongHit(string hint)
        {
            mistakes++;
            stateController.AddScore(-50);
            UpdateHUD();

            if (mistakes >= MaxMistakes)
            {
                stateController.TriggerGameOver("Demasiados disparos a conceptos erróneos.");
                return;
            }
            if (reloadPanel != null) reloadPanel.Show($"¡Recarga Educativa!\n{hint}", null);
        }

        private IEnumerator WaveCleared()
        {
            transitioning = true;
            stateController.AddScore(300 * (wave + 1));
            foreach (GameObject t in targets) if (t != null) Destroy(t);
            targets.Clear();
            foreach (ShadowWisp w in wisps) if (w != null) { SimpleParticleBurst.Spawn(w.transform.position, new Color(0.7f, 0.3f, 1f), 14); Destroy(w.gameObject); }
            wisps.Clear();
            AudioManager.Instance?.PlayEnergyFlow();

            if (wave >= Waves - 1)
            {
                if (bannerText != null) bannerText.text = "¡Brecha sellada!";
                yield return new WaitForSeconds(1.2f);
                stateController.CompleteLevel();
                yield break;
            }

            if (bannerText != null) bannerText.text = "¡Oleada superada!";
            yield return new WaitForSeconds(2f);
            StartWave(wave + 1);
        }

        private void UpdateHUD()
        {
            if (hud == null) return;
            hud.SetObjectiveText($"Oleada {wave + 1}/{Waves}  ·  Aciertos {correctHits}/{needed[wave]}  ·  Dispara a lo VERDADERO");
            hud.SetExtraInfoText($"Maná: {remainingAmmo}  ·  Errores {mistakes}/{MaxMistakes}");
        }
    }
}
