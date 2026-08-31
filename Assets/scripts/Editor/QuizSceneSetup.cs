using System.Collections.Generic;
using System.IO;
using System.Linq;
using RetroQuizGame;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RetroQuizGame.EditorTools
{
    /// <summary>
    /// One-click wiring tool: takes the pure-art "Retro Quiz" scenes (zero Buttons/InputFields
    /// anywhere in them) and attaches the gameplay scripts + interactivity, using the Unity
    /// scene API so everything serializes correctly instead of hand-edited YAML.
    /// </summary>
    public static partial class QuizSceneSetup
    {
        const string LoginScenePath = "Assets/Retro Quiz/Scene/01_coverLogin.unity";
        const string LobbyScenePath = "Assets/Retro Quiz/Scene/02_Lobby.unity";
        const string GameplayScenePath = "Assets/Retro Quiz/Scene/03_GamePlay.unity";

        const string FontHeadingPath = "Assets/Retro Quiz/Font/SquadaOne-Regular SDF 1.asset";
        const string FontBodyPath = "Assets/Retro Quiz/Font/PixelifySans-Regular SDF.asset";

        const string SpritePopupPath = "Assets/Retro Quiz/PNG/lobby/board_Popup.png";
        const string SpriteButton0Path = "Assets/Retro Quiz/PNG/lobby/button_0.png";
        const string SpriteButton1Path = "Assets/Retro Quiz/PNG/lobby/button_1.png";
        const string SpriteDiamondPath = "Assets/Retro Quiz/PNG/lobby/icon_Diamond.png";

        const string DatabasePath = "Assets/Scripts/QuizDatabase.asset";

        [MenuItem("Retro Quiz/Run Full Setup")]
        public static void RunFullSetup()
        {
            if (!EnsureTmpEssentials())
            {
                EditorUtility.DisplayDialog(
                    "Retro Quiz Setup",
                    "Importing TextMeshPro Essential Resources (needed once for this project). " +
                    "Wait a few seconds for the import to finish, then run 'Retro Quiz > Run Full Setup' again.",
                    "OK");
                return;
            }

            EnsureBuildScenes();
            var db = EnsureQuizDatabase();

            SetupLoginScene();
            SetupLobbyScene();
            SetupGameplayScene(db);

            EditorSceneManager.OpenScene(LoginScenePath, OpenSceneMode.Single);

            EditorUtility.DisplayDialog(
                "Retro Quiz Setup Complete",
                "Login, Lobby and GamePlay scenes are wired up and registered in Build Settings.\n\nPress Play (starting from 01_coverLogin) to test the full flow.",
                "Nice");
        }

        [MenuItem("Retro Quiz/Rebuild Quiz Database Only")]
        public static void RebuildDatabaseOnly()
        {
            AssetDatabase.DeleteAsset(DatabasePath);
            EnsureQuizDatabase();
        }

        // ---------------------------------------------------------------
        // Shared helpers
        // ---------------------------------------------------------------

        static bool EnsureTmpEssentials()
        {
            var existing = AssetDatabase.FindAssets("t:TMP_Settings");
            if (existing.Length > 0) return true;

            var uguiDirs = Directory.Exists("Library/PackageCache")
                ? Directory.GetDirectories("Library/PackageCache", "com.unity.ugui@*")
                : new string[0];

            if (uguiDirs.Length == 0)
            {
                Debug.LogWarning("[QuizSceneSetup] Could not locate the com.unity.ugui package cache to import TMP Essential Resources.");
                return false;
            }

            var pkgPath = Path.Combine(uguiDirs[0], "Package Resources", "TMP Essential Resources.unitypackage");
            if (!File.Exists(pkgPath))
            {
                Debug.LogWarning($"[QuizSceneSetup] TMP Essential Resources package not found at {pkgPath}.");
                return false;
            }

            AssetDatabase.ImportPackage(pkgPath, false);
            return false;
        }

        /// <summary>
        /// The pack's Canvases are set to "Constant Pixel Size" even though the content is laid
        /// out for a 1080x1920 design, so it only looks right if the Game view happens to match
        /// that resolution exactly. Switch to "Scale With Screen Size" so it fits any window/device.
        /// </summary>
        static void FixCanvasScalers(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var scaler in root.GetComponentsInChildren<CanvasScaler>(true))
                {
                    scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1080, 1920);
                    scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                    scaler.matchWidthOrHeight = 1f;
                }
            }
        }

        static void EnsureBuildScenes()
        {
            var wanted = new[] { LoginScenePath, LobbyScenePath, GameplayScenePath };
            var current = EditorBuildSettings.scenes.ToList();
            current.RemoveAll(s => wanted.Contains(s.path));

            var newList = wanted.Select(p => new EditorBuildSettingsScene(p, true)).ToList();
            newList.AddRange(current);
            EditorBuildSettings.scenes = newList.ToArray();
        }

        static QuizDatabase EnsureQuizDatabase()
        {
            var existing = AssetDatabase.LoadAssetAtPath<QuizDatabase>(DatabasePath);
            if (existing != null) return existing;

            var db = ScriptableObject.CreateInstance<QuizDatabase>();
            db.questions = SampleQuestions();
            AssetDatabase.CreateAsset(db, DatabasePath);
            AssetDatabase.SaveAssets();
            return db;
        }

        static List<QuizQuestion> SampleQuestions()
        {
            List<QuizQuestion> Q(string question, string a, string b, string c, string d, int correct) =>
                new List<QuizQuestion> { new QuizQuestion { question = question, choices = new[] { a, b, c, d }, correctIndex = correct } };

            var all = new List<QuizQuestion>();
            all.AddRange(Q("WHAT PLANET IS KNOWN AS THE RED PLANET?", "VENUS", "MARS", "JUPITER", "SATURN", 1));
            all.AddRange(Q("HOW MANY LEGS DOES A SPIDER HAVE?", "6", "8", "10", "4", 1));
            all.AddRange(Q("WHAT IS THE LARGEST OCEAN ON EARTH?", "ATLANTIC", "INDIAN", "ARCTIC", "PACIFIC", 3));
            all.AddRange(Q("WHO PAINTED THE MONA LISA?", "VAN GOGH", "PICASSO", "DA VINCI", "MONET", 2));
            all.AddRange(Q("WHAT IS THE CHEMICAL SYMBOL FOR GOLD?", "AG", "AU", "GD", "GO", 1));
            all.AddRange(Q("HOW MANY CONTINENTS ARE THERE?", "5", "6", "7", "8", 2));
            all.AddRange(Q("WHAT IS THE FASTEST LAND ANIMAL?", "LION", "CHEETAH", "HORSE", "LEOPARD", 1));
            all.AddRange(Q("WHICH COUNTRY IS HOME TO THE KANGAROO?", "BRAZIL", "INDIA", "AUSTRALIA", "EGYPT", 2));
            all.AddRange(Q("WHAT GAS DO PLANTS ABSORB FROM THE AIR?", "OXYGEN", "NITROGEN", "CARBON DIOXIDE", "HYDROGEN", 2));
            all.AddRange(Q("HOW MANY PLAYERS ARE ON A SOCCER TEAM ON THE FIELD?", "9", "10", "11", "12", 2));
            all.AddRange(Q("WHAT IS THE SMALLEST PRIME NUMBER?", "0", "1", "2", "3", 2));
            all.AddRange(Q("WHICH PLANET HAS THE MOST MOONS IN OUR SOLAR SYSTEM?", "EARTH", "MARS", "SATURN", "NEPTUNE", 2));
            return all;
        }

        static Scene OpenScene(string path) => EditorSceneManager.OpenScene(path, OpenSceneMode.Single);

        static void SaveScene(Scene scene)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        /// <summary>
        /// The asset pack's EventSystem uses the legacy StandaloneInputModule, but this project's
        /// Active Input Handling is set to "Input System Package" only, which throws at runtime.
        /// Swap in the modern InputSystemUIInputModule instead.
        /// </summary>
        static void FixEventSystemInputModule(Scene scene)
        {
            var es = FindRoot(scene, "EventSystem");
            if (es == null) return;

            var legacy = es.GetComponent<StandaloneInputModule>();
            if (legacy != null) Object.DestroyImmediate(legacy);

            if (es.GetComponent<InputSystemUIInputModule>() == null)
                es.AddComponent<InputSystemUIInputModule>();
        }

        static GameObject FindRoot(Scene scene, string name)
        {
            foreach (var go in scene.GetRootGameObjects())
                if (go.name == name) return go;
            return null;
        }

        static Transform FindRecursive(Transform root, string exactName)
        {
            if (root == null) return null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == exactName) return t;
            return null;
        }

        static Transform FindRecursiveContains(Transform root, string substring)
        {
            if (root == null) return null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name.Contains(substring)) return t;
            return null;
        }

        static Button EnsureButton(GameObject go)
        {
            if (go == null) return null;
            var btn = go.GetComponent<Button>();
            if (btn == null) btn = go.AddComponent<Button>();
            var img = go.GetComponent<Image>();
            if (img != null) btn.targetGraphic = img;
            return btn;
        }

        static void WireClick(Button button, UnityAction call)
        {
            if (button == null || call == null) return;
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
                UnityEventTools.RemovePersistentListener(button.onClick, i);
            UnityEventTools.AddPersistentListener(button.onClick, call);
        }

        static Sprite LoadSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) Debug.LogWarning($"[QuizSceneSetup] Sprite not found at {path}");
            return sprite;
        }

        static TMP_FontAsset LoadFont(string path)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (font == null) Debug.LogWarning($"[QuizSceneSetup] Font not found at {path}");
            return font;
        }

        static TextMeshProUGUI CreateLabel(Transform parent, string name, string text, TMP_FontAsset font,
            float fontSize, Color color, TextAlignmentOptions align, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = sizeDelta;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            if (font != null) tmp.font = font;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            tmp.raycastTarget = false;
            return tmp;
        }
    }
}
