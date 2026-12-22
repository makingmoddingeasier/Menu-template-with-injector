using System;
using FMenuTemplate.Mods;
using UnityEngine;

namespace FMenuTemplate.Menu
{
    public enum ThemeStyle { ClassicPink, Amber, Arctic, Graphite, Paper }
    // Change the palette, sizes, and timing here to restyle the entire template.
    public static class MenuTheme
    {
        public const float Width = 380f;
        public const float PixelScale = 0.00055f;
        public const float RowsTop = 112f;
        public const float Padding = 14f;
        public const float RowGap = 8f;
        public const int TitleFontSize = 34;
        public const int RowFontSize = 22;
        public const int NavigationFontSize = 20;
        public const float OpeningDuration = 0.18f;
        public const float PageDuration = 0.12f;
        public const float ClosingDuration = 0.13f;
        public const float RowDuration = 0.13f;
        public const float RowStagger = 0.012f;
        public const float PressDelay = 0.055f;
        private sealed class Palette
        {
            public readonly string Name;
            public readonly Color Background, Text, Muted, Row, Disabled, Accent;
            public Palette(string name, uint background, uint text, uint muted, uint row, uint disabled, uint accent)
            {
                Name = name; Background = Hex(background); Text = Hex(text); Muted = Hex(muted);
                Row = Hex(row); Disabled = Hex(disabled); Accent = Hex(accent);
            }
        }
        private static readonly Palette[] Palettes =
        {
            new Palette("Classic Pink", 0x070607, 0xf3eff1, 0xaaa1a6, 0x100b0e, 0x776b71, 0xf34e91),
            new Palette("Amber", 0x100b05, 0xfff1dd, 0xbba888, 0x1a1209, 0x8a7354, 0xff9b38),
            new Palette("Arctic", 0x071219, 0xedfaff, 0xa2bac5, 0x0b1c25, 0x647e8c, 0x63d9ca),
            new Palette("Graphite", 0x111111, 0xf4f4f4, 0xb0b0b0, 0x1b1b1b, 0x777777, 0xeeeeee),
            new Palette("Paper", 0xf2efe9, 0x211c20, 0x746b6f, 0xfffdf9, 0xaaa2a6, 0x9f2460),
        };
        public static ThemeStyle Current { get; private set; }
        private static Palette Selected => Palettes[(int)Current];
        public static string Name => Selected.Name;
        public static Color Background => Selected.Background;
        public static Color Text => Selected.Text;
        public static Color MutedText => Selected.Muted;
        public static Color RowFill => Selected.Row;
        public static Color DisabledText => Selected.Disabled;
        public static Color Accent => Selected.Accent;
        public static Color Line => Color.Lerp(Background, Accent, 0.35f);
        public static Color EnabledFill => Color.Lerp(Background, Accent, 0.17f);
        public static float RowHeight => MenuState.CompactRows ? 46f : 58f;
        public static float RowPitch => RowHeight + RowGap;
        public static void Select(ThemeStyle style)
        {
            if ((int)style < 0 || (int)style >= Palettes.Length) throw new ArgumentOutOfRangeException(nameof(style));
            Current = style;
        }

        public static bool TryPreview(string name, out Color background, out Color text, out Color accent)
        {
            foreach (var palette in Palettes)
                if (palette.Name == name)
                {
                    background = palette.Background;
                    text = palette.Text;
                    accent = palette.Accent;
                    return true;
                }
            background = Background;
            text = Text;
            accent = Accent;
            return false;
        }

        public static string CategoryName(Category category)
        {
            switch (category)
            {
                case Category.Base: return "Main";
                case Category.Settings: return "Settings";
                case Category.Movement: return "Movement";
                case Category.One: return "Category 1";
                case Category.Two: return "Category 2";
                case Category.Three: return "Category 3";
                case Category.Four: return "Category 4";
                case Category.Themes: return "Themes";
                case Category.Pointers: return "Gun pointer";
                case Category.GunLine: return "Line settings";
                case Category.GunMarker: return "Marker settings";
                default: return "Sounds";
            }
        }

        private static Color Hex(uint value) => new Color32((byte)(value >> 16), (byte)(value >> 8), (byte)value, 255);
    }
}
