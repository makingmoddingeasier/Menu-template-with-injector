using System.Collections.Generic;
using UnityEngine;

namespace FMenuTemplate.Menu
{
    internal static class MenuSounds
    {
        private static AudioSource? source;
        private static readonly Dictionary<int, AudioClip> Clips = new Dictionary<int, AudioClip>();

        public static void Initialize(GameObject owner)
        {
            if (source != null) return;
            source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0;
            source.volume = 1;
            source.dopplerLevel = 0;
            source.reverbZoneMix = 0;
            source.ignoreListenerPause = true;
        }

        public static void PlayFor(ButtonHandler.Button button)
        {
            if (button.buttonText == "Preview Sound" || button.buttonText == "Sound Style" || button.buttonText == "Sound Volume") return;
            bool navigation = button.buttonText == "<" || button.buttonText == ">" || button.buttonText == "ReturnButton"
                || button.buttonText == "SettingsBack" || button.buttonText == "PointerBack"
                || button.buttonText == "ActiveTab" || button.buttonText == "Choose Theme"
                || button.buttonText == "Line Settings" || button.buttonText == "Marker Settings"
                || button.buttonText == "Pointer Settings" || button.buttonText == "Sound Settings" || button.Page == Mods.Category.Base;
            var kind = button.isToggle ? button.Enabled ? MenuSoundKind.ToggleOff : MenuSoundKind.ToggleOn
                : navigation ? MenuSoundKind.Navigate : MenuSoundKind.Click;
            Play(kind, button.buttonText == "Button Sounds" && !button.Enabled);
        }

        public static void Play(MenuSoundKind kind, bool force = false)
        {
            if (source == null || (!force && !MenuSoundSettings.Enabled)) return;
            int key = (int)MenuSoundSettings.Style * 5 + (int)kind;
            if (!Clips.TryGetValue(key, out var clip))
            {
                var samples = MenuSoundSynthesis.Generate(MenuSoundSettings.Style, kind);
                clip = AudioClip.Create("F.UI." + MenuSoundSettings.StyleName + "." + kind,
                    samples.Length, 1, MenuSoundSynthesis.SampleRate, false);
                clip.SetData(samples, 0);
                Clips.Add(key, clip);
            }
            source.PlayOneShot(clip, MenuSoundSettings.Volume);
        }

        public static void Release()
        {
            if (source != null) { source.Stop(); Object.Destroy(source); }
            source = null;
            foreach (var clip in Clips.Values) Object.Destroy(clip);
            Clips.Clear();
        }
    }
}
