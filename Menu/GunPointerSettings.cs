using UnityEngine;

namespace FMenuTemplate.Menu
{
    public enum GunLineStyle { Straight, Curved }
    public enum GunLineWidth { Thin, Medium, Thick }
    public enum GunLineColor { Theme, White, Cyan, Orange, Rainbow }

    public static class GunPointerSettings
    {
        public static bool Enabled;
        public static GunLineStyle Style { get; private set; }
        public static GunLineWidth WidthMode { get; private set; } = GunLineWidth.Medium;
        public static GunLineColor ColorMode { get; private set; }
        private static readonly float[] Ranges = { 15f, 35f, 75f };
        private static int rangeIndex = 1;
        public static string StyleName => Style.ToString();
        public static string WidthName => WidthMode.ToString();
        public static string ColorName => ColorMode.ToString();
        public static float Range => Ranges[rangeIndex];
        public static float Width => WidthMode == GunLineWidth.Thin ? 0.002f : WidthMode == GunLineWidth.Medium ? 0.004f : 0.007f;
        public static Color Color
        {
            get
            {
                switch (ColorMode)
                {
                    case GunLineColor.White: return UnityEngine.Color.white;
                    case GunLineColor.Cyan: return new Color32(99, 217, 240, 255);
                    case GunLineColor.Orange: return new Color32(255, 155, 56, 255);
                    case GunLineColor.Rainbow: return UnityEngine.Color.HSVToRGB(Mathf.Repeat(Time.unscaledTime * 0.12f, 1), 0.75f, 1);
                    default: return MenuTheme.Accent;
                }
            }
        }
        public static void NextStyle() => Style = Style == GunLineStyle.Straight ? GunLineStyle.Curved : GunLineStyle.Straight;
        public static void NextWidth() => WidthMode = (GunLineWidth)(((int)WidthMode + 1) % 3);
        public static void NextColor() => ColorMode = (GunLineColor)(((int)ColorMode + 1) % 5);
        public static void NextRange() => rangeIndex = (rangeIndex + 1) % Ranges.Length;
        public static void Reset()
        {
            Enabled = false;
            Style = GunLineStyle.Straight;
            WidthMode = GunLineWidth.Medium;
            ColorMode = GunLineColor.Theme;
            rangeIndex = 1;
            MenuPointerSettings.Reset();
        }
    }
}
