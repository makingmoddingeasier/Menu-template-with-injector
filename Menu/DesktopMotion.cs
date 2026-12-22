using System;

namespace FMenuTemplate.Menu
{
    internal static class DesktopMotion
    {
        // Called once per frame, never once per IMGUI event.
        public static float Follow(float current, float target, float speed, float dt, bool animated)
        {
            if (!animated) return target;
            if (dt <= 0) return current;
            float value = target + (current - target) * (float)Math.Exp(-speed * Math.Min(dt, 0.1f));
            return Math.Abs(target - value) < 0.0005f ? target : value;
        }
        public static float Ease(float value)
        {
            value = Math.Max(0, Math.Min(1, value));
            return 1 - (1 - value) * (1 - value) * (1 - value);
        }
        public static float Reveal(float elapsed, int row, bool animated)
            => animated ? Ease((elapsed - row * 0.014f) / 0.18f) : 1;
    }
}
