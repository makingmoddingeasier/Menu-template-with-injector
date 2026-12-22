namespace FMenuTemplate.Menu
{
    public enum MenuSoundStyle { Click, Soft, Digital }
    public enum MenuSoundKind { Click, Navigate, ToggleOn, ToggleOff, Error }

    public static class MenuSoundSettings
    {
        public static bool Enabled = true;
        public static MenuSoundStyle Style { get; private set; }
        private static readonly float[] Volumes = { 0.1f, 0.25f, 0.4f, 0.6f };
        private static int volumeIndex = 1;
        public static float Volume => Volumes[volumeIndex];
        public static string StyleName => Style.ToString();
        public static string VolumeName => "Volume: " + (int)(Volume * 100f) + "%";
        public static void NextStyle() => Style = (MenuSoundStyle)(((int)Style + 1) % 3);
        public static void NextVolume() => volumeIndex = (volumeIndex + 1) % Volumes.Length;
    }
}
