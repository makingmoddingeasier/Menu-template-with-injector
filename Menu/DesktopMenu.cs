using System;
using System.Collections.Generic;
using FMenuTemplate.Initialization;
using FMenuTemplate.Mods;
using UnityEngine;
using static FMenuTemplate.Menu.MenuState;
using MenuButton = FMenuTemplate.Menu.ButtonHandler.Button;

namespace FMenuTemplate.Menu
{
    [DefaultExecutionOrder(1800)]
    internal sealed class DesktopMenu : MonoBehaviour
    {
        private sealed class ControlMotion
        {
            public float Hover, Selected, Press;
            public bool WantHover, WantSelected;
        }
        private static DesktopMenu? instance;
        private readonly Dictionary<string, ControlMotion> controls = new Dictionary<string, ControlMotion>();
        private readonly List<MenuButton> themeChoices = new List<MenuButton>();
        private bool themePickerOpen, themeKeyboard;
        private int themeFocus;
        private float themeOpacity;
        private Rect themeAnchor;
        private Vector2 themeScroll;
        private Rect window;
        private bool positioned, wasOpen, savedVisible, pageKnown, lastActive, markerKnown;
        private CursorLockMode savedLock;
        private float visibility, pageOpenedAt, markerY, markerTarget;
        private Category lastPage;
        private int lastPageNumber;
        private Vector2 sidebarScroll;
        private GUIStyle title = null!, body = null!, small = null!, button = null!;
        private Texture2D? disc;
        private const float X = 168, Right = 740;

