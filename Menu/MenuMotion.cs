using UnityEngine;
using UnityEngine.UI;

namespace FMenuTemplate.Menu
{
    internal sealed class MenuMotion : MonoBehaviour
    {
        public const float CloseDuration = MenuTheme.ClosingDuration;
        private RectTransform rect = null!;
        private CanvasGroup group = null!;
        private Vector3 restScale;
        private Vector3 restPosition;
        private float start;
        private float duration;
        private bool closing;
        private bool opening;
        private float closeAlpha;
        private Vector3 closeScale;
        private Vector3 closePosition;

        public bool AcceptsInput => !closing && (!MenuState.AnimationsEnabled || Time.unscaledTime - start >= 0.08f);

        public void Initialize(bool isOpening)
        {
            rect = (RectTransform)transform;
            group = gameObject.AddComponent<CanvasGroup>();
            restScale = rect.localScale;
            restPosition = rect.localPosition;
            opening = isOpening;
            duration = opening ? MenuTheme.OpeningDuration : MenuTheme.PageDuration;
            start = Time.unscaledTime;
            if (!MenuState.AnimationsEnabled) { group.alpha = 1f; enabled = false; return; }
            Update();
        }

        public void Close()
        {
            if (closing) return;
            closing = true;
            closeAlpha = group.alpha;
            closeScale = rect.localScale;
            closePosition = rect.localPosition;
            duration = CloseDuration;
            start = Time.unscaledTime;
            enabled = true;
        }

        private void Update()
        {
            float t = Mathf.Clamp01((Time.unscaledTime - start) / duration);
            if (closing)
            {
                float eased = t * t;
                group.alpha = closeAlpha * (1f - eased);
                rect.localScale = Vector3.Lerp(closeScale, restScale * 0.97f, eased);
                var target = restPosition + rect.localRotation * new Vector3(0, -5f * MenuView.PixelScale, 0);
                rect.localPosition = Vector3.Lerp(closePosition, target, eased);
            }
            else
            {
                float eased = 1f - Mathf.Pow(1f - t, 3f);
                group.alpha = eased;
                rect.localScale = restScale * Mathf.Lerp(opening ? 0.96f : 1f, 1f, eased);
                // Convert the small vertical offset into the canvas parent's local space.
                rect.localPosition = restPosition + rect.localRotation * new Vector3(0, -5f * MenuView.PixelScale * (1f - eased), 0);
            }
            if (t >= 1f) enabled = false;
        }
    }

    internal sealed class MenuRowMotion : MonoBehaviour
    {
        private static string? lastPressed;
        private static float lastPressTime = -10f;
        private RectTransform rect = null!;
        private CanvasGroup group = null!;
        private Image border = null!;
        private Image? fill;
        private Color borderColor;
        private Color fillColor;
        private Vector2 restPosition;
        private float enteredAt;
        private float pressedAt = -10f;
        private float delay;

        public void Initialize(Image outline, Image? inside, string key, float entranceDelay)
        {
            rect = (RectTransform)transform;
            border = outline;
            fill = inside;
            borderColor = border.color;
            fillColor = fill != null ? fill.color : Color.clear;
            group = gameObject.AddComponent<CanvasGroup>();
            restPosition = rect.anchoredPosition;
            enteredAt = Time.unscaledTime;
            delay = entranceDelay;
            if (!MenuState.AnimationsEnabled) { group.alpha = 1f; enabled = false; return; }
            if (key == lastPressed && Time.unscaledTime - lastPressTime < 0.2f)
                pressedAt = lastPressTime;
            Update();
        }

        public static void RememberPress(string key)
        {
            lastPressed = key;
            lastPressTime = Time.unscaledTime;
        }

        public void PlayPress()
        {
            pressedAt = Time.unscaledTime;
            enabled = true;
            Update();
        }

        private void Update()
        {
            float entrance = Mathf.Clamp01((Time.unscaledTime - enteredAt - delay) / MenuTheme.RowDuration);
            float eased = 1f - Mathf.Pow(1f - entrance, 3f);
            group.alpha = eased;
            rect.anchoredPosition = restPosition + new Vector2(6f * (1f - eased), 0);
            float age = Time.unscaledTime - pressedAt;
            float press = age < 0.035f ? Mathf.Clamp01(age / 0.035f)
                : 1f - Mathf.Clamp01((age - 0.035f) / 0.165f);
            // Scale around the row center even though layout uses a top-left pivot.
            float scale = 1f - 0.018f * press;
            rect.localScale = new Vector3(scale, scale, 1f);
            rect.anchoredPosition += new Vector2(rect.sizeDelta.x, -rect.sizeDelta.y) * ((1f - scale) * 0.5f);
            border.color = Color.Lerp(borderColor, MenuTheme.Accent, press * 0.85f);
            if (fill != null) fill.color = Color.Lerp(fillColor, MenuTheme.Accent, press * 0.18f);
            if (entrance >= 1f && age >= 0.2f) enabled = false;
        }
    }
}
