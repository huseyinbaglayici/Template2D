namespace Project.Game.Helpers
{
    /// <summary>Scene names in Build Profiles order. Starter must stay at index 0.</summary>
    public static class SceneNames
    {
        public const string Starter = "Starter";
        public const string Menu = "Menu";
        public const string Gameplay = "Gameplay";

        public static bool IsContent(string sceneName) => sceneName == Menu || sceneName == Gameplay;
    }
}
