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

        public static void Draw2DRectangle(Graphics gfx, SolidBrush brush, Vector2 center, float width = 50f, float height = 80f)
        {
            float left = center.X - width / 2;
            float top = center.Y - height / 2;
            float right = center.X + width / 2;
            float bottom = center.Y + height / 2;

            gfx.DrawRectangle(brush, left, top, right, bottom, 2f);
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
