using GameOverlay.Drawing;

namespace CheatCS2
{
    public class Rect2D_ESP
    {
        public static void Render(Graphics gfx, SolidBrush redBrush)
        {
            var players = EntityManager.Players;
            var viewMatrix = EntityManager.CurrentViewMatrix;

            foreach (var player in players)
            {
                // 1. Получаем нижний центр ног
                Vector3 feetPos = player.Position;

                // 2. Прибовляем 74 чтобы получить позицию верхней части голови
                Vector3 headPos = new Vector3
                {
                    X = player.Position.X,
                    Y = player.Position.Y,
                    Z = player.Position.Z + 74f
                };

                // 3. Переводим 3D в 2D
                Vector2 feet2D = Helper.WorldToScreen(viewMatrix, feetPos, Program.ScreenWidth, Program.ScreenHeight);
                Vector2 head2D = Helper.WorldToScreen(viewMatrix, headPos, Program.ScreenWidth, Program.ScreenHeight);

                if (feet2D.X != -1 && head2D.X != -1)
                {
                    // 4. Высота бокса
                    float boxHeight = feet2D.Y - head2D.Y;

                    if (boxHeight > 2f)
                    {
                        // 5. Ширина бокса
                        float boxWidth = boxHeight / 2.1f;
                        float centerX = (head2D.X + feet2D.X) / 2f;
                        float centerY = head2D.Y + (boxHeight / 2f);

                        // 6. Отрисовка
                        Helper.Draw2DBox(gfx, redBrush, new Vector2(centerX, centerY), boxWidth, boxHeight);
                    }
                }
            }
        }
    }
}
