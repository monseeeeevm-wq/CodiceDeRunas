using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;
using CodiceDeRunas.UI;

namespace CodiceDeRunas.Level1
{
    /// <summary>
    /// Nivel 1 - Bosque de Luma: mundo grande con cámara que sigue al mago,
    /// hada guía, 3 cristales, 8 reliquias, sombras errantes, espinas y una puerta rúnica.
    /// </summary>
    public class Level1Manager : MonoBehaviour
    {
        [SerializeField] private LevelStateController stateController;
        [SerializeField] private HUDController hud;
        [SerializeField] private PlayerTopDownController player;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private Text bannerText;

        private const float HalfW = 20f;
        private const float HalfH = 11f;
        private const int CrystalsTotal = 3;
        private const int RelicsTotal = 8;
        private const int RelicsNeeded = 5;

        private enum Step { Move, Fairy, Crystals, Relics, Gate, Portal }
        private Step step = Step.Move;

        private int crystalsActive;
        private int relicsCollected;
        private int fairyLine;
        private bool gateOpened;

        private readonly List<CrystalPillar> crystals = new List<CrystalPillar>();
        private readonly List<Vector2> pois = new List<Vector2>();
        private Transform fairy;
        private Vector3 fairyHome;
        private RuneGate gate;
        private Level1Portal portal;

        private string overrideText = "";
        private float overrideTimer;

        private readonly string[] fairyLines =
        {
            "Hada Luma: ¡Por fin despiertas, aprendiz! Los Códices de Runas se dispersaron por el bosque... (E)",
            "Hada Luma: Tres Cristales Guía sellaron la Puerta Rúnica. Acércate a cada uno y presiona [E]. (E)",
            "Hada Luma: Reúne al menos 5 reliquias de maná. ¡Cuidado con las Sombras y las espinas que te frenan! (E)"
        };

        private float Lane(float x) { return 3f * Mathf.Sin(x * 0.25f); }

        private void Start()
        {
            BuildWorld();
            health.Init(stateController, hud, 5);
            RefreshHud();
        }

        // ---------------------------------------------------------------- mundo
        private bool Free(Vector2 p, float r)
        {
            foreach (Vector2 q in pois)
                if (Vector2.Distance(p, q) < r + 2.2f) return false;
            if (Mathf.Abs(p.y - Lane(p.x)) < 1.9f) return false;
            return true;
        }

