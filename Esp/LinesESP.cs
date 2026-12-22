using GameOverlay.Drawing;

namespace CheatCS2
{
    public class LinesESP
    {
        public static bool TargetIsTeam = false;

        private static Vector2 StartRendaring()
        {
            float startX = Program.ScreenWidth / 2;
            float startY = Program.ScreenHeight / 2; // можно float startY = Program.ScreenHeight + 5; Если отрисовка от Левого Нижнего угла
            return new Vector2(startX, startY);
        }

        public static void Render(Graphics gfx, SolidBrush Brush)
        {
            long entityList = Memory.Read<long>(Memory.ClientAddr(offsets.dwEntityList));
            if (entityList == 0)
            {
                return;
            }

            long localPlayerPawn = Memory.Read<long>(Memory.ClientAddr(offsets.dwLocalPlayerPawn));
            int localTeam = Memory.Read<int>(localPlayerPawn + offsets.m_iTeamNum);

            ViewMatrix viewMatrix = Memory.Read<ViewMatrix>(Memory.ClientAddr(offsets.dwViewMatrix));

            for (int i = 1; i <= 64; i++)
            {
                long listEntry = Memory.Read<long>(entityList + (8 * (i & 0x7FFF) >> 9) + 16);
                if (listEntry == 0)
                {
                    continue;
                }

                long playerController = Memory.Read<long>(listEntry + 112 * (i & 0x1FF));
                if (playerController == 0)
                {
                    continue;
                }

                uint pawnHandle = Memory.Read<uint>(playerController + offsets.m_hPlayerPawn);
                if (pawnHandle == 0)
                {
                    continue;
                }

                long listEntry2 = Memory.Read<long>(entityList + 0x8 * ((pawnHandle & 0x7FFF) >> 9) + 16);
                if (listEntry2 == 0)
                {
                    continue;
                }

                long playerPawn = Memory.Read<long>(listEntry2 + 112 * (pawnHandle & 0x1FF));
                if (playerPawn == 0 || playerPawn == localPlayerPawn)
                {
                    continue;
                }

                int hp = Memory.Read<int>(playerPawn + offsets.m_iHealth);
                byte lifeState = Memory.Read<byte>(playerPawn + offsets.m_lifeState);

                // если false то пропускаем наших тимейтов
                if (!TargetIsTeam)
                {
                    int team = Memory.Read<int>(playerPawn + offsets.m_iTeamNum);
                    if (team == localTeam)
                    {
                        continue;
                    }
                }

                long sceneNode = Memory.Read<long>(playerPawn + offsets.m_pGameSceneNode);
                Vector3 playerPosition = Memory.Read<Vector3>(sceneNode + offsets.m_vecAbsOrigin);

                // Игнорируем типов которые умерли
                if (hp <= 0 || lifeState != 0)
                {
                    continue;
                }

                Vector3 feetPos = playerPosition;

                // Оставляю потому что, будет в гуи само выбор
                Vector3 screenFeet = new Vector3
                {
                    X = playerPosition.X,
                    Y = playerPosition.Y,
                    Z = playerPosition.Z    // Ноги
                };

                // Из 3D в 2D
                Vector2 feet2D = Helper.WorldToScreen(viewMatrix, feetPos, Program.ScreenWidth, Program.ScreenHeight);

                // Если за спиной то значит пропускаем
                if (feet2D.X == -1 && feet2D.Y == -1)
                {
                    continue;
                }

                Vector2 start = StartRendaring();

                gfx.DrawLine(Brush, start.X, start.Y, feet2D.X, feet2D.Y, 1f);
            }
        }
    }
}
