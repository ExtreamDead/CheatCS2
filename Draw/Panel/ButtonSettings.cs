using GameOverlay.Drawing;

namespace CheatCS2
{
    public class Button
    {
        private static bool initialized;
        private static SolidBrush ColorOutline;
        private static SolidBrush ColorFill;

        public static void Init(Graphics gfx)
        {
            if (initialized)
            {
                return;
            }

            ColorOutline = gfx.CreateSolidBrush(Color.Blue);
            ColorFill = gfx.CreateSolidBrush(Color.Blue);

            initialized = true;
        }

        public static void Draw(Graphics gfx, Vector2 Start, string Text, string path = null)
        {
            if (!initialized)
            {
                Init(gfx);
            }

            Vector2 Size = new Vector2(100, 25);

            if (string.IsNullOrEmpty(path))
            {
                // тут будет код который не будет создавать изображение и не будет смещать текст
            }
            else
            {
                
            }
        }

        public static void Dispose()
        {
            if (!initialized)
            {
                return;
            }

            ColorOutline?.Dispose();
            ColorFill?.Dispose();

            initialized = false;
        }
    }
}