        private void BuildWorld()
        {
            WorldKit.Ground("ground_forest", new Vector2(HalfW * 2f + 16f, HalfH * 2f + 16f));
            WorldKit.Walls(new Vector2(HalfW, HalfH));

            Vector2 startPos = new Vector2(-17.5f, Lane(-17.5f));
            Vector2 fairyPos = new Vector2(-14.8f, Lane(-14.8f) + 2.4f);
            Vector2[] crystalPos = { new Vector2(-8f, 5.8f), new Vector2(-3f, -7f), new Vector2(5.5f, 6.2f) };
            Vector2[] relicPos =
            {
                new Vector2(-12f, -4.5f), new Vector2(-9.5f, 1.5f), new Vector2(-6f, 8.5f), new Vector2(-1f, -2.5f),
                new Vector2(1.5f, 3.5f), new Vector2(3.5f, -8f), new Vector2(7.5f, -0.5f), new Vector2(8.5f, 7.5f)
            };
            Vector2[] thornPos = { new Vector2(-10.5f, 5f), new Vector2(-2f, 4f), new Vector2(6f, -4.5f), new Vector2(9f, 2.5f), new Vector2(-6f, -3.5f) };
            float gateY = Lane(12f);
            Vector2 gatePos = new Vector2(12f, gateY);
            Vector2 portalPos = new Vector2(17.2f, Lane(17.2f));

            pois.Add(startPos); pois.Add(fairyPos); pois.Add(gatePos); pois.Add(portalPos);
            pois.AddRange(crystalPos); pois.AddRange(relicPos); pois.AddRange(thornPos);

            System.Random rng = new System.Random(11);
            System.Func<float, float, float> R = (a, b) => (float)(a + rng.NextDouble() * (b - a));

            // Borde de árboles
            bool toggle = false;
            for (float x = -HalfW - 1f; x <= HalfW + 1f; x += 2.1f)
            {
                toggle = !toggle;
                WorldKit.Prop(toggle ? "tree_a" : "tree_b", new Vector2(x + R(-0.3f, 0.3f), HalfH + 0.4f + R(0f, 0.8f)), R(1.1f, 1.4f), 0.5f);
                WorldKit.Prop(toggle ? "tree_b" : "tree_a", new Vector2(x + R(-0.3f, 0.3f), -HalfH - 0.2f + R(-0.2f, 0.6f)), R(1.1f, 1.4f), 0.5f);
            }
            for (float y = -HalfH + 1.5f; y <= HalfH - 0.5f; y += 2.1f)
            {
                toggle = !toggle;
                WorldKit.Prop(toggle ? "tree_a" : "tree_b", new Vector2(-HalfW - 0.2f + R(-0.2f, 0.4f), y), R(1.1f, 1.4f), 0.5f);
                WorldKit.Prop(toggle ? "tree_b" : "tree_a", new Vector2(HalfW + 0.2f + R(-0.4f, 0.2f), y), R(1.1f, 1.4f), 0.5f);
            }

            // Muro de la puerta (x = 12)
            toggle = false;
            for (float y = -HalfH; y <= HalfH + 0.5f; y += 1.7f)
            {
                if (Mathf.Abs(y - gateY) < 2.3f) continue;
                toggle = !toggle;
                if (toggle) WorldKit.Prop("rock", new Vector2(12f + R(-0.2f, 0.2f), y), 1.5f, 0.75f, new Vector2(0f, 0.4f));
                else WorldKit.Prop("tree_b", new Vector2(12f + R(-0.2f, 0.2f), y), 1.2f, 0.5f);
            }

            // Árboles dispersos
            List<Vector2> placed = new List<Vector2>();
            for (int i = 0; i < 160 && placed.Count < 48; i++)
            {
                Vector2 p = new Vector2(R(-HalfW + 2f, HalfW - 2f), R(-HalfH + 2f, HalfH - 2f));
                if (Mathf.Abs(p.x - 12f) < 2f) continue;
                if (!Free(p, 0.9f)) continue;
                bool ok = true;
                foreach (Vector2 q in placed) if (Vector2.Distance(p, q) < 2.3f) { ok = false; break; }
                if (!ok) continue;
                placed.Add(p);
                WorldKit.Prop(rng.NextDouble() > 0.5 ? "tree_a" : "tree_b", p, R(0.9f, 1.3f), 0.5f);
            }

            // Arbustos, rocas, hongos y flores
            for (int i = 0; i < 200; i++)
            {
                Vector2 p = new Vector2(R(-HalfW + 1.5f, HalfW - 1.5f), R(-HalfH + 1.5f, HalfH - 1.5f));
                if (Mathf.Abs(p.x - 12f) < 1.6f) continue;
                bool nearPoi = false;
                foreach (Vector2 q in pois) if (Vector2.Distance(p, q) < 1.6f) { nearPoi = true; break; }
                if (nearPoi) continue;
                bool onLane = Mathf.Abs(p.y - Lane(p.x)) < 1.0f;
                float k = (float)rng.NextDouble();
                if (k < 0.18f && !onLane) WorldKit.Prop("bush", p, R(0.8f, 1.2f), 0.4f, new Vector2(0f, 0.35f));
                else if (k < 0.28f && !onLane) WorldKit.Prop("rock", p, R(0.6f, 1f), 0.5f, new Vector2(0f, 0.35f));
                else if (k < 0.5f) WorldKit.Prop("mushrooms", p, R(0.8f, 1.2f));
                else WorldKit.Prop("flowers", p, R(0.8f, 1.3f));
            }

            // Puerta rúnica
            GameObject gateGo = WorldKit.Prop("rune_gate", new Vector2(gatePos.x, gatePos.y - 1.3f), 1.1f);
            BoxCollider2D gc = gateGo.AddComponent<BoxCollider2D>();
            gc.size = new Vector2(1.0f, 3.8f);
            gc.offset = new Vector2(0f, 1.3f);
            gate = gateGo.AddComponent<RuneGate>();
            AddGlow(gateGo, new Color(0.65f, 0.4f, 1f), 4.2f, 1.6f);

            // Portal
            GameObject portalGo = new GameObject("PortalRune");
            portalGo.transform.position = portalPos;
            SpriteRenderer psr = portalGo.AddComponent<SpriteRenderer>();
            psr.sprite = SpriteLibrary.Get("portal_rune");
            psr.sortingOrder = -900;
            CircleCollider2D pc = portalGo.AddComponent<CircleCollider2D>();
            pc.isTrigger = true;
            pc.radius = 0.7f;
            portal = portalGo.AddComponent<Level1Portal>();
            portal.Init(stateController);
            AddGlow(portalGo, new Color(0.6f, 0.4f, 1f), 4.2f, 1.5f);

            // Cristales Guía
            Color[] glows = { new Color(0.35f, 0.9f, 1f), new Color(1f, 0.45f, 0.85f), new Color(1f, 0.85f, 0.3f) };
            string[] names = { "crystal_cyan", "crystal_pink", "crystal_gold" };
            for (int i = 0; i < CrystalsTotal; i++)
            {
                GameObject c = WorldKit.Prop(names[i], crystalPos[i], 1.1f, 0.55f, new Vector2(0f, 0.4f));
                CrystalPillar cp = c.AddComponent<CrystalPillar>();
                cp.manager = this;
                cp.litGlow = glows[i];
                crystals.Add(cp);
            }

            // Reliquias
            foreach (Vector2 rp in relicPos)
            {
                GameObject r = new GameObject("Relic");
                r.transform.position = rp;
                SpriteRenderer rsr = r.AddComponent<SpriteRenderer>();
                rsr.sprite = SpriteLibrary.Get("relic_mana");
                rsr.sortingOrder = 400;
                CircleCollider2D rc = r.AddComponent<CircleCollider2D>();
                rc.isTrigger = true;
                rc.radius = 0.5f;
                RelicPickup rpk = r.AddComponent<RelicPickup>();
                rpk.manager = this;
                AddGlow(r, new Color(0.35f, 0.9f, 1f), 1.6f, 3f);
            }

            // Espinas
            foreach (Vector2 tp in thornPos)
            {
                GameObject t = WorldKit.Prop("thorns", tp, 1.3f);
                CircleCollider2D tc = t.AddComponent<CircleCollider2D>();
                tc.isTrigger = true;
                tc.radius = 0.95f;
                tc.offset = new Vector2(0f, 0.6f);
                t.AddComponent<ThornPatch>();
            }

            // Sombras errantes
            SpawnWisp(new Vector2(-10f, -1f), new Vector2(-10f, 5f), 1.3f, 4f);
            SpawnWisp(new Vector2(-2f, -4f), new Vector2(3f, -4f), 1.4f, 4f);
            SpawnWisp(new Vector2(1f, 6f), new Vector2(6f, 3f), 1.4f, 5f);
            SpawnWisp(new Vector2(7f, -5f), new Vector2(7f, 1f), 1.5f, 4.5f);
            SpawnWisp(new Vector2(-6f, 7.5f), new Vector2(-1f, 8f), 1.3f, 4f);
            SpawnWisp(new Vector2(8.5f, 3f), new Vector2(10f, -3f), 1.5f, 4.5f);

            // Hada Luma
            GameObject f = new GameObject("FairyLuma");
            f.transform.position = fairyPos;
            SpriteRenderer fsr = f.AddComponent<SpriteRenderer>();
            fsr.sprite = SpriteLibrary.Get("fairy");
            fsr.sortingOrder = 450;
            AddGlow(f, new Color(1f, 0.9f, 0.55f), 2.6f, 3f);
            fairy = f.transform;
            fairyHome = fairyPos;

            // Jugador y cámara
            player.SetBounds(new Vector2(-HalfW + 1f, -HalfH + 1f), new Vector2(HalfW - 1f, HalfH - 1f));
            player.transform.position = startPos;
            player.GetComponent<Rigidbody2D>().position = startPos;
            CameraShake.SetFollow(player.transform, new Vector2(-(HalfW - 8.9f), -(HalfH - 5f)), new Vector2(HalfW - 8.9f, HalfH - 5f));
        }

