using System;
using System.Linq;
using FMenuTemplate.Initialization;
using FMenuTemplate.Mods;
using UnityEngine;
using UnityEngine.UI;
using static FMenuTemplate.Menu.MenuState;
using MenuButton = FMenuTemplate.Menu.ButtonHandler.Button;

namespace FMenuTemplate.Menu
{
    internal static class MenuView
    {
        public const float PixelScale = MenuTheme.PixelScale;
        private static Text? fpsLabel;
        private static int displayedFPS = -1;
        private static string toast = "";
        private static float toastUntil;
        public static string ToastText => Time.unscaledTime < toastUntil ? toast : "";

        public static void Build(bool opening)
        {
            if (menuObj == null) return;
            displayedFPS = -1;
            MenuResources.RefreshAccent();
            var source = ButtonHandler.GetButtonInfoByPage(currentPage);
            int pages = Math.Max(1, (source.Count + ButtonsPerPage - 1) / ButtonsPerPage);
            currentCategoryPage = Mathf.Clamp(currentCategoryPage, 0, pages - 1);
            var visible = source.Skip(currentCategoryPage * ButtonsPerPage).Take(ButtonsPerPage).ToArray();
            float width = MenuTheme.Width;
            float contentWidth = width - MenuTheme.Padding * 2f;
            bool pointerPreview = ButtonHandler.IsPointerPage;
            float rowsTop = MenuTheme.RowsTop + (pointerPreview ? 124f : 0f);
            float body = visible.Length == 0 ? 80f : visible.Length * MenuTheme.RowPitch - MenuTheme.RowGap;
            float footer = rowsTop + body + 18f;
            float height = footer + 58f;
            canvasObj = new GameObject("F.Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            var rect = (RectTransform)canvasObj.transform;
            rect.SetParent(menuObj.transform, false);
            rect.sizeDelta = new Vector2(MenuTheme.Width, height);
            rect.localRotation = Quaternion.Euler(180f, 90f, 90f);
            rect.localScale = Vector3.one * PixelScale;
            rect.localPosition = new Vector3(0.05f, 0, (576f - height) * PixelScale * 0.5f);
            var canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;
            canvasObj.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 3f;

            background = Panel(rect, "Border", 0, 0, MenuTheme.Width, height, 12, MenuTheme.Accent).gameObject;
            Panel(rect, "Background", 2, 2, MenuTheme.Width - 4, height - 4, 10, MenuTheme.Background);
            title = Label(rect, "Title", PluginInfo.Name, 16, 12, 104, 43, MenuTheme.TitleFontSize, MenuTheme.Accent, true);
            fpsLabel = Label(rect, "FPS", "", 120, 23, width - 136, 24, 15, MenuTheme.Text, false, TextAnchor.MiddleRight);
            Panel(rect, "Header divider", MenuTheme.Padding, 63, contentWidth, 1, 0, MenuTheme.Line);
            categorytitle = Label(rect, "Category", "", 16, 76, width - 150, 25, 20, MenuTheme.Text);
            Label(rect, "Page", $"{currentCategoryPage + 1} / {pages}", width - 116, 78, 100, 23, 16, MenuTheme.MutedText, false, TextAnchor.MiddleRight);
            if (visible.Length == 0)
                Label(rect, "Empty", showActiveOnly ? "Nothing enabled" : "No buttons yet", MenuTheme.Padding, MenuTheme.RowsTop, contentWidth, 80,
                    21, MenuTheme.MutedText, false, TextAnchor.MiddleCenter);
            if (pointerPreview) BuildPointerPreview(rect, contentWidth);
            for (int i = 0; i < visible.Length; i++) BuildRow(rect, visible[i], rowsTop + i * MenuTheme.RowPitch, i);
            Navigation(rect, "Back", ButtonHandler.BackCommand, MenuTheme.Padding, footer, 86, ButtonHandler.CanGoBack(pages));
            Navigation(rect, "Home", "ReturnButton", MenuTheme.Padding + 96, footer, contentWidth - 192, true);
            Navigation(rect, "Next", ">", width - MenuTheme.Padding - 86, footer, 86, pages > 1);
            canvasObj.AddComponent<MenuMotion>().Initialize(opening);
            UpdateStatus();
        }

        private static void BuildRow(Transform parent, MenuButton button, float top, int index)
        {
            bool choice = button.isSelected != null;
            bool on = choice ? button.isSelected!() : button.isToggle && button.Enabled;
            float width = MenuTheme.Width - MenuTheme.Padding * 2f;
            var row = Panel(parent, button.buttonText, MenuTheme.Padding, top, width, MenuTheme.RowHeight, 5, on ? MenuTheme.Accent : MenuTheme.Line);
            var fill = Panel(row.transform, "Fill", 1, 1, width - 2, MenuTheme.RowHeight - 2, 4, on ? MenuTheme.EnabledFill : MenuTheme.RowFill);
            Target(row, button, fill, index * MenuTheme.RowStagger);
            Label(row.transform, "Label", ButtonText(button), 13, 0, button.isToggle || choice ? width - 84 : width - 26,
                MenuTheme.RowHeight, MenuTheme.RowFontSize, MenuTheme.Text);
            if (button.isToggle || choice)
                Label(row.transform, "State", choice ? on ? "SET" : "" : on ? "ON" : "OFF", width - 66, 0, 52, MenuTheme.RowHeight, 15,
                    on ? MenuTheme.Accent : MenuTheme.MutedText, false, TextAnchor.MiddleRight);
        }

        public static string ButtonText(MenuButton button)
        {
            switch (button.buttonText)
            {
                case "ActiveTab": return "Enabled";
                case "Choose Theme": return "Theme: " + MenuTheme.Name;
                case "Pointer Settings": return "Gun Pointer";
                case "Pointer Style": return "Marker: " + MenuPointerSettings.StyleName;
                case "Pointer Size": return "Size: " + MenuPointerSettings.SizeName;
                case "Pointer Color": return "Color: " + MenuPointerSettings.ColorName;
                case "Line Style": return "Line: " + GunPointerSettings.StyleName;
                case "Line Width": return "Width: " + GunPointerSettings.WidthName;
                case "Line Color": return "Line Color: " + GunPointerSettings.ColorName;
                case "Gun Range": return "Range: " + GunPointerSettings.Range + "m";
                case "Branch Pace": return "Pace: " + AutobranchSettings.Pace;
                case "Branch Reach": return "Reach: " + AutobranchSettings.Reach;
                case "Sound Style": return "Sound: " + MenuSoundSettings.StyleName;
                case "Sound Volume": return MenuSoundSettings.VolumeName;
                default: return button.buttonText;
            }
        }

        private static void BuildPointerPreview(Transform parent, float width)
        {
            var preview = Panel(parent, "Pointer preview", MenuTheme.Padding, MenuTheme.RowsTop, width, 112, 5, MenuTheme.Line);
            Panel(preview.transform, "Fill", 1, 1, width - 2, 110, 4, MenuTheme.RowFill);
            Label(preview.transform, "Details", GunPointerSettings.StyleName + " line / " + MenuPointerSettings.StyleName,
                14, 5, width - 28, 24, 14, MenuTheme.MutedText);
            float tile = (width - 24) / 8;
            for (int y = 0; y < 2; y++)
            for (int x = 0; x < 8; x++)
                Panel(preview.transform, "Preview stage", 12 + x * tile, 34 + y * 32, tile, 32, 0,
                    (x + y) % 2 == 0 ? new Color32(59,59,64,255) : new Color32(88,88,95,255));
            var model = new GameObject("Gun ray preview");
            model.transform.SetParent(preview.transform, false);
            model.AddComponent<GunPointerPreview>().Initialize(width);
        }

        private static void Navigation(Transform parent, string text, string action, float x, float y, float width, bool enabled)
        {
            var row = Panel(parent, text, x, y, width, 44, 5, MenuTheme.Line);
            var fill = Panel(row.transform, "Fill", 1, 1, width - 2, 42, 4, MenuTheme.RowFill);
            Label(row.transform, "Label", text, 0, 0, width, 44, MenuTheme.NavigationFontSize, enabled ? MenuTheme.Text : MenuTheme.DisabledText,
                false, TextAnchor.MiddleCenter);
            if (enabled) Target(row, new MenuButton(action, Category.Base, false, false, null), fill, 0);
        }

        public static void ShowToast(string text) { toast = text; toastUntil = Time.unscaledTime + 1.6f; }
        public static void ClearToast() { toast = ""; toastUntil = 0; }

        public static void UpdateStatus()
        {
            if (categorytitle != null)
                categorytitle.text = Time.unscaledTime < toastUntil ? toast
                    : showActiveOnly ? "Enabled" : MenuTheme.CategoryName(currentPage);
            if (fpsLabel != null && displayedFPS != fps)
            {
                displayedFPS = fps;
                fpsLabel.text = $"{PluginInfo.DisplayVersion} | FPS: {fps}";
            }
        }

        private static void Target(Image image, MenuButton button, Image fill, float delay)
        {
            var size = image.rectTransform.sizeDelta;
            var collider = image.gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(size.x * 0.5f, -size.y * 0.5f, -5f);
            collider.size = new Vector3(size.x, size.y, 14f);
            collider.isTrigger = true;
            image.gameObject.AddComponent<MenuRowMotion>().Initialize(image, fill, button.buttonText, delay);
            image.gameObject.AddComponent<ButtonHandler.BtnCollider>().clickedButton = button;
        }

        private static Image Panel(Transform parent, string name, float x, float y, float width, float height, int radius, Color color)
        {
            var image = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            if (radius > 0) { image.sprite = MenuResources.Rounded(radius); image.type = Image.Type.Sliced; }
            return image;
        }

        private static Text Label(Transform parent, string name, string text, float x, float y, float width, float height,
            int size, Color color, bool bold = false, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            var label = Rect(parent, name, x, y, width, height).gameObject.AddComponent<Text>();
            label.font = MenuResources.Font;
            label.text = text;
            label.fontSize = size;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.color = color;
            label.alignment = alignment;
            label.supportRichText = false;
            label.raycastTarget = false;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Math.Min(size, 14);
            label.resizeTextMaxSize = size;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }

        private static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }
    }
}
