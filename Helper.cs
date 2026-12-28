using GameOverlay.Drawing;
using System;
using System.Runtime.InteropServices;

namespace CheatCS2
{
    public struct Vector2
    {
        public float X;
        public float Y;

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }
    }

    public struct ViewMatrix
    {
        public float M11, M12, M13, M14;
        public float M21, M22, M23, M24;
        public float M31, M32, M33, M34;
        public float M41, M42, M43, M44;
    }

    public struct Vector3
    {
        public float X;
        public float Y;
        public float Z;

        public override string ToString()
        {
            return $"X: {X:F1}, Y: {Y:F1}, Z: {Z:F1}";
        }
    }

    public struct CustomColor
    {
        public int r;
        public int g;
        public int b;
        public int a;

        public CustomColor(int r, int g, int b, int a = 255)
        {
            this.r = r;
            this.g = g;
            this.b = b;
            this.a = a;
        }

        public static CustomColor Red => new CustomColor(255, 0, 0);
        public static CustomColor Green => new CustomColor(0, 255, 0);
        public static CustomColor Blue => new CustomColor(0, 0, 255);
        public static CustomColor Yellow => new CustomColor(255, 255, 0);
        public static CustomColor Magenta => new CustomColor(255, 0, 255);
        public static CustomColor White => new CustomColor(255, 255, 255);
        public static CustomColor Cyan => new CustomColor(0, 255, 255);
        public static CustomColor Orange => new CustomColor(255, 128, 0);
        public static CustomColor Purple => new CustomColor(128, 0, 255);
        public static CustomColor Gray => new CustomColor(128, 128, 128);

        public static implicit operator Color(CustomColor c)
        {
            return new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f);
        }

        public override string ToString()
        {
            return $"{r}, {g}, {b}, {a}";
        }
    }

    public class Helper
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll")]
        public static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

        [DllImport("kernel32.dll")]
        public static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

        [DllImport("user32.dll")]
        public static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        public static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        public static void Draw2DBox(Graphics gfx, SolidBrush brush, Vector2 center, float width = 50f, float height = 80f)
        {
            float left = center.X - width / 2;
            float top = center.Y - height / 2;
            float right = center.X + width / 2;
            float bottom = center.Y + height / 2;

            gfx.DrawRectangle(brush, left, top, right, bottom, 2f);
        }

        public static void Draw3DBox(Graphics gfx, SolidBrush brush, ViewMatrix viewMatrix, Vector3 feetPos, float width = 35f, float height = 74f, float stroke = 2f)
        {
            float halfW = width / 2f;
            Vector3[] corners3D = new Vector3[8]
            {
                // Низ
                new Vector3 { X = feetPos.X - halfW, Y = feetPos.Y - halfW, Z = feetPos.Z },
                new Vector3 { X = feetPos.X + halfW, Y = feetPos.Y - halfW, Z = feetPos.Z },
                new Vector3 { X = feetPos.X + halfW, Y = feetPos.Y + halfW, Z = feetPos.Z },
                new Vector3 { X = feetPos.X - halfW, Y = feetPos.Y + halfW, Z = feetPos.Z },

                // Верх
                new Vector3 { X = feetPos.X - halfW, Y = feetPos.Y - halfW, Z = feetPos.Z + height },
                new Vector3 { X = feetPos.X + halfW, Y = feetPos.Y - halfW, Z = feetPos.Z + height },
                new Vector3 { X = feetPos.X + halfW, Y = feetPos.Y + halfW, Z = feetPos.Z + height },
                new Vector3 { X = feetPos.X - halfW, Y = feetPos.Y + halfW, Z = feetPos.Z + height }
            };

            Vector2[] corners2D = new Vector2[8];
            for (int i = 0; i < 8; i++)
            {
                corners2D[i] = WorldToScreen(viewMatrix, corners3D[i], Program.ScreenWidth, Program.ScreenHeight);

                if (corners2D[i].X == -1 || corners2D[i].Y == -1)
                {
                    return;
                }
            }

            for (int i = 0; i < 4; i++)
            {
                int next = (i + 1) % 4;

                // Низ
                gfx.DrawLine(brush, corners2D[i].X, corners2D[i].Y, corners2D[next].X, corners2D[next].Y, stroke);

                // Верх
                gfx.DrawLine(brush, corners2D[i + 4].X, corners2D[i + 4].Y, corners2D[next + 4].X, corners2D[next + 4].Y, stroke);

                // Боки
                gfx.DrawLine(brush, corners2D[i].X, corners2D[i].Y, corners2D[i + 4].X, corners2D[i + 4].Y, stroke);
            }
        }


        public static Vector2 WorldToScreen(ViewMatrix matrix, Vector3 pos, int screenWidth = 1920, int screenHeight = 1200)
        {
            float w = matrix.M41 * pos.X + matrix.M42 * pos.Y + matrix.M43 * pos.Z + matrix.M44;
            if (w < 0.001f)
            {
                return new Vector2(-1, -1);
            }

            float x = matrix.M11 * pos.X + matrix.M12 * pos.Y + matrix.M13 * pos.Z + matrix.M14;
            float y = matrix.M21 * pos.X + matrix.M22 * pos.Y + matrix.M23 * pos.Z + matrix.M24;

            float invW = 1.0f / w;
            x *= invW;
            y *= invW;

            float screenX = (screenWidth / 2.0f) + (0.5f * x * screenWidth);
            float screenY = (screenHeight / 2.0f) - (0.5f * y * screenHeight);

            return new Vector2(screenX, screenY);
        }
    }
}