        private void SpawnWisp(Vector2 a, Vector2 b, float spd, float range)
        {
            GameObject w = new GameObject("ShadowWisp");
            w.transform.position = a;
            SpriteRenderer sr = w.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteLibrary.Get("wisp_shadow");
            YSort ys = w.AddComponent<YSort>();
            ys.offset = 0f;
            CircleCollider2D col = w.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.4f;
            ShadowWisp sw = w.AddComponent<ShadowWisp>();
            sw.target = player.transform;
            sw.patrol = new[] { a, b };
            sw.speed = spd;
            sw.chaseSpeed = spd + 0.9f;
            sw.chaseRange = range;
            AddGlow(w, new Color(0.7f, 0.3f, 1f), 2.4f, 2f);
        }

        private static void AddGlow(GameObject go, Color c, float size, float speed)
        {
            GlowPulse g = go.AddComponent<GlowPulse>();
            g.color = c;
            g.size = size;
            g.speed = speed;
        }

        // ---------------------------------------------------------------- lógica
        private void Update()
        {
            if (stateController.CurrentState != GameState.Playing) return;

            if (overrideTimer > 0f) overrideTimer -= Time.deltaTime;

            if (step == Step.Move && player.TotalDistanceMoved > 3f)
            {
                stateController.AddScore(50);
                SetStep(Step.Fairy);
            }

            // Hada: flota y, tras hablar, acompaña al jugador
            if (fairy != null)
            {
                float bob = Mathf.Sin(Time.time * 3f) * 0.15f;
                Vector3 goal = step >= Step.Crystals
                    ? player.transform.position + new Vector3(0.9f, 1.4f, 0f)
                    : fairyHome;
                goal.y += bob;
                fairy.position = Vector3.Lerp(fairy.position, goal, 1f - Mathf.Exp(-3f * Time.deltaTime));
            }

            bool pressed = Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space);
            Vector2 pp = player.transform.position;

