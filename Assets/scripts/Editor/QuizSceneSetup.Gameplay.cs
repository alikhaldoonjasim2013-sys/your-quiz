using RetroQuizGame;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace RetroQuizGame.EditorTools
{
    public static partial class QuizSceneSetup
    {
        struct EndScreenRefs
        {
            public GameObject panel;
            public TMP_Text scoreText;
        }

        public static void SetupGameplayScene(QuizDatabase db)
        {
            var scene = OpenScene(GameplayScenePath);
            FixEventSystemInputModule(scene);
            FixCanvasScalers(scene);

            var home = Req(FindRoot(scene, "CanvasHome"), "CanvasHome");
            var pause = Req(FindRoot(scene, "Canvas_Pause"), "Canvas_Pause");
            if (home == null || pause == null) return;

            var topUI = Req(FindRecursive(home.transform, "TopUI"), "TopUI");
            var pauseBtn = FindRecursive(topUI, "button_pause");
            var coinNum = FindRecursive(topUI, "CoinNum")?.GetComponent<TMP_Text>();
            var gemNum = FindRecursive(topUI, "GemNum")?.GetComponent<TMP_Text>();

            var boardQuiz = Req(FindRecursive(home.transform, "Board_quiz"), "Board_quiz");
            var boardWhite = FindRecursive(boardQuiz, "board_white");
            var progressTmp = FindRecursive(boardQuiz, "Stage")?.GetComponent<TMP_Text>();
            var questionTmp = FindRecursive(boardQuiz, "Stage (1)")?.GetComponent<TMP_Text>();

            var botUI = Req(FindRecursive(home.transform, "BotUI"), "BotUI");

            var flowGo = FindRoot(scene, "QuizManager") ?? new GameObject("QuizManager");
            var qm = flowGo.GetComponent<QuizManager>() ?? flowGo.AddComponent<QuizManager>();
            var popupSpawner = flowGo.GetComponent<ScorePopupSpawner>() ?? flowGo.AddComponent<ScorePopupSpawner>();
            popupSpawner.font = LoadFont(FontBodyPath);

            qm.database = db;
            qm.questionText = questionTmp;
            qm.progressText = progressTmp;
            qm.coinText = coinNum;
            qm.gemText = gemNum;
            qm.popupSpawner = popupSpawner;
            qm.popupAnchor = botUI as RectTransform;

            if (boardQuiz != null)
            {
                qm.scoreText = BuildScoreLabel(boardQuiz, LoadFont(FontBodyPath));
            }

            // ---- answer tiles ----
            if (botUI != null)
            {
                qm.answers = new[]
                {
                    SetupAnswerFrame(FindRecursive(botUI, "Frame"), 0),
                    SetupAnswerFrame(FindRecursive(botUI, "Frame (1)"), 1),
                    SetupAnswerFrame(FindRecursive(botUI, "Frame (2)"), 2),
                    SetupAnswerFrame(FindRecursive(botUI, "Frame (3)"), 3),
                };
            }

            // ---- pixel reveal overlay, matching board_white's rect exactly, drawn on top ----
            if (boardQuiz != null && boardWhite != null)
            {
                var existingOverlay = FindRecursive(boardQuiz, "PixelRevealOverlay");
                if (existingOverlay != null) Object.DestroyImmediate(existingOverlay.gameObject);

                var overlayGo = new GameObject("PixelRevealOverlay", typeof(RectTransform));
                overlayGo.transform.SetParent(boardQuiz, false);
                var overlayRect = (RectTransform)overlayGo.transform;
                var whiteRect = boardWhite.GetComponent<RectTransform>();
                overlayRect.anchorMin = whiteRect.anchorMin;
                overlayRect.anchorMax = whiteRect.anchorMax;
                overlayRect.pivot = whiteRect.pivot;
                overlayRect.anchoredPosition = whiteRect.anchoredPosition;
                overlayRect.sizeDelta = whiteRect.sizeDelta;
                overlayGo.transform.SetAsLastSibling();

                qm.revealOverlay = overlayGo.AddComponent<PixelRevealOverlay>();
            }

            // ---- lives row (top-right of the question card) ----
            if (boardQuiz != null)
            {
                qm.lifeIcons = BuildLivesRow(boardQuiz, LoadSprite(SpriteDiamondPath));
            }

            // ---- pause overlay + lifelines ----
            qm.pausePanel = pause;
            var boardPause = FindRecursive(pause.transform, "board_pause");
            var bgAlpha = FindRecursive(pause.transform, "Bg_AlphaBlack");
            var bottom = FindRecursive(boardPause, "bottom");
            var bottomInner = FindRecursive(bottom, "GameObject");

            if (bottomInner != null && FindRecursive(bottomInner, "ResumeLabel") == null)
            {
                CreateLabel(bottomInner, "ResumeLabel", "RESUME", LoadFont(FontHeadingPath), 34,
                    Color.white, TextAlignmentOptions.Center, Vector2.zero, new Vector2(300, 80));
            }

            WireClick(EnsureButton(pauseBtn?.gameObject), qm.OnPauseClicked);
            WireClick(EnsureButton(bgAlpha?.gameObject), qm.OnResumeClicked);
            WireClick(EnsureButton(bottomInner?.gameObject), qm.OnResumeClicked);

            var lbAuto = SetupLifeline(FindRecursive(boardPause, "butt_H1"), LifelineType.AutoAnswer, 1);
            var lbChange = SetupLifeline(FindRecursive(boardPause, "butt_H2"), LifelineType.ChangeQuestion, 1);
            var lbFifty = SetupLifeline(FindRecursive(boardPause, "butt_H3"), LifelineType.FiftyFifty, 2);
            qm.lifelineAutoAnswer = lbAuto;
            qm.lifelineChangeQuestion = lbChange;
            qm.lifelineFiftyFifty = lbFifty;
            WireClick(lbAuto?.button, qm.OnLifelineAutoAnswer);
            WireClick(lbChange?.button, qm.OnLifelineChangeQuestion);
            WireClick(lbFifty?.button, qm.OnLifelineFiftyFifty);

            // ---- end screens ----
            var failRefs = BuildEndScreenPanel(home.transform, "FailPanel", "GAME OVER", "RETRY", "LOBBY", qm.RestartQuiz, qm.GoToLobby);
            qm.failPanel = failRefs.panel;
            qm.failScoreText = failRefs.scoreText;

            var resultsRefs = BuildEndScreenPanel(home.transform, "ResultsPanel", "QUIZ CLEARED!", "PLAY AGAIN", "LOBBY", qm.RestartQuiz, qm.GoToLobby);
            qm.resultsPanel = resultsRefs.panel;
            qm.resultsScoreText = resultsRefs.scoreText;

            pause.SetActive(false);
            home.SetActive(true);

            SaveScene(scene);
            Debug.Log("[QuizSceneSetup] GamePlay scene wired.");
        }

        static AnswerButton SetupAnswerFrame(Transform frame, int index)
        {
            if (frame == null) return null;

            var subContent = FindRecursive(frame, "sub_content")?.GetComponent<TMP_Text>();
            var boardColor = FindRecursive(frame, "board_color")?.GetComponent<Image>();

            var ab = frame.GetComponent<AnswerButton>() ?? frame.gameObject.AddComponent<AnswerButton>();
            ab.button = EnsureButton(frame.gameObject);
            ab.answerText = subContent;
            ab.tintImage = boardColor;
            ab.index = index;
            WireClick(ab.button, ab.OnClicked);
            return ab;
        }

        static LifelineButton SetupLifeline(Transform buttRoot, LifelineType type, int uses)
        {
            if (buttRoot == null) return null;

            var numberTmp = FindRecursive(buttRoot, "Number")?.GetComponent<TMP_Text>();
            var lb = buttRoot.GetComponent<LifelineButton>() ?? buttRoot.gameObject.AddComponent<LifelineButton>();
            lb.type = type;
            lb.countText = numberTmp;
            lb.remaining = uses;
            lb.button = EnsureButton(buttRoot.gameObject);
            return lb;
        }

        static Image[] BuildLivesRow(Transform boardQuizT, Sprite diamondSprite)
        {
            var existing = FindRecursive(boardQuizT, "LivesRow");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var rowGo = new GameObject("LivesRow", typeof(RectTransform));
            rowGo.transform.SetParent(boardQuizT, false);
            var rowRect = (RectTransform)rowGo.transform;
            rowRect.anchorMin = rowRect.anchorMax = new Vector2(1f, 1f);
            rowRect.pivot = new Vector2(1f, 1f);
            rowRect.anchoredPosition = new Vector2(-40f, -40f);
            rowRect.sizeDelta = new Vector2(220f, 70f);
            rowGo.transform.SetAsLastSibling();

            var icons = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var iconGo = new GameObject("life_" + i, typeof(RectTransform));
                iconGo.transform.SetParent(rowRect, false);
                var r = (RectTransform)iconGo.transform;
                r.anchorMin = r.anchorMax = new Vector2(1f, 0.5f);
                r.pivot = new Vector2(1f, 0.5f);
                r.sizeDelta = new Vector2(60, 60);
                r.anchoredPosition = new Vector2(-i * 70f, 0f);
                var img = iconGo.AddComponent<Image>();
                img.sprite = diamondSprite;
                img.preserveAspect = true;
                icons[i] = img;
            }
            return icons;
        }

        static TMP_Text BuildScoreLabel(Transform boardQuizT, TMP_FontAsset font)
        {
            var existing = FindRecursive(boardQuizT, "ScoreLabel");
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var go = new GameObject("ScoreLabel", typeof(RectTransform));
            go.transform.SetParent(boardQuizT, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(40f, -40f);
            rect.sizeDelta = new Vector2(300f, 70f);
            go.transform.SetAsLastSibling();

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = "SCORE 0";
            if (font != null) tmp.font = font;
            tmp.fontSize = 40;
            tmp.color = new Color(1f, 0.85f, 0.25f);
            tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.raycastTarget = false;
            return tmp;
        }

        static EndScreenRefs BuildEndScreenPanel(Transform parent, string name, string title,
            string primaryLabel, string secondaryLabel, UnityAction primaryAction, UnityAction secondaryAction)
        {
            var existing = FindRecursive(parent, name);
            if (existing != null) Object.DestroyImmediate(existing.gameObject);

            var panelGo = new GameObject(name, typeof(RectTransform));
            panelGo.transform.SetParent(parent, false);
            var panelRect = (RectTransform)panelGo.transform;
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;

            var dimGo = new GameObject("Dim", typeof(RectTransform));
            dimGo.transform.SetParent(panelRect, false);
            var dimRect = (RectTransform)dimGo.transform;
            dimRect.anchorMin = Vector2.zero;
            dimRect.anchorMax = Vector2.one;
            dimRect.offsetMin = Vector2.zero;
            dimRect.offsetMax = Vector2.zero;
            var dimImg = dimGo.AddComponent<Image>();
            dimImg.color = new Color(0f, 0f, 0f, 0.75f);

            var cardGo = new GameObject("Card", typeof(RectTransform));
            cardGo.transform.SetParent(panelRect, false);
            var cardRect = (RectTransform)cardGo.transform;
            cardRect.anchorMin = cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.anchoredPosition = Vector2.zero;
            cardRect.sizeDelta = new Vector2(760, 900);
            var cardImg = cardGo.AddComponent<Image>();
            cardImg.sprite = LoadSprite(SpritePopupPath);
            if (cardImg.sprite != null) cardImg.type = Image.Type.Sliced;

            var headingFont = LoadFont(FontHeadingPath);
            var bodyFont = LoadFont(FontBodyPath);

            CreateLabel(cardRect, "Title", title, headingFont, 56, Color.white,
                TextAlignmentOptions.Center, new Vector2(0, 300), new Vector2(640, 120));
            var scoreTmp = CreateLabel(cardRect, "ScoreText", "SCORE 0", bodyFont, 40,
                new Color(1f, 0.85f, 0.25f), TextAlignmentOptions.Center, new Vector2(0, 100), new Vector2(640, 80));

            var primaryBtn = BuildCtaButton(cardRect, "PrimaryButton", primaryLabel, new Vector2(0, -180), headingFont, SpriteButton1Path);
            var secondaryBtn = BuildCtaButton(cardRect, "SecondaryButton", secondaryLabel, new Vector2(0, -320), headingFont, SpriteButton0Path);
            WireClick(primaryBtn, primaryAction);
            WireClick(secondaryBtn, secondaryAction);

            panelGo.transform.SetAsLastSibling();
            panelGo.SetActive(false);

            return new EndScreenRefs { panel = panelGo, scoreText = scoreTmp };
        }

        static Button BuildCtaButton(Transform parent, string name, string label, Vector2 anchoredPos, TMP_FontAsset font, string spritePath)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(440, 110);

            var img = go.AddComponent<Image>();
            img.sprite = LoadSprite(spritePath);
            if (img.sprite != null) img.type = Image.Type.Sliced;

            var btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            CreateLabel(rect, "Label", label, font, 38, new Color(0.1f, 0.1f, 0.3f),
                TextAlignmentOptions.Center, Vector2.zero, new Vector2(400, 100));

            return btn;
        }
    }
}
