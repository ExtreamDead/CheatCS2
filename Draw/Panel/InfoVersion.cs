using GameOverlay.Drawing;

namespace CheatCS2
{
    public static class VersionPanel
    {
        private static bool initialized;

        public static void Init(Graphics gfx)
        {
            if (initialized)
            {
                return;
            }
        }

        public static void Draw(Graphics gfx, Vector2 Start, string version)
        {
            if (!initialized)
            {
                Init(gfx);
            }
        }

        public static void Dispose()
        {
            if (!initialized)
            {
                return;
            }
        }
    }
}
