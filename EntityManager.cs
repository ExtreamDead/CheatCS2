using SharpDX.Direct2D1;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;

namespace CheatCS2
{
    public class Player
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public Vector3 Position { get; set; }
        public byte LiveState { get; set; }
        public long ScreenNode { get; set; }
        public Vector3 Mins { get; set; } 
        public Vector3 Maxs { get; set; }
    }

    public class EntityManager
    {
        public static volatile List<Player> Players = new List<Player>();
        public static ViewMatrix CurrentViewMatrix;

        public static void UpdateEntities()
        {
            var tempPlayers = new List<Player>();

            long entityList = Memory.Read<long>(Memory.ClientAddr(offsets.dwEntityList));
            if (entityList == 0)
            {
                Players = tempPlayers;
                return;
            }

            long localPlayerPawn = Memory.Read<long>(Memory.ClientAddr(offsets.dwLocalPlayerPawn));
            int localTeam = Memory.Read<int>(localPlayerPawn + offsets.m_iTeamNum);
            CurrentViewMatrix = Memory.Read<ViewMatrix>(Memory.ClientAddr(offsets.dwViewMatrix));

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

                // Мёртвых пропускаем
                int hp = Memory.Read<int>(playerPawn + offsets.m_iHealth);
                byte lifeState = Memory.Read<byte>(playerPawn + offsets.m_lifeState);
                if (hp <= 0 || lifeState != 0)
                {
                    continue;
                }

                // Если за нас пропускаем
                if (!Settings.targetIsTeam)
                {
                    int team = Memory.Read<int>(playerPawn + offsets.m_iTeamNum);
                    if (team == localTeam)
                    {
                        continue;
                    }
                }

                long sceneNode = Memory.Read<long>(playerPawn + offsets.m_pGameSceneNode);
                Vector3 playerPosition = Memory.Read<Vector3>(sceneNode + offsets.m_vecAbsOrigin);

                // Афк - пропускаем
                bool isDormant = Memory.Read<bool>(sceneNode + offsets.m_bDormant);
                if (isDormant)
                {
                    continue;
                }

                long nameAddress = Memory.Read<long>(playerController + offsets.m_sSanitizedPlayerName);
                string playerName = Memory.GetPlayerName(nameAddress, 0);

                long collision = Memory.Read<long>(playerPawn + offsets.m_pCollision);
                Vector3 mins = Memory.Read<Vector3>(collision + offsets.m_vecMins);
                Vector3 maxs = Memory.Read<Vector3>(collision + offsets.m_vecMaxs);

                tempPlayers.Add(new Player
                {
                    ScreenNode = sceneNode,
                    LiveState = lifeState,
                    Name = playerName,
                    Health = hp,
                    Position = playerPosition,
                    Mins = mins,
                    Maxs = maxs
                });
            }

            Players = tempPlayers;
        }
    }
}
