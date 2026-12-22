using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FMenuTemplate.Mods;
using UnityEngine;
using static FMenuTemplate.Menu.MenuState;

namespace FMenuTemplate.Menu
{
    public static class ButtonHandler
    {
        public static bool IsGunSubpage => currentPage == Category.GunLine || currentPage == Category.GunMarker;
        public static bool IsSettingsSubpage => currentPage == Category.Themes || currentPage == Category.Pointers || currentPage == Category.Sounds || IsGunSubpage;
        public static bool IsPointerPage => !showActiveOnly && (currentPage == Category.Pointers || IsGunSubpage);
        public static Category SidebarPage => IsSettingsSubpage ? Category.Settings : currentPage;
        public static string BackCommand => !showActiveOnly && IsSettingsSubpage && currentCategoryPage == 0
            ? IsGunSubpage ? "PointerBack" : "SettingsBack" : "<";
        public static bool CanGoBack(int pages) => pages > 1 || !showActiveOnly && IsSettingsSubpage;

        public sealed class Button
        {
            public string buttonText;
            public Category Page;
            public bool isToggle;
            public bool Enabled;
            public Action? onEnable;
            public Action? onDisable;
            public Action? onUpdate;
            public Func<bool>? isSelected;

            public Button(string label, Category page, bool isToggle, bool isActive, Action? onEnable,
                Action? onDisable = null, Action? onUpdate = null, Func<bool>? isSelected = null)
            {
                buttonText = label;
                Page = page;
                this.isToggle = isToggle;
                Enabled = isActive;
                this.onEnable = onEnable;
                this.onDisable = onDisable;
                this.onUpdate = onUpdate;
                this.isSelected = isSelected;
            }
        }

        public static List<Button> GetButtonInfoByPage(Category page)
        {
            if (showActiveOnly) return ModButtons.buttons.Where(button => button.isToggle && button.Enabled).ToList();
            var result = ModButtons.buttons.Where(button => button.Page == page).ToList();
            if (page == Category.Base) result.Insert(0, new Button("ActiveTab", Category.Base, false, false, null));
            return result;
        }

        public static void ChangePage(Category page)
        {
            currentPage = page;
            currentCategoryPage = 0;
            showActiveOnly = false;
            MenuView.ClearToast();
            Main.RefreshMenu();
        }

        public static void Toggle(Button button)
        {
            switch (button.buttonText)
            {
                case "<": Navigate(-1); return;
                case ">": Navigate(1); return;
                case "ReturnButton": ChangePage(Category.Base); return;
                case "SettingsBack": ChangePage(Category.Settings); return;
                case "PointerBack": ChangePage(Category.Pointers); return;
                case "ActiveTab":
                    showActiveOnly = true;
                    currentCategoryPage = 0;
                    MenuView.ClearToast();
                    Main.RefreshMenu();
                    return;
            }
            var oldMenu = menuObj;
            try
            {
                if (button.isToggle)
                {
                    button.Enabled = !button.Enabled;
                    if (button.Enabled) button.onEnable?.Invoke();
                    else button.onDisable?.Invoke();
                    MenuView.ShowToast(button.buttonText + (button.Enabled ? ": On" : ": Off"));
                }
                else button.onEnable?.Invoke();
            }
            catch (Exception exception)
            {
                Disable(button);
                Debug.LogException(exception);
                MenuSounds.Play(MenuSoundKind.Error);
                MenuView.ShowToast("Button error: " + button.buttonText);
            }
            if (menuObj == oldMenu) Main.RefreshMenu();
        }

        private static void Navigate(int step)
        {
            int pages = Math.Max(1, (GetButtonInfoByPage(currentPage).Count + ButtonsPerPage - 1) / ButtonsPerPage);
            currentCategoryPage = (currentCategoryPage + step + pages) % pages;
            MenuView.ClearToast();
            Main.RefreshMenu();
        }

        public static void InitializeEnabled()
        {
            foreach (var button in ModButtons.buttons)
            {
                if (!button.Enabled) continue;
                try { button.onEnable?.Invoke(); }
                catch (Exception exception) { Disable(button); Debug.LogException(exception); }
            }
        }

        public static void RunEnabled()
        {
            foreach (var button in ModButtons.buttons)
            {
                if (!button.Enabled || button.onUpdate == null) continue;
                try { button.onUpdate(); }
                catch (Exception exception)
                {
                    Disable(button);
                    Debug.LogException(exception);
                    MenuView.ShowToast("Button error: " + button.buttonText);
                    Main.RefreshMenu();
                }
            }
        }

        private static void Disable(Button button)
        {
            if (!button.Enabled) return;
            button.Enabled = false;
            try { button.onDisable?.Invoke(); }
            catch (Exception exception) { Debug.LogException(exception); }
        }

        public static void DisableAll()
        {
            foreach (var button in ModButtons.buttons) Disable(button);
        }

        public sealed class BtnCollider : MonoBehaviour
        {
            public Button? clickedButton;
            private static float nextClickTime;

            private void OnTriggerEnter(Collider other)
            {
                if (other != null && other.gameObject.name == "F.Pointer") Press();
            }

            public void Press()
            {
                if (clickedButton == null || Time.unscaledTime < nextClickTime) return;
                var motion = GetComponentInParent<MenuMotion>();
                if (motion != null && !motion.AcceptsInput) return;
                nextClickTime = Time.unscaledTime + 0.22f;
                MenuSounds.PlayFor(clickedButton);
                if (!Main.InPcCondition && GorillaTagger.Instance != null)
                    GorillaTagger.Instance.StartVibration(rightHandedMenu, GorillaTagger.Instance.tagHapticStrength * 0.5f,
                        GorillaTagger.Instance.tagHapticDuration * 0.5f);
                if (!AnimationsEnabled) { Toggle(clickedButton); return; }
                MenuRowMotion.RememberPress(clickedButton.buttonText);
                GetComponent<MenuRowMotion>()?.PlayPress();
                StartCoroutine(ActivateAfterPress());
            }

            private IEnumerator ActivateAfterPress()
            {
                yield return new WaitForSecondsRealtime(MenuTheme.PressDelay);
                var motion = GetComponentInParent<MenuMotion>();
                if (clickedButton != null && (motion == null || motion.AcceptsInput)) Toggle(clickedButton);
            }
        }
    }
}
