using GameOverlay.Drawing;

namespace CheatCS2
{
    public class CheakBox
    {
        private static bool initialized;

        public static void Init(Graphics gfx)
        {
            if (initialized)
            {
                return;
            }
        }

        public static void Draw(Graphics gfx, Vector2 Start, bool Active, string Text)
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
