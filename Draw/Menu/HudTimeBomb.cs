using GameOverlay.Drawing;

namespace CheatCS2
{
    public class HudTimeBomb
    {
        private static bool initialized;

        public static void Init(Graphics gfx)
        {
            if (initialized)
            {
                return;
            }
        }

        public static void Draw(Graphics gfx, Vector2 Start, int Time, string Plant) 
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
