using GameOverlay.Drawing;
using System;

// Эту скотину я не буду оптимизировать
namespace CheatCS2
{
    public class AimBot
    {
        public static bool TargetIsTeam = false;            // Таргетить тимейтов
        public static bool EnableSmooth = false;            // Вкл плавность касеры
        public static bool AimThroughWalls = false;         // Вкл наводится когда игрок за стеной (не работает)
        public static float FOV = 360f;                     // Радиус в котором будут убиватся игроки
        public static float Smooth = 5.0f;                  // если EnableSmooth вкл, плавность поворота камеры
        public static int TargetBone = 1;                   // Место куда будет проводится стрельба
        public static bool AutoFire = false;

        // Не является настройкой   
        private static int SelectTargetBone = 0;
        private static int localIndex = -1;

        public static void Render(Graphics gfx, SolidBrush Brush)
        {
            float startX = Program.ScreenWidth / 2;
            float startY = Program.ScreenHeight / 2;

            gfx.DrawCircle(Brush, startX, startY, FOV, 1f);

            AutoAimBot();
        }

        private static void AutoAimBot()
        {
            long entityList = Memory.Read<long>(Memory.ClientAddr(offsets.dwEntityList));
            if (entityList == 0)
            {
                return;
            }

            long localPlayerPawn = Memory.Read<long>(Memory.ClientAddr(offsets.dwLocalPlayerPawn));
            if (localPlayerPawn == 0)
            {
                localIndex = -1;
                return;
            }
            int localTeam = Memory.Read<int>(localPlayerPawn + offsets.m_iTeamNum);

            ViewMatrix viewMatrix = Memory.Read<ViewMatrix>(Memory.ClientAddr(offsets.dwViewMatrix));

            Vector3 bestTargetHead = new Vector3();
            bool hasTarget = false;
            float bestFov = FOV;

            float centerX = Program.ScreenWidth / 2f;
            float centerY = Program.ScreenHeight / 2f;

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

                if (playerPawn == localPlayerPawn)
                {
                    localIndex = i;
                    continue;
                }

                int hp = Memory.Read<int>(playerPawn + offsets.m_iHealth);
                byte lifeState = Memory.Read<byte>(playerPawn + offsets.m_lifeState);

                // Если игрок умер пропускаем его
                if (hp <= 0 || lifeState != 0)
                {
                    continue;
                }

                if (!IsValidTeam(playerPawn, localTeam))
                {
                    continue;
                }

                long sceneNode = Memory.Read<long>(playerPawn + offsets.m_pGameSceneNode);
                if (sceneNode == 0)
                {
                    continue;
                }

                long boneMatrix = Memory.Read<long>(sceneNode + offsets.m_modelState + 0x80);
                if (boneMatrix == 0)
                {
                    continue;
                }

                Vector3 targetPos = Memory.Read<Vector3>(boneMatrix + targetBone() * 32);

                if (!EnableSmooth)
                {
                    Vector3 enemyVelocity = Memory.Read<Vector3>(playerPawn + offsets.m_vecAbsVelocity);
                    targetPos = PredictPosition(targetPos, enemyVelocity, 0.0156f);
                }

                Vector2 screenPos = Helper.WorldToScreen(viewMatrix, targetPos);
                if (screenPos.X <= 0 || screenPos.Y <= 0)
                {
                    continue;
                }

                float dx = screenPos.X - centerX;
                float dy = screenPos.Y - centerY;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                if (dist < bestFov)
                {
                    bestFov = dist;
                    bestTargetHead = targetPos;
                    hasTarget = true;
                }
            }

            if (!hasTarget)
            {
                return;
            }

            long localSceneNode = Memory.Read<long>(localPlayerPawn + offsets.m_pGameSceneNode);
            Vector3 localOrigin = Memory.Read<Vector3>(localSceneNode + offsets.m_vecAbsOrigin);
            Vector3 localViewOffset = Memory.Read<Vector3>(localPlayerPawn + offsets.m_vecViewOffset);

