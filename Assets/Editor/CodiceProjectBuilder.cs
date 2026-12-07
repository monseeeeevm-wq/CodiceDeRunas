#if UNITY_EDITOR
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using CodiceDeRunas.Core;
using CodiceDeRunas.UI;
using CodiceDeRunas.Level1;
using CodiceDeRunas.Level2;
using CodiceDeRunas.Level3;

namespace CodiceDeRunas.Editor
{
    /// <summary>
    /// Generador automático de las 5 escenas del proyecto en Unity Editor.
    /// </summary>
    public static class CodiceProjectBuilder
    {
        private const string ScenesFolder = "Assets/Scenes";

        [MenuItem("Codice de Runas/Generar Todas las Escenas y Build Settings")]
        public static void BuildAllScenes()
        {
            if (!AssetDatabase.IsValidFolder(ScenesFolder))
            {
                AssetDatabase.CreateFolder("Assets", "Scenes");
            }

            ConfigureArtAsSprites();

            string splashPath = CreateSplashScene();
            string menuPath = CreateMainMenuScene();
            string lvl1Path = CreateLevel1Scene();
            string lvl2Path = CreateLevel2Scene();
            string lvl3Path = CreateLevel3Scene();

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(splashPath, true),
                new EditorBuildSettingsScene(menuPath, true),
                new EditorBuildSettingsScene(lvl1Path, true),
                new EditorBuildSettingsScene(lvl2Path, true),
                new EditorBuildSettingsScene(lvl3Path, true)
            };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(splashPath);

            EditorUtility.DisplayDialog(
                "Códice de Runas",
                "¡Listo! Se generaron las 5 escenas, el arte en alta calidad, los 3 niveles mejorados y los Build Settings.\n\nPresiona Play para probar desde el Splash.",
                "Entendido"
            );
        }

