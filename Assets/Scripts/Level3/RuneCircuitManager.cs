using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CodiceDeRunas.Core;
using CodiceDeRunas.UI;

namespace CodiceDeRunas.Level3
{
    /// <summary>
    /// Nivel 3 - Templo Rúnico: 3 cámaras progresivas de circuito lógico (A -> Cristales Relé -> B).
    /// Sin temporizador punitivo: valida causa-efecto, muestra flujo de energía y ofrece pistas visuales.
    /// </summary>
    public class RuneCircuitManager : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private LevelStateController stateController;
        [SerializeField] private HUDController hud;
        [SerializeField] private Text feedbackText;

        [Header("Sprites de Piezas")]
        [SerializeField] private Sprite sourceSprite;
        [SerializeField] private Sprite sinkSprite;
        [SerializeField] private Sprite straightSprite;
        [SerializeField] private Sprite cornerSprite;
        [SerializeField] private Sprite teeSprite;

        private struct CellDef
        {
            public RuneShape shape;
            public int solutionRot;
            public string label;
            public bool locked;
            public bool isRelay;
            public CellDef(RuneShape s, int rot, string lbl, bool lockTile = false, bool relay = false)
            {
                shape = s; solutionRot = rot; label = lbl; locked = lockTile; isRelay = relay;
            }
        }

        private const int TotalChambers = 3;
        private int chamberIndex;
        private int width;
        private int height;
        private float cellSpacing;
        private Vector2 boardOrigin;

        private RuneTile[,] grid;
        private int[,] solutionRots;
        private RuneTile sourceTile;
        private RuneTile sinkTile;
        private readonly List<RuneTile> relayTiles = new List<RuneTile>();
        private RuneTile swapSelected;
        private Transform boardRoot;

        private int movesCount;
        private bool chamberSolved;

        private void Start()
        {
            CameraShake.SetFollow(null, Vector2.zero, Vector2.zero);
            BuildTempleBackdrop();
            LoadChamber(0);
        }

        private void BuildTempleBackdrop()
        {
            WorldKit.Ground("ground_temple", new Vector2(24f, 14f));

            Vector2[] pillars =
            {
                new Vector2(-7.6f, 2.7f), new Vector2(7.6f, 2.7f),
                new Vector2(-7.6f, -2.5f), new Vector2(7.6f, -2.5f)
            };
            foreach (Vector2 p in pillars)
            {
                WorldKit.Prop("pillar", p, 1.05f);
            }

            Vector2[] braziers =
            {
                new Vector2(-6.3f, 2.5f), new Vector2(6.3f, 2.5f),
                new Vector2(-6.3f, -2.4f), new Vector2(6.3f, -2.4f)
            };
            foreach (Vector2 b in braziers)
            {
                GameObject g = WorldKit.Prop("brazier", b, 0.95f);
                GlowPulse gp = g.AddComponent<GlowPulse>();
                gp.color = new Color(1f, 0.65f, 0.25f);
                gp.size = 4.4f;
                gp.speed = 5.5f;
                gp.minAlpha = 0.2f;
                gp.maxAlpha = 0.42f;
            }
        }

