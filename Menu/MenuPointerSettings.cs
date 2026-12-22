using UnityEngine;

namespace FMenuTemplate.Menu
{
    public enum PointerStyle { Sphere, Cube, Diamond, Ring, Cross }
    public enum PointerSize { Small, Medium, Large }
    public enum PointerColor { Theme, White, Cyan, Orange, Black }

    public static class MenuPointerSettings
    {
        // Appearance of the gun's world-space hit marker, independent of the menu touch pointer.
        public static PointerStyle Style { get; private set; }
        public static PointerSize Size { get; private set; } = PointerSize.Medium;
        public static PointerColor ColorMode { get; private set; }
        public static int Revision { get; private set; }
        public static string StyleName => Style.ToString();
        public static string SizeName => Size.ToString();
        public static string ColorName => ColorMode.ToString();
        public static float Diameter => Size == PointerSize.Small ? 0.04f : Size == PointerSize.Medium ? 0.07f : 0.1f;
        public static Color Color
        {
            get
            {
                switch (ColorMode)
                {
                    case PointerColor.White: return UnityEngine.Color.white;
                    case PointerColor.Cyan: return new Color32(99, 217, 240, 255);
                    case PointerColor.Orange: return new Color32(255, 155, 56, 255);
                    case PointerColor.Black: return new Color32(12, 12, 16, 255);
                    default: return MenuTheme.Accent;
                }
            }
        }
        public static void NextStyle() { Style = (PointerStyle)(((int)Style + 1) % 5); Revision++; }
        public static void NextSize() { Size = (PointerSize)(((int)Size + 1) % 3); Revision++; }
        public static void NextColor() { ColorMode = (PointerColor)(((int)ColorMode + 1) % 5); Revision++; }
        public static void Reset() { Style = PointerStyle.Sphere; Size = PointerSize.Medium; ColorMode = PointerColor.Theme; Revision++; }
    }
}
