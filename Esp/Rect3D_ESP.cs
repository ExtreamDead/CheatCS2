using GameOverlay.Drawing;

namespace CheatCS2
{
    public class Rect3D_ESP
    {
        public static void Render(Graphics gfx, SolidBrush redBrush)
        {
            var players = EntityManager.Players;
            var viewMatrix = EntityManager.CurrentViewMatrix;

            foreach (var player in players)
            {
                // 1. Авто определение размера игрока X Z
                float width = player.Maxs.X - player.Mins.X;
                float height = player.Maxs.Z - player.Mins.Z;

                // 2. Если значение 0 и меньше то устанавливаем свои стандартные значения
                if (width <= 0 || height <= 0)
                {
                    width = 35f;
                    height = 74f;
                }

                // 3. Отрисовка
                Helper.Draw3DBox(gfx, redBrush, viewMatrix, player.Position, width, height, 1.5f);
            }
        }
    }
}
