using FMenuTemplate.Mods;
using UnityEngine;
using UnityEngine.UI;

namespace FMenuTemplate.Menu
{
    public static class MenuState
    {
        public static GameObject? menuObj;
        public static GameObject? canvasObj;
        public static GameObject? background;
        public static GameObject? clickerObj;
        public static Text? title;
        public static Text? categorytitle;
        public static Rigidbody? currentMenuRigidbody;
        public static float lastFPSTime;
        public static int fps;
        public static Category currentPage = Category.Base;
        public static int currentCategoryPage;
        public static int ButtonsPerPage = 6;
        public static bool showActiveOnly;
        public static bool rightHandedMenu;
        public static bool AnimationsEnabled = true;
        public static bool CompactRows;
    }
}
