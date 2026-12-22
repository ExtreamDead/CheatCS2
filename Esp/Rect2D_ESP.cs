using GameOverlay.Drawing;

namespace CheatCS2
{
    public class Rect2D_ESP
    {
        public static bool TargetIsTeam = false;

        public static void Render(Graphics gfx, SolidBrush redBrush)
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

                long nameAddress = Memory.Read<long>(playerController + offsets.m_sSanitizedPlayerName);
                string playerName = Memory.GetPlayerName(nameAddress, 0);
                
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

                if (hp <= 0 || lifeState != 0)
                {
                    continue;
                }

                Vector3 feetPos = playerPosition;
                Vector3 headPos = new Vector3
                {
                    X = playerPosition.X,
                    Y = playerPosition.Y,
                    Z = playerPosition.Z + 74f
                };

                Vector2 feet2D = Helper.WorldToScreen(viewMatrix, feetPos, Program.ScreenWidth, Program.ScreenHeight);
                Vector2 head2D = Helper.WorldToScreen(viewMatrix, headPos, Program.ScreenWidth, Program.ScreenHeight);

                if (feet2D.X != -1 && head2D.X != -1)
                {
                    float boxHeight = feet2D.Y - head2D.Y;

                    if (boxHeight > 2f)
                    {
                        float boxWidth = boxHeight / 2.1f;
                        float centerX = (head2D.X + feet2D.X) / 2f;
                        float centerY = head2D.Y + (boxHeight / 2f);

                        Helper.Draw2DRectangle(gfx, redBrush, new Vector2(centerX, centerY), boxWidth, boxHeight);
                    }
                }
            }
        }
    }
}
