using GameOverlay.Drawing;
using System.Collections.Generic;

namespace CheatCS2
{
    public class BoneESP
    {
        public static void Render(Graphics gfx, SolidBrush redBrush)
        {
            var players = EntityManager.Players;
            var viewMatrix = EntityManager.CurrentViewMatrix;

            foreach (var player in players)
            {
                long sceneNode = player.ScreenNode;
                Vector3 playerPosition = player.Position;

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