            Vector3 localEyes = new Vector3
            {
                X = localOrigin.X + localViewOffset.X,
                Y = localOrigin.Y + localViewOffset.Y,
                Z = localOrigin.Z + localViewOffset.Z
            };

            float deltaX = bestTargetHead.X - localEyes.X;
            float deltaY = bestTargetHead.Y - localEyes.Y;
            float deltaZ = bestTargetHead.Z - localEyes.Z;

            float dist2D = (float)Math.Sqrt(deltaX * deltaX + deltaY * deltaY);

            // Можно вынести
            float targetPitch = (float)(-Math.Atan2(deltaZ, dist2D) * (180.0 / Math.PI));
            float targetYaw = (float)(Math.Atan2(deltaY, deltaX) * (180.0 / Math.PI));

            float finalPitch;
            float finalYaw;

            if (EnableSmooth)
            {
                Vector2 currentAngles = Memory.Read<Vector2>(Memory.ClientAddr(offsets.dwViewAngles));
                finalYaw = SmoothAngle(targetYaw, currentAngles.Y, Smooth);
                finalPitch = SmoothAngle(targetPitch, currentAngles.X, Smooth);
            }
            else
            {
                finalPitch = targetPitch;
                finalYaw = targetYaw;
            }

            if (finalPitch > 89f)
            {
                finalPitch = 89f;
            }
            if (finalPitch < -89f)
            {
                finalPitch = -89f;
            }
            //

            float _finalYaw = NormalizeAngle(finalYaw);

            Memory.Write<Vector2>(Memory.ClientAddr(offsets.dwViewAngles), new Vector2(finalPitch, _finalYaw));
        }

        public static float NormalizeAngle(float angle) // Нормализовать угол
        {
            while (angle > 180f)
            {
                angle -= 360f;
            }
            while (angle < -180f)
            {
                angle += 360f;
            }
            return angle;
        }

        private static int targetBone()
        {
            switch (TargetBone)
            {
                case 1:
                    return offsets.BONE_HEAD;
                case 2:
                    return offsets.BONE_NECK;
                case 3:
                    return offsets.BONE_CHEST;
                case 4:
                    return offsets.BONE_SPINE;
                case 5:
                    return offsets.BONE_PELVIS;
                default:
                    return offsets.BONE_HEAD;
            }
        }

        public static float DeltaAngle(float target, float current) // Угол дельта
        {
            return NormalizeAngle(target - current);
        }

        public static float SmoothAngle(float current, float target, float smoothness) // Плавный угол
        {
            float num = DeltaAngle(current, target);
            return target + (num / smoothness);
        }

        private static bool IsValidTeam(long playerPawn, long localTeam)
        {
            // если false то пропускаем наших тимейтов
            if (TargetIsTeam)
            {
                return true;
            }

            int team = Memory.Read<int>(playerPawn + offsets.m_iTeamNum);
            return team != localTeam;
        }

        public static Vector3 PredictPosition(Vector3 currentPos, Vector3 velocity, float time) // Прогнозирование позиции
        {
            return new Vector3
            {
                X = currentPos.X + velocity.X * time,
                Y = currentPos.Y + velocity.Y * time,
                Z = currentPos.Z + velocity.Z * time
            };
        }

        public static Vector3 OptimalGoal(/* Наверное стоит указать камеру */)
        {
            Vector3 goal = new Vector3();
            return goal;
        }

        private static void AntiRecoil()
        {

        }

        public static readonly string[] BONE_NAMES = new string[]
        {
            "Голова",
            "Шея",
            "Грудь",
            "Таз",
            "Авто"
        };

        public static readonly string[] PRIORITY_NAMES = new string[]
        {
            "Distance",     // Дистанция
            "Health",       // Здаровье
            "Threat"        // Угроза
        };
    }
}