        private void Awake()
        {
            instance = this;
            foreach (var item in ModButtons.buttons)
                if (item.Page == Category.Themes && item.isSelected != null) themeChoices.Add(item);
        }
        public static void SetOpen(bool open)
        {
            Main.PCMenuOpen = Main.InPcCondition = open;
            instance?.SyncOpen();
            if (open) Autobranch.Instance?.Suspend();
        }
        private void SyncOpen()
        {
            if (wasOpen == Main.PCMenuOpen) return;
            wasOpen = Main.PCMenuOpen;
            if (wasOpen)
            {
                savedLock = Cursor.lockState;
                savedVisible = Cursor.visible;
                pageOpenedAt = Time.unscaledTime;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = savedLock;
                Cursor.visible = savedVisible;
                themePickerOpen = false;
                themeOpacity = 0;
            }
        }
        private void LateUpdate()
        {
            SyncOpen();
            float dt = Time.unscaledDeltaTime;
            visibility = DesktopMotion.Follow(visibility, Main.PCMenuOpen ? 1 : 0, 22, dt, AnimationsEnabled);
            themeOpacity = DesktopMotion.Follow(themeOpacity, themePickerOpen ? 1 : 0, 24, dt, AnimationsEnabled);
            foreach (var state in controls.Values)
            {
                state.Hover = DesktopMotion.Follow(state.Hover, state.WantHover ? 1 : 0, 18, dt, AnimationsEnabled);
                state.Selected = DesktopMotion.Follow(state.Selected, state.WantSelected ? 1 : 0, 17, dt, AnimationsEnabled);
                state.Press = DesktopMotion.Follow(state.Press, 0, 19, dt, AnimationsEnabled);
                state.WantHover = false;
            }
            if (markerKnown) markerY = DesktopMotion.Follow(markerY, markerTarget, 18, dt, AnimationsEnabled);
            if (wasOpen && Application.isFocused) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        }
        private void OnGUI()
        {
            float alpha = AnimationsEnabled ? visibility : Main.PCMenuOpen ? 1 : 0;
            if (!Main.PCMenuOpen && alpha < 0.008f) return;
            if (Main.PCMenuOpen && Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape)
            {
                if (themePickerOpen) themePickerOpen = false;
                else SetOpen(false);
                Event.current.Use();
            }
            if (themePickerOpen && Event.current.type == EventType.KeyDown && themeChoices.Count > 0)
            {
                var key = Event.current.keyCode;
                if (key == KeyCode.UpArrow || key == KeyCode.DownArrow)
                {
                    themeFocus = (themeFocus + (key == KeyCode.DownArrow ? 1 : themeChoices.Count - 1)) % themeChoices.Count;
                    themeKeyboard = true;
                    themeScroll.y = Mathf.Clamp(themeFocus * 34, 0, Math.Max(0, themeChoices.Count * 34 - (DesktopLayout.ThemePopup(themeAnchor, themeChoices.Count).height - 44)));
                    Event.current.Use();
                }
                else if (key == KeyCode.Return || key == KeyCode.KeypadEnter)
                {
                    Activate(themeChoices[themeFocus]);
                    themePickerOpen = false;
                    Event.current.Use();
                }
            }
            EnsureStyles();
            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            bool oldEnabled = GUI.enabled;
            int oldDepth = GUI.depth;
            try
            {
                GUI.depth = -10000;
                GUI.color = new Color(1, 1, 1, alpha);
                float scale = DesktopLayout.Scale(Screen.width, Screen.height);
                if (!positioned)
                {
                    window = new Rect((Screen.width / scale - DesktopLayout.Width) / 2,
                        (Screen.height / scale - DesktopLayout.Height) / 2, DesktopLayout.Width, DesktopLayout.Height);
                    positioned = true;
                }
                window = DesktopLayout.Clamp(window, Screen.width, Screen.height, scale);
                float reveal = DesktopMotion.Ease(alpha);
                if (themePickerOpen && Event.current.type == EventType.MouseDown)
                {
                    var screenWindow = new Rect(window.x * scale, (window.y + (1 - reveal) * 3) * scale,
                        window.width * scale, window.height * scale);
                    if (!screenWindow.Contains(Event.current.mousePosition))
                    {
                        themePickerOpen = false;
                        Event.current.Use();
                    }
                }
                GUI.matrix = Matrix4x4.Scale(Vector3.one * scale)
                    * Matrix4x4.Translate(new Vector3(0, (1 - reveal) * 3, 0));
                Surface(new Rect(window.x - 3, window.y + 4, window.width + 6, window.height + 2), 5, new Color(0, 0, 0, 0.12f));
                GUI.enabled = oldEnabled && Main.PCMenuOpen && alpha > 0.45f;
                window = GUI.Window(0x46A173, window, DrawWindow, "", GUIStyle.none);
            }
            finally { GUI.matrix = oldMatrix; GUI.color = oldColor; GUI.enabled = oldEnabled; GUI.depth = oldDepth; }
        }
        private void DrawWindow(int id)
        {
            bool modal = themePickerOpen;
            if (modal && Event.current.type == EventType.MouseDown
                && !DesktopLayout.ThemePopup(themeAnchor, themeChoices.Count).Contains(Event.current.mousePosition))
            {
                themePickerOpen = false;
                Event.current.Use();
            }
            Surface(new Rect(0, 0, 760, 460), 4, Alpha(MenuTheme.MutedText, 0.23f));
            Surface(new Rect(1, 1, 758, 458), 3, Alpha(MenuTheme.Background, 0.84f));
            Surface(new Rect(1, 1, 758, 41), 3, Alpha(MenuTheme.RowFill, 0.48f));
            Fill(new Rect(1, 33, 758, 9), Alpha(MenuTheme.RowFill, 0.30f));
            Fill(new Rect(1, 43, 147, 389), Alpha(MenuTheme.RowFill, 0.28f));
            Rule(1, 42, 758);
            Fill(new Rect(148, 43, 1, 389), Alpha(MenuTheme.MutedText, 0.13f));
            Rule(1, 432, 758);
            bool previousEnabled = GUI.enabled;
            GUI.enabled = previousEnabled && !modal;
            Text("F", new Rect(16, 8, 80, 26), title, MenuTheme.Text);
            Text(PluginInfo.DisplayVersion + "   |   FPS: " + fps, new Rect(502, 10, 168, 23), small, MenuTheme.MutedText);
            if (Press(new Rect(684, 8, 57, 26), "Close")) { MenuSounds.Play(MenuSoundKind.Navigate); SetOpen(false); }
            DrawSidebar();
            DrawPage();
            string toast = MenuView.ToastText;
            Text(toast.Length > 0 ? toast : "Left Alt / Escape to close", new Rect(16, 438, 724, 17), small, MenuTheme.MutedText);
            GUI.DragWindow(new Rect(0, 0, 490, 41));
            GUI.enabled = previousEnabled;
            if (themePickerOpen || themeOpacity > 0.008f) DrawThemePicker();
        }
        private void DrawSidebar()
        {
            if (Sidebar("Main", new Rect(10, 59, 128, 30), !showActiveOnly && currentPage == Category.Base, 59)) Navigate("ReturnButton");
            if (Sidebar("Enabled", new Rect(10, 95, 128, 30), showActiveOnly, 95)) Navigate("ActiveTab");
            Rule(18, 138, 113);
            int count = 0;
            foreach (var item in ModButtons.buttons) if (item.Page == Category.Base && !item.isToggle) count++;
            float navWidth = count * 32 > 220 ? 113 : 128;
            sidebarScroll = GUI.BeginScrollView(new Rect(10, 151, 132, 220), sidebarScroll,
                new Rect(0, 0, navWidth + 2, Math.Max(220, count * 32)));
            int row = 0;
            foreach (var item in ModButtons.buttons)
            {
                if (item.Page != Category.Base || item.isToggle) continue;
                string label = MenuView.ButtonText(item);
                bool selected = !showActiveOnly && label == MenuTheme.CategoryName(ButtonHandler.SidebarPage);
                float y = row++ * 32;
                if (Sidebar(label, new Rect(0, y, navWidth, 30), selected, 151 + y - sidebarScroll.y)) Activate(item);
            }
            GUI.EndScrollView();
            if (markerKnown && (markerTarget < 138 || markerTarget >= 151 && markerTarget < 349))
                Surface(new Rect(6, markerY + 7, 2, 16), 1, MenuTheme.Accent);
        }
        private void SyncPage()
        {
            if (!pageKnown || lastPage != currentPage || lastPageNumber != currentCategoryPage || lastActive != showActiveOnly)
            {
                pageKnown = true;
                lastPage = currentPage;
                lastPageNumber = currentCategoryPage;
                lastActive = showActiveOnly;
                pageOpenedAt = Time.unscaledTime;
                if (currentPage != Category.Settings || showActiveOnly) themePickerOpen = false;
            }
        }
        private void DrawPage()
        {
            var source = ButtonHandler.GetButtonInfoByPage(currentPage);
            int pages = Math.Max(1, (source.Count + ButtonsPerPage - 1) / ButtonsPerPage);
            currentCategoryPage = Mathf.Clamp(currentCategoryPage, 0, pages - 1);
            SyncPage();
            float elapsed = Time.unscaledTime - pageOpenedAt;
            Text(showActiveOnly ? "Enabled" : MenuTheme.CategoryName(currentPage), new Rect(X, 59, 440, 28), title, MenuTheme.Text);
            Text((currentCategoryPage + 1) + " / " + pages, new Rect(Right - 48, 63, 48, 20), small, MenuTheme.MutedText);
            Rule(X, 99, Right - X);
            float top = 114;
            if (ButtonHandler.IsPointerPage)
            {
                DrawPointerPreview(new Rect(X, 110, Right - X, 68));
                top = 190;
            }
            if (source.Count == 0) Text(showActiveOnly ? "Nothing enabled" : "No buttons yet", new Rect(X + 12, top, Right - X, 32), body, MenuTheme.MutedText);
            int start = currentCategoryPage * ButtonsPerPage;
            for (int i = start; i < Math.Min(source.Count, start + ButtonsPerPage); i++)
                Feature(new Rect(X, top + (i - start) * 36, Right - X, 32), source[i], DesktopMotion.Reveal(elapsed, i - start, AnimationsEnabled));
            if (!showActiveOnly && currentPage == Category.Movement)
                Text("Hold either grip. Look toward the next branch.", new Rect(X + 12, 352, Right - X - 12, 22), small, MenuTheme.MutedText);
            Navigation("Back", ButtonHandler.BackCommand, new Rect(X, 386, 83, 28), ButtonHandler.CanGoBack(pages));
            Navigation("Home", "ReturnButton", new Rect(X + 91, 386, 83, 28), true);
            Navigation("Next", ">", new Rect(Right - 83, 386, 83, 28), pages > 1);
        }
        private void Feature(Rect rect, MenuButton item, float reveal)
        {
            rect.y += (1 - reveal) * 3;
            if (item.buttonText == "Choose Theme") themeAnchor = rect;
            bool selected = item.isSelected != null ? item.isSelected() : item.isToggle && item.Enabled;
            var motion = Control("feature:" + item.buttonText, rect, selected);
            var beforeColor = GUI.color;
            bool beforeEnabled = GUI.enabled;
            try
            {
                GUI.color = new Color(beforeColor.r, beforeColor.g, beforeColor.b, beforeColor.a * reveal);
                GUI.enabled = beforeEnabled && reveal > 0.55f;
                var drawn = new Rect(rect.x + motion.Press, rect.y + motion.Press * 0.5f, rect.width - motion.Press * 2, rect.height);
                Surface(drawn, 4, Alpha(MenuTheme.MutedText, motion.Hover * 0.065f + motion.Press * 0.065f));
                Fill(new Rect(rect.x + 12, rect.yMax - 1, rect.width - 24, 1), Alpha(MenuTheme.MutedText, 0.065f + motion.Hover * 0.055f));
                Text(MenuView.ButtonText(item), new Rect(drawn.x + 12, drawn.y, drawn.width - 78, drawn.height), body,
                    Color.Lerp(MenuTheme.Text, MenuTheme.Accent, item.isSelected != null ? motion.Selected * 0.7f : motion.Hover * 0.15f));
                if (item.isToggle)
                {
                    var toggle = new Rect(drawn.xMax - 44, drawn.y + 8, 32, 16);
                    Surface(toggle, 8, Color.Lerp(Alpha(MenuTheme.MutedText, 0.22f), Alpha(MenuTheme.Accent, 0.8f), motion.Selected));
                    Surface(new Rect(toggle.x + 3 + motion.Selected * 16, toggle.y + 3, 10, 10), 5,
                        Color.Lerp(MenuTheme.MutedText, Color.white, motion.Selected));
                }
                else if (item.buttonText == "Choose Theme")
                    Text("Change", new Rect(drawn.xMax - 60, drawn.y, 48, drawn.height), small, MenuTheme.MutedText);
                else if (item.isSelected != null && motion.Selected > 0.01f)
                    Text("SET", new Rect(drawn.xMax - 42, drawn.y, 32, drawn.height), small, Alpha(MenuTheme.Accent, motion.Selected));
                if (GUI.Button(rect, "", GUIStyle.none)) Activate(item);
            }
            finally { GUI.color = beforeColor; GUI.enabled = beforeEnabled; }
        }
        private bool Sidebar(string label, Rect rect, bool selected, float absoluteY)
        {
            if (selected)
            {
                markerTarget = absoluteY;
                if (!markerKnown) { markerY = markerTarget; markerKnown = true; }
            }
            return Press(rect, label, selected, false, "nav:" + label);
        }
        private void Navigation(string label, string action, Rect rect, bool enabled)
        {
            bool previous = GUI.enabled;
            GUI.enabled = previous && enabled;
            Surface(rect, 4, Alpha(MenuTheme.MutedText, enabled ? 0.18f : 0.065f));
            Surface(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), 3, Alpha(MenuTheme.Background, 0.8f));
            if (Press(rect, label)) Navigate(action);
            GUI.enabled = previous;
        }
        private ControlMotion Control(string key, Rect rect, bool selected)
        {
            if (!controls.TryGetValue(key, out var state))
            {
                state = new ControlMotion { Selected = selected ? 1 : 0 };
                controls.Add(key, state);
            }
            state.WantHover = GUI.enabled && rect.Contains(Event.current.mousePosition);
            state.WantSelected = selected;
            if (state.WantHover && Event.current.type == EventType.MouseDown && Event.current.button == 0) state.Press = AnimationsEnabled ? 1 : 0;
            if (!AnimationsEnabled) { state.Hover = state.WantHover ? 1 : 0; state.Selected = selected ? 1 : 0; state.Press = 0; }
            return state;
        }
        private bool Press(Rect rect, string label, bool selected = false, bool centered = true, string? key = null)
        {
            var motion = Control(key ?? "button:" + label, rect, selected);
            Surface(rect, 3, Alpha(MenuTheme.MutedText, motion.Selected * 0.08f));
            Surface(rect, 4, Alpha(MenuTheme.MutedText, motion.Hover * 0.07f + motion.Press * 0.06f));
            var textRect = centered ? rect : new Rect(rect.x + 12, rect.y, rect.width - 13, rect.height);
            Text(label, textRect, centered ? button : body,
                !GUI.enabled ? MenuTheme.DisabledText : Color.Lerp(MenuTheme.Text, MenuTheme.Accent, motion.Selected));
            return GUI.Button(rect, "", GUIStyle.none);
        }
        private void Navigate(string command) => Activate(new MenuButton(command, Category.Base, false, false, null));
        private void Activate(MenuButton item)
        {
            MenuSounds.PlayFor(item);
            if (item.buttonText == "Choose Theme")
            {
                themePickerOpen = true;
                themeKeyboard = false;
                themeScroll = Vector2.zero;
                themeFocus = 0;
                for (int i = 0; i < themeChoices.Count; i++)
                    if (themeChoices[i].isSelected!()) { themeFocus = i; break; }
                return;
            }
            ButtonHandler.Toggle(item);
        }

