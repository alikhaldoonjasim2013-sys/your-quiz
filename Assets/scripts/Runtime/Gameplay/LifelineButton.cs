using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RetroQuizGame
{
    public enum LifelineType { AutoAnswer, ChangeQuestion, FiftyFifty }

    /// <summary>One helper/lifeline entry in the pause overlay (butt_H1/H2/H3).</summary>
    public class LifelineButton : MonoBehaviour
    {
        public LifelineType type;
        public Button button;
        public TMP_Text countText;

        public int remaining = 1;

        public void Refresh()
        {
            if (countText != null) countText.text = "x" + remaining;
            if (button != null) button.interactable = remaining > 0;
        }

        public bool TryConsume()
        {
            if (remaining <= 0) return false;
            remaining--;
            Refresh();
            return true;
        }
    }
}
