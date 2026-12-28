using GameOverlay.Drawing;

namespace CheatCS2
{
    public class LinesESP
    {
        public static void Render(Graphics gfx, SolidBrush Brush)
        {
            var players = EntityManager.Players;
            var viewMatrix = EntityManager.CurrentViewMatrix;

            float startX = Program.ScreenWidth / 2;
            float startY = Program.ScreenHeight / 2;

            foreach (var player in players)
            {
                Vector3 playerPosition = player.Position;

                // Из 3D в 2D
                Vector2 feet2D = Helper.WorldToScreen(viewMatrix, playerPosition, Program.ScreenWidth, Program.ScreenHeight);

                // Если за спиной то значит пропускаем
                if (feet2D.X == -1 && feet2D.Y == -1)
                {
                    continue;
                }

                gfx.DrawLine(Brush, startX, startY, feet2D.X, feet2D.Y, 1f);
            }
        }
    }
}
