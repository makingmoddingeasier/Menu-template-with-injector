using FMenuTemplate.Mods;

namespace FMenuTemplate.Menu
{
    public static class TemplateSettings
    {
        public static void SelectTheme(ThemeStyle style)
        {
            MenuTheme.Select(style);
            MenuResources.RefreshAccent();
            MenuView.ShowToast("Theme: " + MenuTheme.Name);
        }

        public static void CyclePointerStyle() { MenuPointerSettings.NextStyle(); MenuView.ShowToast(MenuPointerSettings.StyleName); }
        public static void CyclePointerSize() { MenuPointerSettings.NextSize(); MenuView.ShowToast("Size: " + MenuPointerSettings.SizeName); }
        public static void CyclePointerColor() { MenuPointerSettings.NextColor(); MenuView.ShowToast("Color: " + MenuPointerSettings.ColorName); }
        public static void CycleLineStyle() { GunPointerSettings.NextStyle(); MenuView.ShowToast(GunPointerSettings.StyleName + " line"); }
        public static void CycleLineWidth() { GunPointerSettings.NextWidth(); MenuView.ShowToast("Width: " + GunPointerSettings.WidthName); }
        public static void CycleLineColor() { GunPointerSettings.NextColor(); MenuView.ShowToast("Line: " + GunPointerSettings.ColorName); }
        public static void CycleGunRange() { GunPointerSettings.NextRange(); MenuView.ShowToast("Range: " + GunPointerSettings.Range + "m"); }
        public static void ResetMarker() { MenuPointerSettings.Reset(); MenuView.ShowToast("Marker reset"); }
        public static void CycleBranchPace() { AutobranchSettings.NextPace(); MenuView.ShowToast("Pace: " + AutobranchSettings.Pace); }
        public static void CycleBranchReach() { AutobranchSettings.NextReach(); MenuView.ShowToast("Reach: " + AutobranchSettings.Reach); }
        public static void ResetMovement()
        {
            Autobranch.Instance?.Suspend();
            AutobranchSettings.Reset();
            foreach (var button in ModButtons.buttons)
            {
                if (button.buttonText == "Autobranch") button.Enabled = false;
                if (button.buttonText == "Branch Targets") button.Enabled = true;
            }
            MenuView.ShowToast("Movement reset");
        }
        public static void ResetPointer()
        {
            GunPointerSettings.Reset();
            foreach (var button in ModButtons.buttons) if (button.buttonText == "Gun Preview") button.Enabled = false;
            MenuView.ShowToast("Gun pointer reset");
        }
        public static void CycleSoundStyle()
        {
            MenuSoundSettings.NextStyle();
            MenuView.ShowToast("Sound: " + MenuSoundSettings.StyleName);
            MenuSounds.Play(MenuSoundKind.Click);
        }
        public static void CycleSoundVolume()
        {
            MenuSoundSettings.NextVolume();
            MenuView.ShowToast(MenuSoundSettings.VolumeName);
            MenuSounds.Play(MenuSoundKind.Click);
        }

        public static void ResetAppearance()
        {
            MenuTheme.Select(ThemeStyle.ClassicPink);
            MenuResources.RefreshAccent();
            ResetPointer();
            MenuState.CompactRows = false;
            MenuState.AnimationsEnabled = true;
            MenuState.rightHandedMenu = false;
            foreach (var button in ModButtons.buttons)
            {
                if (button.Page != Category.Settings || !button.isToggle) continue;
                if (button.buttonText == "Animations") button.Enabled = true;
                else if (button.buttonText == "Compact Rows" || button.buttonText == "Right Hand") button.Enabled = false;
            }
            MenuView.ShowToast("Appearance reset");
        }
    }
}
