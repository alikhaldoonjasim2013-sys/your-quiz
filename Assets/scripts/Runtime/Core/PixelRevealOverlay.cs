using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace RetroQuizGame
{
    /// <summary>
    /// A grid of solid-color tiles stacked on top of some content. Cover() snaps them all
    /// on instantly; Reveal() dissolves them away in random order, pixel-by-pixel retro style.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class PixelRevealOverlay : MonoBehaviour
    {
        public int columns = 14;
        public int rows = 9;
        public Color tileColor = new Color(0.078f, 0.063f, 0.353f);
        public float revealDuration = 0.6f;

        /// <summary>Return true if a manual hint click is currently allowed (e.g. the player can afford it).</summary>
        public System.Func<bool> canConsumeHint;

        /// <summary>Invoked whenever the player manually reveals a tile early by clicking it.</summary>
        public System.Action onHintConsumed;

        static Sprite s_PixelSprite;

        RectTransform _rect;
        Image[] _tiles;
        Coroutine _running;

        static Sprite PixelSprite
        {
            get
            {
                if (s_PixelSprite == null)
                {
                    var tex = new Texture2D(1, 1);
                    tex.SetPixel(0, 0, Color.white);
                    tex.Apply();
                    s_PixelSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
                }
                return s_PixelSprite;
            }
        }

        void Awake()
        {
            _rect = (RectTransform)transform;
            BuildGrid();
        }

        void BuildGrid()
        {
            var grid = gameObject.AddComponent<GridLayoutGroup>();
            grid.childAlignment = TextAnchor.UpperLeft;
            grid.spacing = Vector2.zero;

            _tiles = new Image[columns * rows];
            for (int i = 0; i < _tiles.Length; i++)
            {
                var tileGo = new GameObject("tile", typeof(RectTransform), typeof(Image));
                tileGo.transform.SetParent(transform, false);
                var img = tileGo.GetComponent<Image>();
                img.sprite = PixelSprite;
                img.color = tileColor;
                img.raycastTarget = true;
                _tiles[i] = img;

                var btn = tileGo.AddComponent<Button>();
                btn.targetGraphic = img;
                btn.transition = Selectable.Transition.None;
                int captured = i;
                btn.onClick.AddListener(() => OnTileClicked(captured));
            }

            LayoutGridCellSize(grid);
        }

        void OnTileClicked(int index)
        {
            if (_tiles == null || index < 0 || index >= _tiles.Length) return;
            if (!_tiles[index].enabled) return;
            if (canConsumeHint != null && !canConsumeHint()) return;

            _tiles[index].enabled = false;
            onHintConsumed?.Invoke();
        }

        void LayoutGridCellSize(GridLayoutGroup grid)
        {
            var size = _rect.rect.size;
            if (size.x <= 0 || size.y <= 0) size = new Vector2(600, 400);
            grid.cellSize = new Vector2(size.x / columns, size.y / rows);
        }

        /// <summary>Instantly snap every tile to fully opaque, hiding whatever is beneath.</summary>
        public void Cover()
        {
            if (_running != null) StopCoroutine(_running);
            LayoutGridCellSize(GetComponent<GridLayoutGroup>());
            gameObject.SetActive(true);
            foreach (var t in _tiles)
            {
                t.enabled = true;
                var c = t.color; c.a = 1f; t.color = c;
            }
        }

        /// <summary>Dissolve the tiles away in randomized order, revealing the content underneath.</summary>
        public void Reveal(System.Action onComplete = null)
        {
            if (_running != null) StopCoroutine(_running);
            _running = StartCoroutine(RevealRoutine(onComplete));
        }

        IEnumerator RevealRoutine(System.Action onComplete)
        {
            var order = new int[_tiles.Length];
            for (int i = 0; i < order.Length; i++) order[i] = i;
            for (int i = order.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (order[i], order[j]) = (order[j], order[i]);
            }

            float perTileDelay = revealDuration / order.Length;
            foreach (var index in order)
            {
                _tiles[index].enabled = false;
                yield return new WaitForSeconds(perTileDelay);
            }

            gameObject.SetActive(false);
            _running = null;
            onComplete?.Invoke();
        }
    }
}