            CrystalPillar nearCrystal = null;
            foreach (CrystalPillar c in crystals)
            {
                if (!c.Active && Vector2.Distance(pp, c.transform.position) < 2.1f) { nearCrystal = c; break; }
            }
            bool nearFairy = step <= Step.Fairy && fairy != null && Vector2.Distance(pp, fairy.position) < 2.6f;

            if (pressed)
            {
                if (nearFairy) TalkToFairy();
                else if (nearCrystal != null && step >= Step.Crystals) nearCrystal.Activate();
                else if (nearCrystal != null) ShowText("Primero habla con el Hada Luma.", 2.5f);
            }

            UpdateBanner(nearFairy, nearCrystal != null);
        }

        private void TalkToFairy()
        {
            AudioManager.Instance?.PlayInteract();
            ShowText(fairyLines[Mathf.Min(fairyLine, fairyLines.Length - 1)], 9f);
            fairyLine++;
            if (fairyLine >= fairyLines.Length)
            {
                stateController.AddScore(100);
                SetStep(Step.Crystals);
            }
        }

        private void ShowText(string t, float seconds)
        {
            overrideText = t;
            overrideTimer = seconds;
        }

        public void OnCrystalActivated()
        {
            crystalsActive++;
            stateController.AddScore(200);
            ShowText($"¡Cristal despierto! ({crystalsActive}/{CrystalsTotal})", 3f);
            RefreshHud();
            CheckGate();
        }

