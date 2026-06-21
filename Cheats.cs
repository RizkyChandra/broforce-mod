using MelonLoader;

namespace BroforceSandbox
{
    /// <summary>
    /// Holds the sandbox toggle state and persists it to UserData/MelonPreferences.cfg.
    /// </summary>
    internal static class Cheats
    {
        private static MelonPreferences_Category _cat;
        private static MelonPreferences_Entry<bool> _godMode;
        private static MelonPreferences_Entry<bool> _infiniteLives;
        private static MelonPreferences_Entry<bool> _infiniteSpecials;
        private static MelonPreferences_Entry<bool> _alwaysHero;
        private static MelonPreferences_Entry<int> _alwaysHeroType;

        public static bool MenuVisible = false;

        public static bool GodMode
        {
            get { return _godMode.Value; }
            set { _godMode.Value = value; }
        }

        public static bool InfiniteLives
        {
            get { return _infiniteLives.Value; }
            set { _infiniteLives.Value = value; }
        }

        public static bool InfiniteSpecials
        {
            get { return _infiniteSpecials.Value; }
            set { _infiniteSpecials.Value = value; }
        }

        // When enabled, the game always spawns AlwaysHeroType (a HeroType enum value, 0..51).
        public static bool AlwaysHero
        {
            get { return _alwaysHero.Value; }
            set { _alwaysHero.Value = value; }
        }

        public static int AlwaysHeroType
        {
            get { return _alwaysHeroType.Value; }
            set { _alwaysHeroType.Value = value; }
        }

        public static void Init()
        {
            _cat = MelonPreferences.CreateCategory("BroforceSandbox");
            _godMode = _cat.CreateEntry("GodMode", false);
            _infiniteLives = _cat.CreateEntry("InfiniteLives", false);
            _infiniteSpecials = _cat.CreateEntry("InfiniteSpecials", false);
            _alwaysHero = _cat.CreateEntry("AlwaysHero", false);
            _alwaysHeroType = _cat.CreateEntry("AlwaysHeroType", 0); // 0 = Rambro
        }

        public static void Save()
        {
            MelonPreferences.Save();
        }
    }
}
