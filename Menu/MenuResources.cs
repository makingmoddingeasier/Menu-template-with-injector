using System;
using System.Collections.Generic;
using UnityEngine;

namespace FMenuTemplate.Menu
{
    internal static class MenuResources
    {
        private static Font? font;
        private static Material? pointer;
        private static Material? gunLine;
        private static Material? gunMarker;
        private static readonly Dictionary<int, Sprite> Sprites = new Dictionary<int, Sprite>();
        public static Font Font
        {
            get
            {
                if (font == null)
                {
                    try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); }
                    catch (ArgumentException) { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); }
                }
                return font ?? throw new InvalidOperationException("No built-in UI font was available.");
            }
        }

        public static Material Pointer
        {
            get
            {
                if (pointer == null) pointer = CreateMaterial();
                SetColor(pointer, MenuTheme.Accent);
                return pointer;
            }
        }

        public static Material GunLine
        {
            get { if (gunLine == null) gunLine = CreateMaterial(); SetColor(gunLine, Color.white); return gunLine; }
        }

        public static Material GunMarker
        {
            get { if (gunMarker == null) gunMarker = CreateMaterial(); return gunMarker; }
        }

        public static void RefreshAccent()
        {
            if (pointer != null) SetColor(pointer, MenuTheme.Accent);
            SetMarkerColor(MenuPointerSettings.Color);
        }

        public static void SetMarkerColor(Color color) => SetColor(GunMarker, color);

        private static Material CreateMaterial()
        {
            var material = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Universal Render Pipeline/Unlit")
                ?? Shader.Find("Unlit/Color") ?? Shader.Find("GUI/Text Shader"));
            material.renderQueue = 3100;
            material.enableInstancing = true;
            return material;
        }

        private static void SetColor(Material material, Color color)
        {
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        }

        public static Sprite Rounded(int radius)
        {
            if (Sprites.TryGetValue(radius, out var cached)) return cached;
            int side = radius * 2 + 4;
            var pixels = new Color[side * side];
            for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                float dx = Mathf.Max(Mathf.Abs(x + 0.5f - side * 0.5f) - 2f, 0f);
                float dy = Mathf.Max(Mathf.Abs(y + 0.5f - side * 0.5f) - 2f, 0f);
                pixels[y * side + x] = new Color(1, 1, 1, Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy)));
            }
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false)
                { name = $"F.Round.{radius}", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            texture.SetPixels(pixels);
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, side, side), Vector2.one * 0.5f,
                100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            Sprites.Add(radius, sprite);
            return sprite;
        }

        public static void Release()
        {
            foreach (var sprite in Sprites.Values)
            {
                UnityEngine.Object.Destroy(sprite.texture);
                UnityEngine.Object.Destroy(sprite);
            }
            Sprites.Clear();
            if (pointer != null) UnityEngine.Object.Destroy(pointer);
            if (gunLine != null) UnityEngine.Object.Destroy(gunLine);
            if (gunMarker != null) UnityEngine.Object.Destroy(gunMarker);
            pointer = null;
            gunLine = gunMarker = null;
            PointerGeometry.Release();
            MenuSounds.Release();
            font = null;
        }
    }
}
