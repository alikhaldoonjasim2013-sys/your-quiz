using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RetroQuizGame
{
    public enum AnswerVisualState { Normal, Correct, Wrong, Disabled }

    /// <summary>One of the 4 multiple-choice answer tiles in the GamePlay scene.</summary>
    public class AnswerButton : MonoBehaviour
    {
        [Header("Wiring")]
        public Button button;
        public TMP_Text answerText;
        public Image tintImage;

        [Header("Colors")]
        public Color normalColor = Color.white;
        public Color correctColor = new Color(0.42f, 0.88f, 0.48f);
        public Color wrongColor = new Color(1f, 0.42f, 0.42f);
        public Color disabledColor = new Color(1f, 1f, 1f, 0.35f);

        public int index;
        public QuizManager manager;

        void Awake()
        {
            if (tintImage != null) normalColor = tintImage.color;
        }

        public void SetChoice(string text)
        {
            if (answerText != null) answerText.text = text;
            SetState(AnswerVisualState.Normal);
            if (button != null) button.interactable = true;
            gameObject.SetActive(true);
        }

        public void SetState(AnswerVisualState state)
        {
            if (tintImage == null) return;
            switch (state)
            {
                case AnswerVisualState.Normal: tintImage.color = normalColor; break;
                case AnswerVisualState.Correct: tintImage.color = correctColor; break;
                case AnswerVisualState.Wrong: tintImage.color = wrongColor; break;
                case AnswerVisualState.Disabled: tintImage.color = disabledColor; break;
            }
        }

        public void OnClicked()
        {
            if (manager != null) manager.OnAnswerSelected(index);
        }
    }
}