        public void OnRelicCollected()
        {
            relicsCollected++;
            stateController.AddScore(100);
            if (step == Step.Crystals && relicsCollected >= RelicsNeeded && crystalsActive < CrystalsTotal) SetStep(Step.Crystals);
            RefreshHud();
            CheckGate();
        }

        private void CheckGate()
        {
            if (gateOpened) return;
            if (crystalsActive >= CrystalsTotal && relicsCollected >= RelicsNeeded)
            {
                gateOpened = true;
                gate.Open();
                AudioManager.Instance?.PlayEnergyFlow();
                stateController.AddScore(300);
                portal.SetUnlocked(true);
                SetStep(Step.Portal);
                ShowText("¡La Puerta Rúnica se abrió! Cruza el Portal al final del camino.", 6f);
            }
        }

        private void SetStep(Step s)
        {
            step = s;
            RefreshHud();
        }

        private void RefreshHud()
        {
            if (hud == null) return;
            hud.SetObjectiveText($"Cristales {crystalsActive}/{CrystalsTotal}   ·   Reliquias {relicsCollected}/{RelicsTotal} (mín. {RelicsNeeded})");
            hud.SetExtraInfoText(gateOpened ? "Puerta abierta" : "Puerta sellada");
        }

        private void UpdateBanner(bool nearFairy, bool nearCrystal)
        {
            if (bannerText == null) return;

            string msg;
            if (overrideTimer > 0f) msg = overrideText;
            else if (nearFairy) msg = "Presiona [E] para hablar con el Hada Luma";
            else if (nearCrystal && step >= Step.Crystals) msg = "Presiona [E] para despertar el Cristal Guía";
            else
            {
                switch (step)
                {
                    case Step.Move: msg = "Usa [WASD] o [Flechas] para explorar el bosque."; break;
                    case Step.Fairy:
                        string fairyDir = fairy != null ? DirectionHint(player.transform.position, fairy.position) : "Noreste";
                        msg = $"Busca al Hada Luma hacia el {fairyDir} y presiona [E].";
                        break;
                    case Step.Crystals:
                        CrystalPillar nextC = ClosestInactiveCrystal(player.transform.position);
                        if (nextC != null)
                        {
                            string cDir = DirectionHint(player.transform.position, nextC.transform.position);
                            msg = $"Cristal apagado más cercano al {cDir}. Despierta los 3 Cristales Guía y reúne reliquias.";
                        }
                        else
                        {
                            msg = "Despierta los 3 Cristales Guía y reúne reliquias. Evita a las Sombras.";
                        }
                        break;
                    case Step.Relics: msg = "Reúne más reliquias de maná."; break;
                    case Step.Gate: msg = "Abre la Puerta Rúnica."; break;
                    default: msg = "Sigue el camino hasta el Portal Rúnico."; break;
                }
            }
            bannerText.text = msg;
        }

        private CrystalPillar ClosestInactiveCrystal(Vector2 from)
        {
            CrystalPillar best = null;
            float bestDist = float.MaxValue;
            foreach (CrystalPillar c in crystals)
            {
                if (c == null || c.Active) continue;
                float d = Vector2.Distance(from, c.transform.position);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = c;
                }
            }
            return best;
        }

        private static string DirectionHint(Vector2 from, Vector2 to)
        {
            Vector2 d = to - from;
            if (d.sqrMagnitude < 0.01f) return "frente a ti";
            float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            if (angle >= -22.5f && angle < 22.5f) return "Este";
            if (angle >= 22.5f && angle < 67.5f) return "Noreste";
            if (angle >= 67.5f && angle < 112.5f) return "Norte";
            if (angle >= 112.5f && angle < 157.5f) return "Noroeste";
            if (angle >= 157.5f || angle < -157.5f) return "Oeste";
            if (angle >= -157.5f && angle < -112.5f) return "Suroeste";
            if (angle >= -112.5f && angle < -67.5f) return "Sur";
            return "Sureste";
        }
    }
}