        private void LoadChamber(int idx)
        {
            chamberIndex = idx;
            chamberSolved = false;
            swapSelected = null;
            relayTiles.Clear();

            if (boardRoot != null) Destroy(boardRoot.gameObject);
            boardRoot = new GameObject($"ChamberBoard_{idx}").transform;

            CellDef[,] defs;
            if (idx == 0)
            {
                // Cámara 1 (4x3): 1 cristal relé en (2,2)
                width = 4; height = 3; cellSpacing = 1.85f;
                defs = new CellDef[width, height];
                // y=2 (arriba)
                defs[0, 2] = new CellDef(RuneShape.Corner, 1, "Bóveda");
                defs[1, 2] = new CellDef(RuneShape.Corner, 1, "2. Filtrar");
                defs[2, 2] = new CellDef(RuneShape.Corner, 2, "3. Canalizar", false, true);
                defs[3, 2] = new CellDef(RuneShape.Straight, 1, "Sello");
                // y=1 (centro)
                defs[0, 1] = new CellDef(RuneShape.Source, 0, "A: Fuente", true);
                defs[1, 1] = new CellDef(RuneShape.Corner, 3, "1. Captar");
                defs[2, 1] = new CellDef(RuneShape.Corner, 0, "4. Estabilizar");
                defs[3, 1] = new CellDef(RuneShape.Sink, 0, "B: Núcleo", true);
                // y=0 (abajo)
                defs[0, 0] = new CellDef(RuneShape.Corner, 0, "Base");
                defs[1, 0] = new CellDef(RuneShape.Straight, 0, "Eco");
                defs[2, 0] = new CellDef(RuneShape.Tee, 0, "Pulso");
                defs[3, 0] = new CellDef(RuneShape.Corner, 3, "Ancla");
            }
            else if (idx == 1)
            {
                // Cámara 2 (5x3): 2 cristales relé en (2,2) y (2,0)
                width = 5; height = 3; cellSpacing = 1.72f;
                defs = new CellDef[width, height];
                // y=2
                defs[0, 2] = new CellDef(RuneShape.Corner, 1, "Eco");
                defs[1, 2] = new CellDef(RuneShape.Corner, 1, "2. Elevar");
                defs[2, 2] = new CellDef(RuneShape.Straight, 0, "3. Relé I", false, true);
                defs[3, 2] = new CellDef(RuneShape.Corner, 2, "4. Descender");
                defs[4, 2] = new CellDef(RuneShape.Corner, 2, "Torre");
                // y=1
                defs[0, 1] = new CellDef(RuneShape.Source, 0, "A: Fuente", true);
                defs[1, 1] = new CellDef(RuneShape.Corner, 3, "1. Captar");
                defs[2, 1] = new CellDef(RuneShape.Straight, 1, "Velo");
                defs[3, 1] = new CellDef(RuneShape.Tee, 1, "5. Bifurcar");
                defs[4, 1] = new CellDef(RuneShape.Sink, 0, "B: Núcleo", true);
                // y=0
                defs[0, 0] = new CellDef(RuneShape.Corner, 0, "Raíz");
                defs[1, 0] = new CellDef(RuneShape.Straight, 0, "Sombra");
                defs[2, 0] = new CellDef(RuneShape.Straight, 0, "6. Relé II", false, true);
                defs[3, 0] = new CellDef(RuneShape.Corner, 3, "Causa");
                defs[4, 0] = new CellDef(RuneShape.Corner, 3, "Sello");
            }
            else
            {
                // Cámara 3 (5x4): 3 cristales relé en (2,3), (2,1) y (3,0)
                width = 5; height = 4; cellSpacing = 1.52f;
                defs = new CellDef[width, height];
                // y=3 (arriba)
                defs[0, 3] = new CellDef(RuneShape.Corner, 1, "Norte");
                defs[1, 3] = new CellDef(RuneShape.Corner, 1, "2. Filtrar");
                defs[2, 3] = new CellDef(RuneShape.Straight, 0, "3. Relé I", false, true);
                defs[3, 3] = new CellDef(RuneShape.Corner, 2, "4. Girar");
                defs[4, 3] = new CellDef(RuneShape.Corner, 2, "Cima");
                // y=2
                defs[0, 2] = new CellDef(RuneShape.Source, 0, "A: Fuente", true);
                defs[1, 2] = new CellDef(RuneShape.Corner, 3, "1. Inicio");
                defs[2, 2] = new CellDef(RuneShape.Corner, 1, "6. Bajar");
                defs[3, 2] = new CellDef(RuneShape.Corner, 3, "5. Cruzar");
                defs[4, 2] = new CellDef(RuneShape.Straight, 1, "Muro");
                // y=1
                defs[0, 1] = new CellDef(RuneShape.Straight, 0, "Bruma");
                defs[1, 1] = new CellDef(RuneShape.Tee, 0, "Nexo");
                defs[2, 1] = new CellDef(RuneShape.Straight, 1, "7. Relé II", false, true);
                defs[3, 1] = new CellDef(RuneShape.Corner, 1, "9. Sellar");
                defs[4, 1] = new CellDef(RuneShape.Sink, 0, "B: Núcleo", true);
                // y=0 (abajo)
                defs[0, 0] = new CellDef(RuneShape.Corner, 0, "Sur");
                defs[1, 0] = new CellDef(RuneShape.Straight, 0, "Eco");
                defs[2, 0] = new CellDef(RuneShape.Corner, 0, "8. Dirigir");
                defs[3, 0] = new CellDef(RuneShape.Corner, 3, "Relé III", false, true);
                defs[4, 0] = new CellDef(RuneShape.Corner, 3, "Fin");
            }

            grid = new RuneTile[width, height];
            solutionRots = new int[width, height];
            boardOrigin = new Vector2(-(width - 1) * cellSpacing * 0.5f, (height - 1) * cellSpacing * 0.5f + 0.1f);

            Sprite gemSprite = SpriteLibrary.Get("relic_mana");
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    CellDef def = defs[x, y];
                    solutionRots[x, y] = def.solutionRot;
                    int startRot = def.locked ? def.solutionRot : ScrambleRot(def.shape, def.solutionRot, x + y + idx);
                    RuneTile tile = CreateTile(x, y, def.shape, def.label, startRot, def.locked);
                    if (def.shape == RuneShape.Source) sourceTile = tile;
                    if (def.shape == RuneShape.Sink) sinkTile = tile;
                    if (def.isRelay)
                    {
                        tile.SetRelay(gemSprite);
                        relayTiles.Add(tile);
                    }
                }
            }

            EvaluateCircuit(false);
            UpdateHUD();
        }

        private int ScrambleRot(RuneShape shape, int sol, int seed)
        {
            if (shape == RuneShape.Straight) return (sol + 1) % 2;
            int offset = 1 + (Mathf.Abs(seed * 7 + 3) % 3);
            return (sol + offset) % 4;
        }

        private RuneTile CreateTile(int x, int y, RuneShape shape, string label, int initialRot, bool locked)
        {
            GameObject go = new GameObject($"Rune_{x}_{y}");
            go.transform.SetParent(boardRoot, false);
            go.transform.position = GetWorldPos(x, y);
            float scale = cellSpacing / 1.85f;
            go.transform.localScale = Vector3.one * Mathf.Clamp(scale, 0.82f, 1.0f);

            RuneTile tile = go.AddComponent<RuneTile>();
            tile.Initialize(x, y, shape, label, initialRot, locked, GetSpriteForShape(shape), this);
            grid[x, y] = tile;
            return tile;
        }

        private Vector3 GetWorldPos(int x, int y)
        {
            return new Vector3(boardOrigin.x + x * cellSpacing, boardOrigin.y - (height - 1 - y) * cellSpacing, 0f);
        }

        private Sprite GetSpriteForShape(RuneShape shape)
        {
            switch (shape)
            {
                case RuneShape.Source: return sourceSprite;
                case RuneShape.Sink: return sinkSprite;
                case RuneShape.Straight: return straightSprite;
                case RuneShape.Corner: return cornerSprite;
                case RuneShape.Tee: return teeSprite;
                default: return straightSprite;
            }
        }

        public void SelectTileForSwap(RuneTile tile)
        {
            if (chamberSolved || tile == null || tile.isLocked) return;

            if (swapSelected == null)
            {
                swapSelected = tile;
                swapSelected.SetVisualState(false, true);
                if (feedbackText != null) feedbackText.text = "Pieza seleccionada. Clic derecho en otra para intercambiar.";
            }
            else if (swapSelected == tile)
            {
                swapSelected = null;
                EvaluateCircuit(false);
            }
            else
            {
                SwapTiles(swapSelected, tile);
                swapSelected = null;
                AudioManager.Instance?.PlayRotate();
                OnTileModified();
            }
        }

        private void SwapTiles(RuneTile a, RuneTile b)
        {
            int ax = a.gridX, ay = a.gridY;
            int bx = b.gridX, by = b.gridY;

            grid[ax, ay] = b;
            grid[bx, by] = a;

            a.gridX = bx; a.gridY = by;
            b.gridX = ax; b.gridY = ay;

            a.transform.position = GetWorldPos(bx, by);
            b.transform.position = GetWorldPos(ax, ay);
        }

        public void OnTileModified()
        {
            if (chamberSolved) return;
            movesCount++;
            UpdateHUD();
            EvaluateCircuit(true);
        }

        public void OnRequestHint()
        {
            if (chamberSolved) return;
            AudioManager.Instance?.PlayClick();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    RuneTile t = grid[x, y];
                    if (t == null || t.isLocked) continue;
                    bool aligned = t.shape == RuneShape.Straight
                        ? (t.RotationSteps % 2) == (solutionRots[x, y] % 2)
                        : t.RotationSteps == solutionRots[x, y];
                    if (!aligned && !string.IsNullOrEmpty(t.stepLabel) && (char.IsDigit(t.stepLabel[0]) || t.isRelay))
                    {
                        t.Flash();
                        if (feedbackText != null)
                        {
                            feedbackText.text = $"Pista: Gira [Clic Izq] la pieza '{t.stepLabel}' que está parpadeando para continuar el flujo.";
                        }
                        return;
                    }
                }
            }

            List<RuneTile> reached = FindPoweredTiles();
            RuneTile frontier = reached[reached.Count - 1];
            frontier.Flash();
            if (feedbackText != null)
            {
                feedbackText.text = $"Pista: La energía llega hasta '{frontier.stepLabel}'. Conecta todos los cristales relé hasta B.";
            }
        }

        private void EvaluateCircuit(bool playFlowSound)
        {
            List<RuneTile> powered = FindPoweredTiles();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (grid[x, y] != null)
                        grid[x, y].SetVisualState(powered.Contains(grid[x, y]));
                }
            }

            int poweredRelays = 0;
            foreach (RuneTile r in relayTiles)
            {
                if (powered.Contains(r)) poweredRelays++;
            }

            if (playFlowSound && powered.Count > 1)
            {
                AudioManager.Instance?.PlayEnergyFlow();
            }

            bool sinkReached = powered.Contains(sinkTile);
            bool allRelaysLit = poweredRelays >= relayTiles.Count;

            if (sinkReached && allRelaysLit)
            {
                chamberSolved = true;
                StartCoroutine(ChamberVictoryRoutine(powered));
            }
            else if (sinkReached && !allRelaysLit)
            {
                if (feedbackText != null)
                    feedbackText.text = $"Llegaste a B, pero faltan cristales relé por energizar ({poweredRelays}/{relayTiles.Count}).";
            }
            else if (feedbackText != null)
            {
                feedbackText.text = $"Cámara {chamberIndex + 1}/{TotalChambers}  ·  Cristales relé: {poweredRelays}/{relayTiles.Count}  ·  Clic Izq: Rotar | Clic Der: Intercambiar";
            }
        }

        private List<RuneTile> FindPoweredTiles()
        {
            List<RuneTile> visited = new List<RuneTile>();
            Queue<RuneTile> queue = new Queue<RuneTile>();

            if (sourceTile != null)
            {
                visited.Add(sourceTile);
                queue.Enqueue(sourceTile);
            }

            int[] dx = { 0, 1, 0, -1 }; // Up, Right, Down, Left
            int[] dy = { 1, 0, -1, 0 };

            while (queue.Count > 0)
            {
                RuneTile current = queue.Dequeue();
                bool[] open = current.GetOpenings();

                for (int dir = 0; dir < 4; dir++)
                {
                    if (!open[dir]) continue;

                    int nx = current.gridX + dx[dir];
                    int ny = current.gridY + dy[dir];
                    if (nx < 0 || nx >= width || ny < 0 || ny >= height) continue;

                    RuneTile neighbor = grid[nx, ny];
                    if (neighbor == null || visited.Contains(neighbor)) continue;

                    int oppositeDir = (dir + 2) % 4;
                    if (neighbor.GetOpenings()[oppositeDir])
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            return visited;
        }

        private IEnumerator ChamberVictoryRoutine(List<RuneTile> path)
        {
            if (feedbackText != null)
                feedbackText.text = chamberIndex < TotalChambers - 1
                    ? $"¡Cámara {chamberIndex + 1} restaurada! Preparando siguiente circuito..."
                    : "¡Templo Rúnico restaurado por completo!";

            AudioManager.Instance?.PlayEnergyFlow();
            foreach (RuneTile t in path)
            {
                SimpleParticleBurst.Spawn(t.transform.position, Color.cyan, 12);
                yield return new WaitForSeconds(0.08f);
            }

            stateController?.AddScore(350);
            yield return new WaitForSeconds(1.0f);

            if (chamberIndex < TotalChambers - 1)
            {
                LoadChamber(chamberIndex + 1);
            }
            else
            {
                int bonus = Mathf.Max(200, 1200 - movesCount * 10);
                stateController?.AddScore(bonus);
                stateController?.CompleteLevel();
            }
        }

        private void UpdateHUD()
        {
            if (hud == null) return;
            hud.SetObjectiveText($"Cámara {chamberIndex + 1}/{TotalChambers}  ·  Energiza los relés de A hacia B");
            hud.SetExtraInfoText($"Movimientos: {movesCount}  ·  Sin límite de tiempo");
        }
    }
}
