using System.Collections;
using TMPro;
using UnityEngine;

namespace RetroQuizGame
{
    /// <summary>Spawns a floating "+100" style label under a given Canvas, animates it up and fades it out.</summary>
    public class ScorePopupSpawner : MonoBehaviour
    {
        public TMP_FontAsset font;
        public float floatDistance = 90f;
        public float lifetime = 0.9f;

        public void Spawn(RectTransform parent, Vector2 anchoredPosition, string text, Color color)
        {
            var go = new GameObject("ScorePopup", typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(300, 80);

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.color = color;
            tmp.fontSize = 42;
            tmp.alignment = TextAlignmentOptions.Center;
            if (font != null) tmp.font = font;
            tmp.raycastTarget = false;

            StartCoroutine(Animate(rect, tmp));
        }

        IEnumerator Animate(RectTransform rect, TextMeshProUGUI tmp)
        {
            var start = rect.anchoredPosition;
            var end = start + new Vector2(0, floatDistance);
            var baseColor = tmp.color;

            float t = 0f;
            while (t < lifetime)
            {
                t += Time.deltaTime;
                float p = t / lifetime;
                rect.anchoredPosition = Vector2.Lerp(start, end, p);
                float scale = Mathf.Lerp(0.6f, 1.1f, Mathf.Clamp01(p * 4f));
                rect.localScale = Vector3.one * Mathf.Min(scale, 1.15f);
                var c = baseColor;
                c.a = 1f - Mathf.Clamp01((p - 0.55f) / 0.45f);
                tmp.color = c;
                yield return null;
            }

            Destroy(rect.gameObject);
        }
    }
}
