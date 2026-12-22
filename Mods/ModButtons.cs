using FMenuTemplate.Menu;
using static FMenuTemplate.Menu.ButtonHandler;

namespace FMenuTemplate.Mods
{
    public enum Category { Base, Settings, One, Two, Three, Four, Themes, Pointers, Sounds, GunLine, GunMarker, Movement }

    public static class ModButtons
    {
        public static readonly Button[] buttons =
        {
            new Button("Settings", Category.Base, false, false, () => ChangePage(Category.Settings)),
            new Button("Movement", Category.Base, false, false, () => ChangePage(Category.Movement)),
            new Button("Category 1", Category.Base, false, false, () => ChangePage(Category.One)),
            new Button("Category 2", Category.Base, false, false, () => ChangePage(Category.Two)),
            new Button("Category 3", Category.Base, false, false, () => ChangePage(Category.Three)),
            new Button("Category 4", Category.Base, false, false, () => ChangePage(Category.Four)),

            new Button("Choose Theme", Category.Settings, false, false, () => ChangePage(Category.Themes)),
            new Button("Pointer Settings", Category.Settings, false, false, () => ChangePage(Category.Pointers)),
            new Button("Sound Settings", Category.Settings, false, false, () => ChangePage(Category.Sounds)),
            new Button("Animations", Category.Settings, true, true,
                () => MenuState.AnimationsEnabled = true, () => MenuState.AnimationsEnabled = false),
            new Button("Compact Rows", Category.Settings, true, false,
                () => MenuState.CompactRows = true, () => MenuState.CompactRows = false),
            new Button("Right Hand", Category.Settings, true, false,
                () => MenuState.rightHandedMenu = true, () => MenuState.rightHandedMenu = false),
            new Button("Classic Pink", Category.Themes, false, false, () => TemplateSettings.SelectTheme(ThemeStyle.ClassicPink),
                isSelected: () => MenuTheme.Current == ThemeStyle.ClassicPink),
            new Button("Amber", Category.Themes, false, false, () => TemplateSettings.SelectTheme(ThemeStyle.Amber),
                isSelected: () => MenuTheme.Current == ThemeStyle.Amber),
            new Button("Arctic", Category.Themes, false, false, () => TemplateSettings.SelectTheme(ThemeStyle.Arctic),
                isSelected: () => MenuTheme.Current == ThemeStyle.Arctic),
            new Button("Graphite", Category.Themes, false, false, () => TemplateSettings.SelectTheme(ThemeStyle.Graphite),
                isSelected: () => MenuTheme.Current == ThemeStyle.Graphite),
            new Button("Paper", Category.Themes, false, false, () => TemplateSettings.SelectTheme(ThemeStyle.Paper),
                isSelected: () => MenuTheme.Current == ThemeStyle.Paper),
            new Button("Reset Appearance", Category.Themes, false, false, TemplateSettings.ResetAppearance),

            new Button("Gun Preview", Category.Pointers, true, false,
                () => GunPointerSettings.Enabled = true, () => GunPointerSettings.Enabled = false),
            new Button("Line Settings", Category.Pointers, false, false, () => ChangePage(Category.GunLine)),
            new Button("Marker Settings", Category.Pointers, false, false, () => ChangePage(Category.GunMarker)),
            new Button("Reset Gun Pointer", Category.Pointers, false, false, TemplateSettings.ResetPointer),

            new Button("Line Style", Category.GunLine, false, false, TemplateSettings.CycleLineStyle),
            new Button("Line Width", Category.GunLine, false, false, TemplateSettings.CycleLineWidth),
            new Button("Line Color", Category.GunLine, false, false, TemplateSettings.CycleLineColor),
            new Button("Gun Range", Category.GunLine, false, false, TemplateSettings.CycleGunRange),

            new Button("Pointer Style", Category.GunMarker, false, false, TemplateSettings.CyclePointerStyle),
            new Button("Pointer Size", Category.GunMarker, false, false, TemplateSettings.CyclePointerSize),
            new Button("Pointer Color", Category.GunMarker, false, false, TemplateSettings.CyclePointerColor),
            new Button("Reset Marker", Category.GunMarker, false, false, TemplateSettings.ResetMarker),

            new Button("Button Sounds", Category.Sounds, true, true,
                () => MenuSoundSettings.Enabled = true, () => MenuSoundSettings.Enabled = false),
            new Button("Sound Style", Category.Sounds, false, false, TemplateSettings.CycleSoundStyle),
            new Button("Sound Volume", Category.Sounds, false, false, TemplateSettings.CycleSoundVolume),
            new Button("Preview Sound", Category.Sounds, false, false, () => MenuSounds.Play(MenuSoundKind.Click, true)),

            // Add your own buttons to Category.One through Category.Four here.
            // onEnable/onDisable run once; onUpdate runs each frame while enabled.
        };
    }
}
