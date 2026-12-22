using System;
using UnityEngine;

namespace FMenuTemplate.Menu
{
    internal static class DesktopLayout
    {
        public const float Width = 760, Height = 460;
        public static float Scale(float screenWidth, float screenHeight)
            => Math.Max(0.1f, Math.Min(1.25f, Math.Min((screenWidth - 24) / Width, (screenHeight - 24) / Height)));
        public static Rect Clamp(Rect window, float screenWidth, float screenHeight, float scale)
        {
            window.width = Width;
            window.height = Height;
            window.x = Math.Max(0, Math.Min(window.x, screenWidth / scale - Width));
            window.y = Math.Max(0, Math.Min(window.y, screenHeight / scale - Height));
            return window;
        }
        public static Rect ThemePopup(Rect anchor, int choices)
        {
            float width = Math.Min(286, Width - 32);
            float height = Math.Min(302, 48 + Math.Max(1, choices) * 34);
            float x = Math.Max(16, Math.Min(anchor.xMax - width, Width - width - 16));
            float y = anchor.yMax + 6;
            if (y + height > Height - 16) y = anchor.y - height - 6;
            y = Math.Max(50, Math.Min(y, Height - height - 16));
            return new Rect(x, y, width, height);
        }
    }
}
