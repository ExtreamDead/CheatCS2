using GameOverlay.Drawing;
using System.Collections.Generic;

namespace CheatCS2
{
    public class BoneESP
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

                if (hp <= 0 || lifeState != 0)
                {
                    continue;
                }

                long sceneNode = Memory.Read<long>(playerPawn + offsets.m_pGameSceneNode);
                if (sceneNode == 0)
                {
                    continue;
                }

                // Сервер перестал отдовать данные или игрок спит (АФК)
                bool isDormant = Memory.Read<bool>(sceneNode + offsets.m_bDormant);
                if (isDormant)
                {
                    continue;
                }

                Vector3 playerPosition = Memory.Read<Vector3>(sceneNode + offsets.m_vecAbsOrigin);

                long boneArray = Memory.Read<long>(sceneNode + offsets.m_modelState + 0x80);
                if (boneArray == 0)
                {
                    continue;
                }

                var bones = new Dictionary<int, Vector3>();

                foreach (int boneId in offsets.AllBoneIds)
                {
                    Vector3 bonePos = Memory.Read<Vector3>(boneArray + (boneId * 32));
                    bones[boneId] = bonePos;
                }

                if (bones[offsets.BONE_HEAD].X == 0 && bones[offsets.BONE_HEAD].Y == 0 && bones[offsets.BONE_HEAD].Z == 0)
                {
                    continue;
                }

                try
                {
                    for (int j = 0; j < offsets.BoneConnections.Length; j += 2)
                    {
                        int from = offsets.BoneConnections[j];
                        int to = offsets.BoneConnections[j + 1];

                        Vector3 start3D = bones[from];
                        Vector3 end3D = bones[to];

                        Vector2 start2D = Helper.WorldToScreen(viewMatrix, start3D);
                        Vector2 end2D = Helper.WorldToScreen(viewMatrix, end3D);

                        // Проверяем, что обе точки не за спиной (не вернули -1)
                        if (start2D.X != -1 && start2D.Y != -1 && end2D.X != -1 && end2D.Y != -1)
                        {
                            gfx.DrawLine(redBrush, start2D.X, start2D.Y, end2D.X, end2D.Y, 1.5f);
                        }
                    }
                }
                catch { }
            }
        }
    }
}