        private static void ConfigureArtAsSprites()
        {
            var ppu = new Dictionary<string, float>();
            var pivotYMap = new Dictionary<string, float>();

            string ppuFile = Path.Combine(Application.dataPath, "Art/Sprites/_ppu.txt");
            if (File.Exists(ppuFile))
            {
                foreach (string rawLine in File.ReadAllLines(ppuFile))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line) || !line.Contains("=")) continue;
                    string[] kv = line.Split('=');
                    string[] vals = kv[1].Split(',');
                    float p;
                    if (float.TryParse(vals[0], NumberStyles.Float, CultureInfo.InvariantCulture, out p))
                        ppu[kv[0].Trim()] = p;
                    float py;
                    if (vals.Length > 1 && float.TryParse(vals[1], NumberStyles.Float, CultureInfo.InvariantCulture, out py))
                        pivotYMap[kv[0].Trim()] = py;
                }
            }

            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" });
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                string name = Path.GetFileNameWithoutExtension(path);
                bool changed = false;

                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    changed = true;
                }

                float value;
                if (ppu.TryGetValue(name, out value))
                {
                    if (!Mathf.Approximately(importer.spritePixelsPerUnit, value))
                    {
                        importer.spritePixelsPerUnit = value;
                        changed = true;
                    }
                    if (importer.mipmapEnabled)
                    {
                        importer.mipmapEnabled = false;
                        changed = true;
                    }
                    if (importer.filterMode != FilterMode.Bilinear)
                    {
                        importer.filterMode = FilterMode.Bilinear;
                        changed = true;
                    }
                }

                bool isGround = name.StartsWith("ground_");
                if (isGround && importer.wrapMode != TextureWrapMode.Repeat)
                {
                    importer.wrapMode = TextureWrapMode.Repeat;
                    changed = true;
                }

                float pyVal = 0.5f;
                bool hasCustomPivot = pivotYMap.TryGetValue(name, out pyVal);
                if (hasCustomPivot || isGround)
                {
                    TextureImporterSettings settings = new TextureImporterSettings();
                    importer.ReadTextureSettings(settings);
                    Vector2 targetPivot = new Vector2(0.5f, hasCustomPivot ? pyVal : 0.5f);
                    if (settings.spriteAlignment != (int)SpriteAlignment.Custom ||
                        settings.spritePivot != targetPivot ||
                        settings.spriteMeshType != SpriteMeshType.FullRect)
                    {
                        settings.spriteAlignment = (int)SpriteAlignment.Custom;
                        settings.spritePivot = targetPivot;
                        settings.spriteMeshType = SpriteMeshType.FullRect;
                        importer.SetTextureSettings(settings);
                        changed = true;
                    }
                }

                float border = 0f;
                if (name == "panel_frame") border = 48f;
                else if (name.StartsWith("btn_")) border = 28f;
                else if (name == "slider_track" || name == "slider_fill") border = 12f;
                if (border > 0f && importer.spriteBorder.x != border)
                {
                    importer.spriteBorder = new Vector4(border, border, border, border);
                    changed = true;
                }

                if (changed) importer.SaveAndReimport();
            }
        }

        private static Sprite LoadSprite(string assetPath)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static AudioClip LoadAudio(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Audio/{name}.wav");
        }

        private static void CreateSpriteLibrary()
        {
            GameObject go = new GameObject("SpriteLibrary");
            SpriteLibrary lib = go.AddComponent<SpriteLibrary>();

            string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { "Assets/Art/Sprites" });
            List<Sprite> loaded = new List<Sprite>();
            foreach (string guid in guids)
            {
                string p = AssetDatabase.GUIDToAssetPath(guid);
                Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                if (s != null) loaded.Add(s);
            }

            SerializedObject so = new SerializedObject(lib);
            SerializedProperty prop = so.FindProperty("sprites");
            prop.arraySize = loaded.Count;
            for (int i = 0; i < loaded.Count; i++)
            {
                prop.GetArrayElementAtIndex(i).objectReferenceValue = loaded[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Camera CreateMainCamera(Color bg)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = bg;
            cam.clearFlags = CameraClearFlags.SolidColor;
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<CameraShake>();
            return cam;
        }

        private static void CreateEventSystem()
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        private static Canvas CreateResponsiveCanvas(string name = "Canvas", Camera cam = null)
        {
            GameObject go = new GameObject(name);
            Canvas c = go.AddComponent<Canvas>();
            if (cam != null)
            {
                c.renderMode = RenderMode.ScreenSpaceCamera;
                c.worldCamera = cam;
                c.planeDistance = 5f;
            }
            else
            {
                c.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            CanvasScaler cs = go.AddComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1920f, 1080f);
            cs.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();
            return c;
        }

        private static Font DefaultFont()
        {
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static Sprite UISprite(string n)
        {
            return LoadSprite($"Assets/Art/UI/{n}.png");
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color, float cardW = 0f, float cardH = 0f, float cardY = 0f)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = color;

            if (cardW > 0f)
            {
                GameObject card = new GameObject("Card");
                card.transform.SetParent(go.transform, false);
                RectTransform crt = card.AddComponent<RectTransform>();
                crt.anchoredPosition = new Vector2(0f, cardY);
                crt.sizeDelta = new Vector2(cardW, cardH);
                Image cimg = card.AddComponent<Image>();
                cimg.sprite = UISprite("panel_frame");
                cimg.type = Image.Type.Sliced;
            }
            return go;
        }

        private static Image CreateImage(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, Color color)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = false;
            return img;
        }

        private static void CreateDivider(Transform parent, float y, float width = 520f)
        {
            CreateImage(parent, "Divider", UISprite("divider"), new Vector2(0f, y), new Vector2(width, width / 16f), Color.white);
        }

        private static void CreateRuneRing(Transform parent, Vector2 pos, float size, float speed, float alpha)
        {
            Image ring = CreateImage(parent, "RuneRing", UISprite("rune_ring"), pos, new Vector2(size, size), new Color(1f, 1f, 1f, alpha));
            UIRotate rot = ring.gameObject.AddComponent<UIRotate>();
            rot.degreesPerSecond = speed;
        }

        private static void AddVignette(Transform parent)
        {
            Image v = CreateImage(parent, "Vignette", UISprite("vignette"), Vector2.zero, Vector2.zero, Color.white);
            RectTransform rt = v.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static Text CreateText(Transform parent, string name, string content, int fontSize, Vector2 anchoredPos, Vector2 size, TextAnchor align = TextAnchor.MiddleCenter)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Text txt = go.AddComponent<Text>();
            txt.font = DefaultFont();
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = align;
            txt.color = Color.white;

            if (fontSize >= 44)
            {
                txt.color = new Color(1f, 0.92f, 0.66f);
                txt.fontStyle = FontStyle.Bold;
                Outline ol = go.AddComponent<Outline>();
                ol.effectColor = new Color(0.2f, 0.08f, 0.4f, 0.9f);
                ol.effectDistance = new Vector2(3f, -3f);
            }

            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.7f);
            sh.effectDistance = new Vector2(2f, -2f);
            return txt;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchoredPos, Vector2 size, Color bgColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.AddComponent<Image>();

            string pal = "slate";
            if (bgColor.r > 0.6f && bgColor.g > 0.4f && bgColor.b < 0.3f) pal = "gold";
            else if (bgColor.r > bgColor.g + 0.2f && bgColor.r > bgColor.b) pal = "crimson";
            else if (bgColor.g >= bgColor.b * 0.8f && bgColor.g > bgColor.r) pal = "teal";
            else if (bgColor.b - bgColor.r > 0.35f) pal = "violet";

            img.sprite = UISprite("btn_" + pal);
            img.type = Image.Type.Sliced;
            img.color = Color.white;

            Button btn = go.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = new Color(0.93f, 0.93f, 0.93f);
            cb.highlightedColor = Color.white;
            cb.pressedColor = new Color(0.72f, 0.72f, 0.78f);
            cb.selectedColor = new Color(0.93f, 0.93f, 0.93f);
            cb.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.7f);
            btn.colors = cb;
            go.AddComponent<ButtonFX>();

            Text t = CreateText(go.transform, "Text", label, 28, Vector2.zero, size);
            t.fontStyle = FontStyle.Bold;
            return btn;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 anchoredPos)
        {
            DefaultControls.Resources res = new DefaultControls.Resources();
            res.background = UISprite("slider_track");
            res.standard = UISprite("slider_fill");
            res.knob = UISprite("slider_knob");

            GameObject go = DefaultControls.CreateSlider(res);
            go.name = name;
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(420f, 28f);

            Slider sl = go.GetComponent<Slider>();
            foreach (Image im in go.GetComponentsInChildren<Image>(true))
            {
                im.color = Color.white;
                if (im.sprite != null && im.sprite.name != "slider_knob") im.type = Image.Type.Sliced;
            }
            if (sl.handleRect != null)
            {
                sl.handleRect.anchorMin = new Vector2(0f, 0.5f);
                sl.handleRect.anchorMax = new Vector2(0f, 0.5f);
                sl.handleRect.sizeDelta = new Vector2(48f, 48f);
            }
            return sl;
        }

        private static void BindButton(Button btn, UnityAction action)
        {
            UnityEventTools.AddPersistentListener(btn.onClick, action);
        }

        private static void CreateBackgroundSprite(string spritePath, Color? tint = null)
        {
            Sprite sp = LoadSprite(spritePath);
            if (sp == null) return;
            GameObject bg = new GameObject("Background");
            SpriteRenderer sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sortingOrder = -1000;
            sr.color = tint ?? new Color(0.85f, 0.85f, 0.9f, 1f);

            Vector2 size = sp.bounds.size;
            float cover = Mathf.Max(17.78f * 1.03f / size.x, 10f * 1.03f / size.y);
            bg.transform.localScale = Vector3.one * cover;
        }

        private static void AddAmbient(Color c, float rate = 10f)
        {
            GameObject go = new GameObject("AmbientFX");
            AmbientFX fx = go.AddComponent<AmbientFX>();
            fx.color = c;
            fx.rate = rate;
        }

        // -------------------- SPLASH SCENE --------------------
        private static string CreateSplashScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera cam = CreateMainCamera(new Color(0.04f, 0.05f, 0.14f));
            CreateEventSystem();
            CreateBackgroundSprite("Assets/Art/Backgrounds/bg_level3_temple.jpg", new Color(0.28f, 0.24f, 0.42f, 1f));
            AddAmbient(new Color(0.75f, 0.85f, 1f, 0.7f), 12f);

            // AudioManager persistente
            GameObject amGo = new GameObject("AudioManager");
            AudioManager am = amGo.AddComponent<AudioManager>();
            am.bgmMenuExplore = LoadAudio("bgm_menu_explore");
            am.bgmAction = LoadAudio("bgm_action");
            am.bgmPuzzle = LoadAudio("bgm_puzzle");
            am.sfxClick = LoadAudio("sfx_click");
            am.sfxCollect = LoadAudio("sfx_collect");
            am.sfxInteract = LoadAudio("sfx_interact");
            am.sfxShoot = LoadAudio("sfx_shoot");
            am.sfxHitGood = LoadAudio("sfx_hit_good");
            am.sfxHitBad = LoadAudio("sfx_hit_bad");
            am.sfxRotate = LoadAudio("sfx_rotate");
            am.sfxEnergyFlow = LoadAudio("sfx_energy_flow");
            am.sfxVictory = LoadAudio("sfx_victory");
            am.sfxGameOver = LoadAudio("sfx_gameover");

            Canvas canvas = CreateResponsiveCanvas("Canvas", cam);
            AddVignette(canvas.transform);
            CreateRuneRing(canvas.transform, new Vector2(0f, 145f), 540f, 5f, 0.45f);

            Image logo = CreateImage(canvas.transform, "Logo", UISprite("logo_emblem"), new Vector2(0f, 145f), new Vector2(390f, 390f), Color.white);
            logo.preserveAspect = true;

            CreateText(canvas.transform, "Title", "CÓDICE DE RUNAS", 68, new Vector2(0f, -145f), new Vector2(1200f, 95f));
            Text sub = CreateText(canvas.transform, "Subtitle", "EL DESPERTAR ARCANO", 32, new Vector2(0f, -210f), new Vector2(900f, 50f));
            sub.color = new Color(0.75f, 0.85f, 1f);
            sub.fontStyle = FontStyle.Bold;

            CreateDivider(canvas.transform, -255f, 620f);
            Text press = CreateText(canvas.transform, "Sub", "Presiona cualquier tecla para continuar...", 24, new Vector2(0f, -310f), new Vector2(800f, 50f));
            press.color = new Color(1f, 0.9f, 0.65f);

            GameObject ctrl = new GameObject("SplashController");
            ctrl.AddComponent<SplashController>();

            string path = $"{ScenesFolder}/SplashScene.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // -------------------- MAIN MENU SCENE --------------------
        private static string CreateMainMenuScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Camera menuCam = CreateMainCamera(new Color(0.06f, 0.08f, 0.18f));
            CreateEventSystem();
            CreateBackgroundSprite("Assets/Art/Backgrounds/bg_level3_temple.jpg", new Color(0.55f, 0.52f, 0.72f, 1f));
            AddAmbient(new Color(1f, 0.88f, 0.55f, 0.75f), 14f);

            Canvas canvas = CreateResponsiveCanvas("Canvas", menuCam);
            AddVignette(canvas.transform);
            CreateRuneRing(canvas.transform, new Vector2(0f, -85f), 900f, 4f, 0.3f);

            GameObject mainPanel = CreatePanel(canvas.transform, "MainPanel", new Color(0f, 0f, 0f, 0f), 580f, 470f, -85f);
            Image emblem = CreateImage(mainPanel.transform, "Emblem", UISprite("logo_emblem"), new Vector2(0f, 445f), new Vector2(130f, 130f), Color.white);
            emblem.preserveAspect = true;

            CreateText(mainPanel.transform, "Title", "CÓDICE DE RUNAS", 72, new Vector2(0f, 340f), new Vector2(1400f, 100f));
            Text tagline = CreateText(mainPanel.transform, "Tagline", "El Despertar Arcano", 30, new Vector2(0f, 275f), new Vector2(800f, 46f));
            tagline.color = new Color(0.8f, 0.75f, 1f);
            CreateDivider(mainPanel.transform, 235f, 700f);
            Text progressTxt = CreateText(mainPanel.transform, "ProgressSummary", "Nivel desbloqueado: 1/3", 23, new Vector2(0f, 195f), new Vector2(900f, 42f));
            progressTxt.color = new Color(1f, 0.9f, 0.65f);

            Button btnPlay = CreateButton(mainPanel.transform, "BtnJugar", "Jugar (Nivel 1)", new Vector2(0f, 85f), new Vector2(400f, 64f), new Color(0.18f, 0.45f, 0.85f));
            Button btnContinue = CreateButton(mainPanel.transform, "BtnContinuar", "Continuar", new Vector2(0f, 0f), new Vector2(400f, 64f), new Color(0.22f, 0.55f, 0.45f));
            Button btnOptions = CreateButton(mainPanel.transform, "BtnOpciones", "Opciones", new Vector2(0f, -85f), new Vector2(400f, 64f), new Color(0.28f, 0.32f, 0.5f));
            Button btnCredits = CreateButton(mainPanel.transform, "BtnCreditos", "Créditos", new Vector2(0f, -170f), new Vector2(400f, 64f), new Color(0.28f, 0.32f, 0.5f));
            Button btnQuit = CreateButton(mainPanel.transform, "BtnSalir", "Salir", new Vector2(0f, -255f), new Vector2(400f, 64f), new Color(0.65f, 0.22f, 0.28f));

            // Subpanel Opciones
            GameObject optPanel = CreatePanel(canvas.transform, "OptionsPanel", new Color(0f, 0f, 0.05f, 0.72f), 1050f, 700f, 20f);
            OptionsMenuController optCtrl = optPanel.AddComponent<OptionsMenuController>();
            CreateText(optPanel.transform, "OptTitle", "OPCIONES DE AUDIO", 48, new Vector2(0f, 280f), new Vector2(700f, 80f));
            CreateDivider(optPanel.transform, 220f, 560f);
            CreateText(optPanel.transform, "MusicLbl", "Volumen Música", 28, new Vector2(-320f, 110f), new Vector2(300f, 50f), TextAnchor.MiddleLeft);
            Slider musicSl = CreateSlider(optPanel.transform, "MusicSlider", new Vector2(60f, 110f));
            Text musicVal = CreateText(optPanel.transform, "MusicVal", "70%", 28, new Vector2(340f, 110f), new Vector2(120f, 50f));
            CreateText(optPanel.transform, "SfxLbl", "Volumen Efectos", 28, new Vector2(-320f, 10f), new Vector2(300f, 50f), TextAnchor.MiddleLeft);
            Slider sfxSl = CreateSlider(optPanel.transform, "SfxSlider", new Vector2(60f, 10f));
            Text sfxVal = CreateText(optPanel.transform, "SfxVal", "85%", 28, new Vector2(340f, 10f), new Vector2(120f, 50f));
            Button btnTestSfx = CreateButton(optPanel.transform, "BtnTestSfx", "Probar Sonido", new Vector2(0f, -95f), new Vector2(320f, 60f), new Color(0.25f, 0.5f, 0.7f));
            Button btnBackOpt = CreateButton(optPanel.transform, "BtnVolverOpt", "Volver", new Vector2(0f, -200f), new Vector2(320f, 65f), new Color(0.35f, 0.35f, 0.5f));
            BindButton(btnTestSfx, optCtrl.OnTestSfx);

            SerializedObject optSo = new SerializedObject(optCtrl);
            optSo.FindProperty("musicSlider").objectReferenceValue = musicSl;
            optSo.FindProperty("sfxSlider").objectReferenceValue = sfxSl;
            optSo.FindProperty("musicValueText").objectReferenceValue = musicVal;
            optSo.FindProperty("sfxValueText").objectReferenceValue = sfxVal;
            optSo.ApplyModifiedPropertiesWithoutUndo();

            // Subpanel Créditos
            GameObject credPanel = CreatePanel(canvas.transform, "CreditsPanel", new Color(0f, 0f, 0.05f, 0.72f), 1250f, 840f, 10f);
            CreditsController credCtrl = credPanel.AddComponent<CreditsController>();
            CreateText(credPanel.transform, "CredTitle", "CRÉDITOS Y LICENCIAS", 48, new Vector2(0f, 340f), new Vector2(800f, 80f));
            CreateDivider(credPanel.transform, 285f, 640f);
            Text credBody = CreateText(credPanel.transform, "CredBody", "", 26, new Vector2(0f, 10f), new Vector2(1100f, 520f));
            Button btnBackCred = CreateButton(credPanel.transform, "BtnVolverCred", "Volver", new Vector2(0f, -330f), new Vector2(320f, 65f), new Color(0.35f, 0.35f, 0.5f));

            SerializedObject credSo = new SerializedObject(credCtrl);
            credSo.FindProperty("creditsBodyText").objectReferenceValue = credBody;
            credSo.ApplyModifiedPropertiesWithoutUndo();

            // Controller
            GameObject menuCtrlGo = new GameObject("MainMenuController");
            MainMenuController menuCtrl = menuCtrlGo.AddComponent<MainMenuController>();
            SerializedObject mSo = new SerializedObject(menuCtrl);
            mSo.FindProperty("continueButton").objectReferenceValue = btnContinue;
            mSo.FindProperty("progressSummaryText").objectReferenceValue = progressTxt;
            mSo.FindProperty("mainPanel").objectReferenceValue = mainPanel;
            mSo.FindProperty("optionsPanel").objectReferenceValue = optPanel;
            mSo.FindProperty("creditsPanel").objectReferenceValue = credPanel;
            mSo.ApplyModifiedPropertiesWithoutUndo();

            BindButton(btnPlay, menuCtrl.OnPlayNewGame);
            BindButton(btnContinue, menuCtrl.OnContinueGame);
            BindButton(btnOptions, menuCtrl.OnOpenOptions);
            BindButton(btnCredits, menuCtrl.OnOpenCredits);
            BindButton(btnQuit, menuCtrl.OnQuitGame);
            BindButton(btnBackOpt, menuCtrl.OnBackFromSubPanel);
            BindButton(btnBackCred, menuCtrl.OnBackFromSubPanel);

            string path = $"{ScenesFolder}/MainMenuScene.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        private struct LevelCommonUI
        {
            public LevelStateController stateController;
            public HUDController hud;
            public Canvas canvas;
        }

        private static LevelCommonUI CreateCommonLevelInfrastructure(int levelIdx, string nextScene, string levelTitle)
        {
            Canvas canvas = CreateResponsiveCanvas("HUD_Canvas");

            GameObject ctrlGo = new GameObject("LevelStateController");
            LevelStateController stateCtrl = ctrlGo.AddComponent<LevelStateController>();

            // HUD Top Bar estilizado con borde dorado inferior
            GameObject hudBar = CreatePanel(canvas.transform, "HUD_TopBar", new Color(0.06f, 0.05f, 0.16f, 0.82f));
            RectTransform hrt = hudBar.GetComponent<RectTransform>();
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.sizeDelta = new Vector2(0f, 100f);

            GameObject trim = new GameObject("GoldTrim");
            trim.transform.SetParent(hudBar.transform, false);
            RectTransform trt = trim.AddComponent<RectTransform>();
            trt.anchorMin = new Vector2(0f, 0f);
            trt.anchorMax = new Vector2(1f, 0f);
            trt.pivot = new Vector2(0.5f, 0f);
            trt.sizeDelta = new Vector2(0f, 3f);
            Image trimImg = trim.AddComponent<Image>();
            trimImg.color = new Color(0.95f, 0.82f, 0.48f, 0.8f);
            trimImg.raycastTarget = false;

            GameObject heartsGo = new GameObject("HeartsContainer");
            heartsGo.transform.SetParent(hudBar.transform, false);
            RectTransform heartRt = heartsGo.AddComponent<RectTransform>();
            heartRt.anchoredPosition = new Vector2(-900f, 0f);
            heartRt.sizeDelta = new Vector2(220f, 44f);

            Text scoreTxt = CreateText(hudBar.transform, "ScoreText", "Puntaje: 0", 26, new Vector2(-540f, 0f), new Vector2(260f, 60f), TextAnchor.MiddleLeft);
            Text objTxt = CreateText(hudBar.transform, "ObjectiveText", levelTitle, 24, new Vector2(-30f, 0f), new Vector2(680f, 60f), TextAnchor.MiddleCenter);
            Text extraTxt = CreateText(hudBar.transform, "ExtraText", "", 22, new Vector2(460f, 0f), new Vector2(300f, 60f), TextAnchor.MiddleRight);
            Text timeTxt = CreateText(hudBar.transform, "TimeText", "Tiempo: 00:00", 24, new Vector2(730f, 0f), new Vector2(200f, 60f), TextAnchor.MiddleRight);
            Button btnPause = CreateButton(hudBar.transform, "BtnPause", "II", new Vector2(895f, 0f), new Vector2(64f, 56f), new Color(0.25f, 0.3f, 0.48f));
            BindButton(btnPause, stateCtrl.PauseGame);

            HUDController hud = ctrlGo.AddComponent<HUDController>();
            SerializedObject hudSo = new SerializedObject(hud);
            hudSo.FindProperty("stateController").objectReferenceValue = stateCtrl;
            hudSo.FindProperty("scoreText").objectReferenceValue = scoreTxt;
            hudSo.FindProperty("objectiveText").objectReferenceValue = objTxt;
            hudSo.FindProperty("extraInfoText").objectReferenceValue = extraTxt;
            hudSo.FindProperty("timeText").objectReferenceValue = timeTxt;
            hudSo.FindProperty("heartsContainer").objectReferenceValue = heartsGo.transform;
            hudSo.FindProperty("heartFullSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/heart_full.png");
            hudSo.FindProperty("heartEmptySprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/heart_empty.png");
            hudSo.ApplyModifiedPropertiesWithoutUndo();

            // Pause Panel
            GameObject pausePanel = CreatePanel(canvas.transform, "PausePanel", new Color(0f, 0f, 0.05f, 0.72f), 560f, 600f, 35f);
            CreateText(pausePanel.transform, "PauseTitle", "JUEGO PAUSADO", 50, new Vector2(0f, 240f), new Vector2(700f, 80f));
            CreateDivider(pausePanel.transform, 185f, 440f);
            Button pResume = CreateButton(pausePanel.transform, "BtnReanudar", "Reanudar", new Vector2(0f, 100f), new Vector2(380f, 68f), new Color(0.2f, 0.55f, 0.45f));
            Button pRestart = CreateButton(pausePanel.transform, "BtnReiniciar", "Reiniciar Nivel", new Vector2(0f, 10f), new Vector2(380f, 68f), new Color(0.25f, 0.45f, 0.78f));
            Button pOpt = CreateButton(pausePanel.transform, "BtnOpciones", "Opciones", new Vector2(0f, -80f), new Vector2(380f, 68f), new Color(0.3f, 0.34f, 0.5f));
            Button pMenu = CreateButton(pausePanel.transform, "BtnMenu", "Salir al Menú", new Vector2(0f, -170f), new Vector2(380f, 68f), new Color(0.65f, 0.25f, 0.3f));
            BindButton(pResume, stateCtrl.ResumeGame);
            BindButton(pRestart, stateCtrl.RestartLevel);
            BindButton(pOpt, stateCtrl.OpenOptionsInPause);
            BindButton(pMenu, stateCtrl.ReturnToMainMenu);

            // Options in Pause
            GameObject optSub = CreatePanel(canvas.transform, "PauseOptionsPanel", new Color(0f, 0f, 0.05f, 0.8f), 900f, 520f, 35f);
            OptionsMenuController optCtrl = optSub.AddComponent<OptionsMenuController>();
            CreateText(optSub.transform, "Title", "OPCIONES", 44, new Vector2(0f, 220f), new Vector2(600f, 70f));
            CreateDivider(optSub.transform, 170f, 460f);
            CreateText(optSub.transform, "MLbl", "Música", 28, new Vector2(-300f, 80f), new Vector2(220f, 50f));
            Slider mSl = CreateSlider(optSub.transform, "MusicSlider", new Vector2(60f, 80f));
            CreateText(optSub.transform, "SLbl", "Efectos", 28, new Vector2(-300f, -10f), new Vector2(220f, 50f));
            Slider sSl = CreateSlider(optSub.transform, "SfxSlider", new Vector2(60f, -10f));
            Button optClose = CreateButton(optSub.transform, "BtnCerrarOpt", "Volver", new Vector2(0f, -150f), new Vector2(300f, 65f), new Color(0.35f, 0.38f, 0.55f));
            BindButton(optClose, stateCtrl.CloseOptionsInPause);
            SerializedObject optSo = new SerializedObject(optCtrl);
            optSo.FindProperty("musicSlider").objectReferenceValue = mSl;
            optSo.FindProperty("sfxSlider").objectReferenceValue = sSl;
            optSo.ApplyModifiedPropertiesWithoutUndo();

            // Level Complete Panel
            GameObject winPanel = CreatePanel(canvas.transform, "LevelCompletePanel", new Color(0f, 0.03f, 0.08f, 0.75f), 800f, 640f, 5f);
            CreateText(winPanel.transform, "WinTitle", "¡NIVEL COMPLETADO!", 54, new Vector2(0f, 240f), new Vector2(800f, 80f));
            CreateDivider(winPanel.transform, 185f, 520f);
            Text winScore = CreateText(winPanel.transform, "WinScore", "Puntaje: 0", 34, new Vector2(0f, 110f), new Vector2(600f, 50f));
            Text winTime = CreateText(winPanel.transform, "WinTime", "Tiempo: 00:00", 34, new Vector2(0f, 45f), new Vector2(600f, 50f));
            Text winBest = CreateText(winPanel.transform, "WinBest", "Récord: 0", 30, new Vector2(0f, -20f), new Vector2(600f, 50f));
            Button btnNext = CreateButton(winPanel.transform, "BtnSiguiente", "Siguiente Nivel", new Vector2(0f, -130f), new Vector2(400f, 70f), new Color(0.2f, 0.6f, 0.45f));
            Button btnWinMenu = CreateButton(winPanel.transform, "BtnMenuWin", "Menú Principal", new Vector2(0f, -220f), new Vector2(400f, 65f), new Color(0.3f, 0.35f, 0.52f));
            BindButton(btnNext, stateCtrl.LoadNextLevel);
            BindButton(btnWinMenu, stateCtrl.ReturnToMainMenu);

            // Game Over Panel
            GameObject goPanel = CreatePanel(canvas.transform, "GameOverPanel", new Color(0.12f, 0f, 0.02f, 0.78f), 760f, 540f, 30f);
            CreateText(goPanel.transform, "GOTitle", "GAME OVER", 56, new Vector2(0f, 210f), new Vector2(700f, 80f));
            CreateDivider(goPanel.transform, 155f, 480f);
            Text goReason = CreateText(goPanel.transform, "GOReason", "Inténtalo nuevamente.", 30, new Vector2(0f, 75f), new Vector2(700f, 90f));
            Button btnRetry = CreateButton(goPanel.transform, "BtnReintentar", "Reintentar", new Vector2(0f, -60f), new Vector2(380f, 70f), new Color(0.22f, 0.5f, 0.8f));
            Button btnGoMenu = CreateButton(goPanel.transform, "BtnMenuGO", "Volver al Menú", new Vector2(0f, -150f), new Vector2(380f, 65f), new Color(0.4f, 0.35f, 0.45f));
            BindButton(btnRetry, stateCtrl.RestartLevel);
            BindButton(btnGoMenu, stateCtrl.ReturnToMainMenu);

            SerializedObject stSo = new SerializedObject(stateCtrl);
            stSo.FindProperty("levelIndex").intValue = levelIdx;
            stSo.FindProperty("nextSceneName").stringValue = nextScene;
            stSo.FindProperty("pausePanel").objectReferenceValue = pausePanel;
            stSo.FindProperty("optionsSubPanel").objectReferenceValue = optSub;
            stSo.FindProperty("levelCompletePanel").objectReferenceValue = winPanel;
            stSo.FindProperty("gameOverPanel").objectReferenceValue = goPanel;
            stSo.FindProperty("completeScoreText").objectReferenceValue = winScore;
            stSo.FindProperty("completeTimeText").objectReferenceValue = winTime;
            stSo.FindProperty("completeBestScoreText").objectReferenceValue = winBest;
            stSo.FindProperty("gameOverReasonText").objectReferenceValue = goReason;
            stSo.FindProperty("nextLevelButton").objectReferenceValue = btnNext;
            stSo.ApplyModifiedPropertiesWithoutUndo();

            return new LevelCommonUI { stateController = stateCtrl, hud = hud, canvas = canvas };
        }

        private static Text CreateBottomBanner(Transform canvasTransform, string name, string initialText)
        {
            GameObject banner = new GameObject(name);
            banner.transform.SetParent(canvasTransform, false);
            RectTransform brt = banner.AddComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0f);
            brt.anchorMax = new Vector2(0.5f, 0f);
            brt.pivot = new Vector2(0.5f, 0f);
            brt.anchoredPosition = new Vector2(0f, 18f);
            brt.sizeDelta = new Vector2(1400f, 86f);
            Image bimg = banner.AddComponent<Image>();
            bimg.sprite = UISprite("panel_frame");
            bimg.type = Image.Type.Sliced;
            bimg.color = new Color(1f, 1f, 1f, 0.94f);
            bimg.raycastTarget = false;

            return CreateText(banner.transform, "BannerText", initialText, 26, Vector2.zero, new Vector2(1320f, 70f));
        }

        // -------------------- LEVEL 1: EXPLORACION --------------------
        private static string CreateLevel1Scene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateMainCamera(new Color(0.08f, 0.18f, 0.12f));
            CreateEventSystem();
            CreateSpriteLibrary();
            AddAmbient(new Color(0.55f, 1f, 0.8f, 0.7f), 12f);

            LevelCommonUI common = CreateCommonLevelInfrastructure(1, SceneLoader.Level2Scene, "Nivel 1: Bosque de Luma");
            Text bannerTxt = CreateBottomBanner(common.canvas.transform, "TutorialBanner", "Usa [WASD] o [Flechas] para explorar el bosque.");

            // Player
            GameObject playerGo = new GameObject("PlayerMage");
            playerGo.transform.position = new Vector3(-17.5f, 0f, 0f);
            SpriteRenderer psr = playerGo.AddComponent<SpriteRenderer>();
            psr.sprite = LoadSprite("Assets/Art/Sprites/player_mage.png");
            playerGo.AddComponent<YSort>();
            CircleCollider2D pcol = playerGo.AddComponent<CircleCollider2D>();
            pcol.radius = 0.35f;
            pcol.offset = new Vector2(0f, 0.35f);

            PlayerTopDownController playerCtrl = playerGo.AddComponent<PlayerTopDownController>();
            SerializedObject pSo = new SerializedObject(playerCtrl);
            pSo.FindProperty("stateController").objectReferenceValue = common.stateController;
            pSo.ApplyModifiedPropertiesWithoutUndo();

            PlayerHealth health = playerGo.AddComponent<PlayerHealth>();

            // Level1Manager
            GameObject mgrGo = new GameObject("Level1Manager");
            Level1Manager mgr = mgrGo.AddComponent<Level1Manager>();
            SerializedObject mSo = new SerializedObject(mgr);
            mSo.FindProperty("stateController").objectReferenceValue = common.stateController;
            mSo.FindProperty("hud").objectReferenceValue = common.hud;
            mSo.FindProperty("player").objectReferenceValue = playerCtrl;
            mSo.FindProperty("health").objectReferenceValue = health;
            mSo.FindProperty("bannerText").objectReferenceValue = bannerTxt;
            mSo.ApplyModifiedPropertiesWithoutUndo();

            string path = $"{ScenesFolder}/Level1_Exploracion.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // -------------------- LEVEL 2: ZONA DE FUEGO --------------------
        private static string CreateLevel2Scene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateMainCamera(new Color(0.11f, 0.08f, 0.18f));
            CreateEventSystem();
            CreateSpriteLibrary();
            AddAmbient(new Color(1f, 0.45f, 0.7f, 0.65f), 12f);

            LevelCommonUI common = CreateCommonLevelInfrastructure(2, SceneLoader.Level3Scene, "Nivel 2: Brecha de las Sombras");
            Text bannerTxt = CreateBottomBanner(common.canvas.transform, "Level2Banner", "Apunta con el Mouse y dispara [Clic Izq] solo a los conceptos VERDADEROS.");

            // Panel Recarga Educativa
            GameObject reloadGo = CreatePanel(common.canvas.transform, "EducationalReloadPanel", new Color(0f, 0f, 0.05f, 0.78f), 1250f, 520f, 20f);
            EducationalReloadPanel reloadComp = reloadGo.AddComponent<EducationalReloadPanel>();
            CreateText(reloadGo.transform, "ReloadTitle", "RECARGA EDUCATIVA", 46, new Vector2(0f, 180f), new Vector2(700f, 70f));
            CreateDivider(reloadGo.transform, 130f, 520f);
            Text hintTxt = CreateText(reloadGo.transform, "HintText", "Pista educativa...", 32, new Vector2(0f, 20f), new Vector2(1100f, 180f));
            Button btnReloadOk = CreateButton(reloadGo.transform, "BtnContinue", "Entendido (Espacio)", new Vector2(0f, -150f), new Vector2(400f, 70f), new Color(0.2f, 0.55f, 0.7f));
            SerializedObject relSo = new SerializedObject(reloadComp);
            relSo.FindProperty("panelRoot").objectReferenceValue = reloadGo;
            relSo.FindProperty("hintText").objectReferenceValue = hintTxt;
            relSo.FindProperty("continueButton").objectReferenceValue = btnReloadOk;
            relSo.ApplyModifiedPropertiesWithoutUndo();

            // Player Shooter
            GameObject playerGo = new GameObject("PlayerShooter");
            playerGo.transform.position = new Vector3(0f, -3.2f, 0f);
            SpriteRenderer psr = playerGo.AddComponent<SpriteRenderer>();
            psr.sprite = LoadSprite("Assets/Art/Sprites/player_mage.png");
            playerGo.AddComponent<YSort>();
            CircleCollider2D pcol = playerGo.AddComponent<CircleCollider2D>();
            pcol.radius = 0.35f;
            pcol.offset = new Vector2(0f, 0.35f);

            PlayerHealth health = playerGo.AddComponent<PlayerHealth>();
            MagicShooterController shooter = playerGo.AddComponent<MagicShooterController>();

            // Level2Manager
            GameObject mgrGo = new GameObject("Level2Manager");
            Level2Manager mgr = mgrGo.AddComponent<Level2Manager>();
            SerializedObject mgrSo = new SerializedObject(mgr);
            mgrSo.FindProperty("stateController").objectReferenceValue = common.stateController;
            mgrSo.FindProperty("hud").objectReferenceValue = common.hud;
            mgrSo.FindProperty("reloadPanel").objectReferenceValue = reloadComp;
            mgrSo.FindProperty("health").objectReferenceValue = health;
            mgrSo.FindProperty("player").objectReferenceValue = playerGo.transform;
            mgrSo.FindProperty("bannerText").objectReferenceValue = bannerTxt;
            mgrSo.FindProperty("goodOrbSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/target_orb_good.png");
            mgrSo.FindProperty("badOrbSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/target_orb_bad.png");
            mgrSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject shSo = new SerializedObject(shooter);
            shSo.FindProperty("stateController").objectReferenceValue = common.stateController;
            shSo.FindProperty("level2Manager").objectReferenceValue = mgr;
            shSo.FindProperty("projectileSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/projectile_mana.png");
            shSo.ApplyModifiedPropertiesWithoutUndo();

            string path = $"{ScenesFolder}/Level2_ZonaDeFuego.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }

        // -------------------- LEVEL 3: PUZZLE --------------------
        private static string CreateLevel3Scene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateMainCamera(new Color(0.08f, 0.1f, 0.2f));
            CreateEventSystem();
            CreateSpriteLibrary();
            AddAmbient(new Color(1f, 0.85f, 0.4f, 0.65f), 10f);

            LevelCommonUI common = CreateCommonLevelInfrastructure(3, "", "Nivel 3: Templo Rúnico");

            // Barra inferior con panel_frame 9-slice, feedback y botón de Pista
            GameObject bottom = new GameObject("PuzzleControlsBar");
            bottom.transform.SetParent(common.canvas.transform, false);
            RectTransform brt = bottom.AddComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 0f);
            brt.anchorMax = new Vector2(0.5f, 0f);
            brt.pivot = new Vector2(0.5f, 0f);
            brt.anchoredPosition = new Vector2(0f, 16f);
            brt.sizeDelta = new Vector2(1580f, 96f);
            Image bimg = bottom.AddComponent<Image>();
            bimg.sprite = UISprite("panel_frame");
            bimg.type = Image.Type.Sliced;

            Text fbText = CreateText(bottom.transform, "FeedbackText", "Clic Izquierdo: Rotar pieza | Clic Derecho: Seleccionar e intercambiar.", 25, new Vector2(-170f, 0f), new Vector2(1150f, 70f));
            Button btnHint = CreateButton(bottom.transform, "BtnPista", "Pedir Pista", new Vector2(610f, 0f), new Vector2(260f, 58f), new Color(0.75f, 0.55f, 0.18f));

            GameObject mgrGo = new GameObject("RuneCircuitManager");
            RuneCircuitManager mgr = mgrGo.AddComponent<RuneCircuitManager>();
            SerializedObject mSo = new SerializedObject(mgr);
            mSo.FindProperty("stateController").objectReferenceValue = common.stateController;
            mSo.FindProperty("hud").objectReferenceValue = common.hud;
            mSo.FindProperty("feedbackText").objectReferenceValue = fbText;
            mSo.FindProperty("sourceSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/rune_source.png");
            mSo.FindProperty("sinkSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/rune_sink.png");
            mSo.FindProperty("straightSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/rune_tile_straight.png");
            mSo.FindProperty("cornerSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/rune_tile_corner.png");
            mSo.FindProperty("teeSprite").objectReferenceValue = LoadSprite("Assets/Art/Sprites/rune_tile_tee.png");
            mSo.ApplyModifiedPropertiesWithoutUndo();

            BindButton(btnHint, mgr.OnRequestHint);

            string path = $"{ScenesFolder}/Level3_Puzzle.unity";
            EditorSceneManager.SaveScene(scene, path);
            return path;
        }
    }
}
#endif