        private void DrawThemePicker()
        {
            var rect = DesktopLayout.ThemePopup(themeAnchor, themeChoices.Count);
            var beforeColor = GUI.color;
            bool beforeEnabled = GUI.enabled;
            try
            {
                float alpha = AnimationsEnabled ? themeOpacity : themePickerOpen ? 1 : 0;
                GUI.color = new Color(beforeColor.r, beforeColor.g, beforeColor.b, beforeColor.a * alpha);
                GUI.enabled = beforeEnabled && themePickerOpen && alpha > 0.45f;
                if (Event.current.type == EventType.MouseMove) themeKeyboard = false;
                Surface(new Rect(rect.x - 2, rect.y + 3, rect.width + 4, rect.height + 2), 5, new Color(0, 0, 0, 0.18f));
                Surface(rect, 4, Alpha(MenuTheme.MutedText, 0.3f));
                Surface(new Rect(rect.x + 1, rect.y + 1, rect.width - 2, rect.height - 2), 3, MenuTheme.Background);
                Text("Theme", new Rect(rect.x + 12, rect.y + 7, rect.width - 84, 23), body, MenuTheme.Text);
                if (Press(new Rect(rect.xMax - 59, rect.y + 7, 48, 23), "Close", key: "theme-close")) themePickerOpen = false;
                Rule(rect.x + 12, rect.y + 33, rect.width - 24);
                var viewport = new Rect(rect.x + 8, rect.y + 38, rect.width - 16, rect.height - 44);
                themeScroll = GUI.BeginScrollView(viewport, themeScroll, new Rect(0, 0, viewport.width - 16, themeChoices.Count * 34));
                for (int i = 0; i < themeChoices.Count; i++)
                {
                    var item = themeChoices[i];
                    var row = new Rect(0, i * 34, viewport.width - 18, 30);
                    bool selected = item.isSelected!();
                    var motion = Control("theme:" + item.buttonText, row, selected);
                    float focus = themeKeyboard && themeFocus == i ? 0.08f : 0;
                    Surface(row, 2, Alpha(MenuTheme.MutedText, motion.Hover * 0.08f + motion.Selected * 0.06f + focus));
                    MenuTheme.TryPreview(item.buttonText, out var background, out var foreground, out var accent);
                    Surface(new Rect(row.x + 7, row.y + 6, 27, 18), 2, Alpha(MenuTheme.MutedText, 0.4f));
                    Fill(new Rect(row.x + 8, row.y + 7, 25, 16), background);
                    Fill(new Rect(row.x + 8, row.y + 7, 3, 16), accent);
                    Fill(new Rect(row.x + 15, row.y + 14, 11, 1), foreground);
                    Text(item.buttonText, new Rect(row.x + 43, row.y, row.width - 107, row.height), body, MenuTheme.Text);
                    if (selected) Text("Selected", new Rect(row.xMax - 56, row.y, 54, row.height), small, MenuTheme.MutedText);
                    if (GUI.Button(row, "", GUIStyle.none)) { Activate(item); themePickerOpen = false; }
                }
                GUI.EndScrollView();
            }
            finally { GUI.color = beforeColor; GUI.enabled = beforeEnabled; }
        }
        private static Color Alpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);
        private static void Fill(Rect rect, Color color)
        {
            var before = GUI.color;
            GUI.color = new Color(color.r, color.g, color.b, color.a * before.a);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = before;
        }
        private static void Surface(Rect rect, float radius, Color color)
        {
            // The rounded overload uses its explicit tint rather than the current GUI color.
            var tint = new Color(color.r, color.g, color.b, color.a * GUI.color.a);
            GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0, tint, 0, radius);
        }
        private static void Rule(float x, float y, float width) => Fill(new Rect(x, y, width, 1), Alpha(MenuTheme.MutedText, 0.14f));
        private static void Text(string text, Rect rect, GUIStyle style, Color color) { style.normal.textColor = color; GUI.Label(rect, text, style); }

        private void DrawPointerPreview(Rect rect)
        {
            for (int y = 0; y < 2; y++)
            for (int x = 0; x < 14; x++)
                Fill(new Rect(rect.x + x * rect.width / 14, rect.y + y * rect.height / 2, rect.width / 14 + 0.5f, rect.height / 2),
                    (x + y) % 2 == 0 ? new Color32(59, 59, 64, 255) : new Color32(88, 88, 95, 255));
            var start = new Vector2(rect.x + 22, rect.center.y - 6);
            var end = new Vector2(rect.xMax - 38, rect.center.y - 6);
            var control = (start + end) / 2 + Vector2.up * 28;
            var previous = start;
            for (int i = 1; i <= 24; i++)
            {
                float t = i / 24f;
                var point = GunPointerSettings.Style == GunLineStyle.Straight ? Vector2.Lerp(start, end, t)
                    : (1 - t) * (1 - t) * start + 2 * (1 - t) * t * control + t * t * end;
                Stroke(previous, point, GunPointerSettings.Width * 1000, GunPointerSettings.Color);
                previous = point;
            }
            float diameter = MenuPointerSettings.Diameter / 0.07f * 28;
            var color = MenuPointerSettings.Color;
            switch (MenuPointerSettings.Style)
            {
                case PointerStyle.Ring:
                    for (int i = 0; i < 32; i++)
                    {
                        float a = i * Mathf.PI / 16, b = (i + 1) * Mathf.PI / 16;
                        Stroke(end + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * diameter / 2,
                            end + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * diameter / 2, diameter * 0.15f, color);
                    }
                    break;
                case PointerStyle.Cross:
                    Fill(new Rect(end.x - diameter / 2, end.y - diameter * 0.1f, diameter, diameter * 0.2f), color);
                    Fill(new Rect(end.x - diameter * 0.1f, end.y - diameter / 2, diameter * 0.2f, diameter), color);
                    break;
                case PointerStyle.Cube: Fill(new Rect(end.x - diameter / 2, end.y - diameter / 2, diameter, diameter), color); break;
                case PointerStyle.Diamond:
                    var matrix = GUI.matrix;
                    GUIUtility.RotateAroundPivot(45, end);
                    Fill(new Rect(end.x - diameter * 0.35f, end.y - diameter * 0.35f, diameter * 0.7f, diameter * 0.7f), color);
                    GUI.matrix = matrix;
                    break;
                default:
                    var before = GUI.color;
                    GUI.color = new Color(color.r, color.g, color.b, before.a);
                    GUI.DrawTexture(new Rect(end.x - diameter / 2, end.y - diameter / 2, diameter, diameter), disc!);
                    GUI.color = before;
                    break;
            }
        }

        private static void Stroke(Vector2 from, Vector2 to, float width, Color color)
        {
            var matrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(to.y - from.y, to.x - from.x) * Mathf.Rad2Deg, from);
            Fill(new Rect(from.x, from.y - width / 2, Vector2.Distance(from, to) + 1, width), color);
            GUI.matrix = matrix;
        }

        private void EnsureStyles()
        {
            if (title != null) return;
            title = MakeStyle(16, FontStyle.Bold, TextAnchor.MiddleLeft);
            body = MakeStyle(13, FontStyle.Normal, TextAnchor.MiddleLeft);
            small = MakeStyle(11, FontStyle.Normal, TextAnchor.MiddleLeft);
            button = MakeStyle(12, FontStyle.Normal, TextAnchor.MiddleCenter);
            disc = new Texture2D(64, 64, TextureFormat.RGBA32, false) { name = "F.DesktopDisc", filterMode = FilterMode.Bilinear };
            var pixels = new Color[64 * 64];
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++) pixels[y * 64 + x] = new Color(1, 1, 1, Mathf.Clamp01(31.5f - Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f))));
            disc.SetPixels(pixels);
            disc.Apply(false, true);
        }

        private static GUIStyle MakeStyle(int size, FontStyle weight, TextAnchor alignment)
            => new GUIStyle(GUI.skin.label) { font = MenuResources.Font, fontSize = size, fontStyle = weight,
                alignment = alignment, wordWrap = false, clipping = TextClipping.Clip, padding = new RectOffset(0, 0, 0, 0) };

        private void OnDisable() { if (instance == this) SetOpen(false); visibility = 0; }
        private void OnDestroy()
        {
            if (instance == this) { SetOpen(false); instance = null; }
            if (disc != null) Destroy(disc);
        }
    }
}
