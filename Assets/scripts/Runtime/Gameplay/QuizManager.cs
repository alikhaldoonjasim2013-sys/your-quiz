using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RetroQuizGame
{
    public class QuizManager : MonoBehaviour
    {
        [Header("Data")]
        public QuizDatabase database;
        public int questionsPerRun = 8;
        public int startingLives = 3;

        [Header("Question UI")]
        public TMP_Text questionText;
        public TMP_Text progressText;
        public PixelRevealOverlay revealOverlay;
        public AnswerButton[] answers = new AnswerButton[4];

        [Header("Currency / Lives")]
        public TMP_Text coinText;
        public TMP_Text gemText;
        public TMP_Text scoreText;
        public Image[] lifeIcons = new Image[3];

        [Header("Hints")]
        public int gemCostPerHint = 1;

        [Header("Score Popup")]
        public ScorePopupSpawner popupSpawner;
        public RectTransform popupAnchor;

        [Header("Pause")]
        public GameObject pausePanel;
        public LifelineButton lifelineAutoAnswer;
        public LifelineButton lifelineChangeQuestion;
        public LifelineButton lifelineFiftyFifty;

        [Header("End Screens")]
        public GameObject failPanel;
        public TMP_Text failScoreText;
        public GameObject resultsPanel;
        public TMP_Text resultsScoreText;

        List<QuizQuestion> _questions;
        int _currentIndex = -1;
        bool _inputLocked;

        static readonly int[] StageQuestionCounts = { 5, 8, 12 };

        void Start()
        {
            var session = GameSession.GetOrCreate();
            session.BeginRun(startingLives);

            int stage = session.SelectedStage;
            int count = (stage >= 1 && stage <= StageQuestionCounts.Length) ? StageQuestionCounts[stage - 1] : questionsPerRun;
            _questions = database != null ? database.GetShuffledSet(count) : new List<QuizQuestion>();
            _currentIndex = -1;

            if (lifelineAutoAnswer != null) lifelineAutoAnswer.Refresh();
            if (lifelineChangeQuestion != null) lifelineChangeQuestion.Refresh();
            if (lifelineFiftyFifty != null) lifelineFiftyFifty.Refresh();

            if (revealOverlay != null)
            {
                revealOverlay.canConsumeHint = () => GameSession.Instance != null && GameSession.Instance.Gems > 0;
                revealOverlay.onHintConsumed = OnHintTileClicked;
            }

            UpdateCurrencyUI();
            UpdateLifeIcons();
            NextQuestion();
        }

        QuizQuestion CurrentQuestion => (_currentIndex >= 0 && _currentIndex < _questions.Count) ? _questions[_currentIndex] : null;

        void NextQuestion()
        {
            _currentIndex++;
            if (CurrentQuestion == null)
            {
                ShowResults();
                return;
            }

            if (progressText != null) progressText.text = "QUESTION " + (_currentIndex + 1) + "/" + _questions.Count;
            DisplayCurrentQuestion();
        }

        void DisplayCurrentQuestion()
        {
            var q = CurrentQuestion;
            if (q == null) return;

            if (revealOverlay != null) revealOverlay.Cover();
            if (questionText != null) questionText.text = q.question;

            var slotOrder = new List<int> { 0, 1, 2, 3 };
            Shuffle(slotOrder);

            for (int slot = 0; slot < answers.Length; slot++)
            {
                var a = answers[slot];
                if (a == null) continue;
                int choiceIndex = slotOrder[slot];
                a.index = choiceIndex;
                a.manager = this;
                a.SetChoice(q.choices[choiceIndex]);
            }

            _inputLocked = false;
            if (revealOverlay != null) revealOverlay.Reveal();
        }

        public void OnAnswerSelected(int choiceIndex)
        {
            if (_inputLocked || CurrentQuestion == null) return;
            _inputLocked = true;

            var q = CurrentQuestion;
            bool isCorrect = choiceIndex == q.correctIndex;

            RectTransform chosenRect = null;
            foreach (var a in answers)
            {
                if (a == null) continue;
                if (a.index == q.correctIndex) a.SetState(AnswerVisualState.Correct);
                else if (a.index == choiceIndex) a.SetState(AnswerVisualState.Wrong);
                else a.SetState(AnswerVisualState.Disabled);

                if (a.index == choiceIndex)
                {
                    chosenRect = a.transform as RectTransform;
                    if (a.button != null) a.button.interactable = false;
                }
                else if (a.button != null)
                {
                    a.button.interactable = false;
                }
            }

            if (isCorrect)
            {
                GameSession.Instance.AddScore(100);
                GameSession.Instance.AddCoins(10);
                UpdateCurrencyUI();
                SpawnPopup(chosenRect, "+100", new Color(1f, 0.85f, 0.25f));
                StartCoroutine(AdvanceAfterDelay(0.9f));
            }
            else
            {
                int livesLeft = GameSession.Instance.LoseLife();
                UpdateLifeIcons();
                SpawnPopup(chosenRect, "WRONG", new Color(1f, 0.42f, 0.42f));
                if (livesLeft <= 0) StartCoroutine(FailAfterDelay(1.1f));
                else StartCoroutine(AdvanceAfterDelay(1.1f));
            }
        }

        IEnumerator AdvanceAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            NextQuestion();
        }

        IEnumerator FailAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            ShowFail();
        }

        void SpawnPopup(RectTransform anchor, string text, Color color)
        {
            if (popupSpawner == null || popupAnchor == null) return;
            Vector2 pos = anchor != null ? anchor.anchoredPosition : Vector2.zero;
            popupSpawner.Spawn(popupAnchor, pos, text, color);
        }

        void OnHintTileClicked()
        {
            GameSession.Instance.AddGems(-gemCostPerHint);
            UpdateCurrencyUI();

            if (popupAnchor != null && popupSpawner != null)
                popupSpawner.Spawn(popupAnchor, Vector2.zero, "-" + gemCostPerHint + " GEM", new Color(0.6f, 0.85f, 1f));
        }

        void UpdateCurrencyUI()
        {
            var s = GameSession.Instance;
            if (coinText != null) coinText.text = s.Coins.ToString();
            if (gemText != null) gemText.text = s.Gems.ToString();
            if (scoreText != null) scoreText.text = "SCORE " + s.RunScore;
        }

        void UpdateLifeIcons()
        {
            var s = GameSession.Instance;
            for (int i = 0; i < lifeIcons.Length; i++)
            {
                if (lifeIcons[i] == null) continue;
                var c = lifeIcons[i].color;
                c.a = i < s.RunLives ? 1f : 0.25f;
                lifeIcons[i].color = c;
            }
        }

        static void Shuffle(IList<int> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        // ---- Pause menu ----

        public void OnPauseClicked()
        {
            if (pausePanel != null) pausePanel.SetActive(true);
        }

        public void OnResumeClicked()
        {
            if (pausePanel != null) pausePanel.SetActive(false);
        }

        public void OnLifelineAutoAnswer()
        {
            if (lifelineAutoAnswer == null || !lifelineAutoAnswer.TryConsume() || CurrentQuestion == null) return;
            OnResumeClicked();
            OnAnswerSelected(CurrentQuestion.correctIndex);
        }

        public void OnLifelineChangeQuestion()
        {
            if (lifelineChangeQuestion == null || !lifelineChangeQuestion.TryConsume()) return;
            OnResumeClicked();
            ReplaceCurrentQuestion();
        }

        public void OnLifelineFiftyFifty()
        {
            if (lifelineFiftyFifty == null || !lifelineFiftyFifty.TryConsume() || CurrentQuestion == null) return;
            OnResumeClicked();

            var wrongSlots = new List<AnswerButton>();
            foreach (var a in answers)
                if (a != null && a.index != CurrentQuestion.correctIndex && a.button != null && a.button.interactable)
                    wrongSlots.Add(a);

            for (int i = wrongSlots.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (wrongSlots[i], wrongSlots[j]) = (wrongSlots[j], wrongSlots[i]);
            }

            int toRemove = Mathf.Min(2, wrongSlots.Count);
            for (int i = 0; i < toRemove; i++)
            {
                wrongSlots[i].SetState(AnswerVisualState.Disabled);
                wrongSlots[i].button.interactable = false;
            }
        }

        void ReplaceCurrentQuestion()
        {
            if (database == null || database.questions.Count == 0 || CurrentQuestion == null) return;

            var candidates = new List<QuizQuestion>();
            foreach (var q in database.questions)
                if (!_questions.Contains(q)) candidates.Add(q);

            var replacement = candidates.Count > 0
                ? candidates[Random.Range(0, candidates.Count)]
                : database.questions[Random.Range(0, database.questions.Count)];

            _questions[_currentIndex] = replacement;
            DisplayCurrentQuestion();
        }

        // ---- End screens ----

        void ShowResults()
        {
            if (resultsScoreText != null) resultsScoreText.text = "SCORE " + GameSession.Instance.RunScore;
            if (resultsPanel != null) resultsPanel.SetActive(true);
        }

        void ShowFail()
        {
            if (failScoreText != null) failScoreText.text = "SCORE " + GameSession.Instance.RunScore;
            if (failPanel != null) failPanel.SetActive(true);
        }

        public void RestartQuiz()
        {
            SceneManager.LoadScene(SceneRoutes.Gameplay);
        }

        public void GoToLobby()
        {
            SceneManager.LoadScene(SceneRoutes.Lobby);
        }
    }
}
