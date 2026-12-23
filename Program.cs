using GameOverlay.Drawing;
using GameOverlay.Windows;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Security.Principal;
using System.Threading;

namespace CheatCS2
{
    internal class Program
    {
        private static GraphicsWindow _window;
        public static SolidBrush _redBrush;
        private static string versions = "0.0.1";
        private static string NameProcess = "cs2";

        public static int ScreenWidth = 1920;
        public static int ScreenHeight = 1200;

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        static void Main(string[] args)
        {
            IntPtr hdc = GetDC(IntPtr.Zero);
            if (hdc != IntPtr.Zero)
            {
                int w = GetDeviceCaps(hdc, 118);
                int h = GetDeviceCaps(hdc, 117);
                if (w > 0 && h > 0)
                {
                    ScreenWidth = w;
                    ScreenHeight = h;
                }
                ReleaseDC(IntPtr.Zero, hdc);
            }

            ConsoleHelper.Swith.Add("Esp", false);
            ConsoleHelper.Swith.Add("BoneEsp", true);
            ConsoleHelper.Swith.Add("LinesEsp", false);
            ConsoleHelper.Swith.Add("Aim", false);

            while (true)
            {
                ConsoleHelper.ConsoleSwith();
                var keyInfo = Console.ReadKey(true);

                if (keyInfo.Key == ConsoleKey.S)
                {
                    ++ConsoleHelper.SelectedIndex;
                    if (ConsoleHelper.SelectedIndex >= ConsoleHelper.Swith.Count)
                    {
                        ConsoleHelper.SelectedIndex = 0;
                    }
                    Console.Clear();
                }
                else if (keyInfo.Key == ConsoleKey.W)
                {
                    --ConsoleHelper.SelectedIndex;
                    if (ConsoleHelper.SelectedIndex < 0)
                    {
                        ConsoleHelper.SelectedIndex = ConsoleHelper.Swith.Count - 1;
                    }
                    Console.Clear();
                }
                else if (keyInfo.Key == ConsoleKey.Enter)
                {
                    string currentKey = ConsoleHelper.Swith.Keys.ElementAt(ConsoleHelper.SelectedIndex);
                    ConsoleHelper.Swith[currentKey] = !ConsoleHelper.Swith[currentKey];
                    Console.Clear();
                }
                else if (keyInfo.Key == ConsoleKey.Escape)
                {
                    break;
                }
                else
                {
                    Console.Clear();    
                }
            }

            // 2. Проверка, запущена ли CS2
            if (!isHaveProcess(NameProcess))
            {
                Console.WriteLine("кс2 не запущена!");
                Console.ReadKey();
                return;
            }

            Memory.Start();

            var gfx = new Graphics()
            {
                MeasureFPS = true,
                PerPrimitiveAntiAliasing = true,
                TextAntiAliasing = true
            };

            _window = new GraphicsWindow(0, 0, ScreenWidth, ScreenHeight, gfx)
            {
                FPS = 144,
                IsTopmost = true,
                IsVisible = true
            };

            _window.SetupGraphics += Window_SetupGraphics;
            _window.DrawGraphics += Window_DrawGraphics;

            _window.Create();
            _window.Join();
        }

        private static void Window_SetupGraphics(object sender, SetupGraphicsEventArgs e)
        {
            _redBrush = e.Graphics.CreateSolidBrush(255, 0, 0); 
        }

        private static void Window_DrawGraphics(object sender, DrawGraphicsEventArgs e)
        {
            var gfx = e.Graphics;
            gfx.ClearScene();

            if (ConsoleHelper.Swith["BoneEsp"] == true)
            {
                BoneESP.Render(gfx, _redBrush);
            }
            else if (ConsoleHelper.Swith["Aim"] == true)
            {
                AimBot.Render(gfx, _redBrush);
            }
            else if (ConsoleHelper.Swith["LinesESP"] == true)
            {
                LinesESP.Render(gfx, _redBrush);
            }
            else if (ConsoleHelper.Swith["Esp"] == true)
            {
                Rect2D_ESP.Render(gfx, _redBrush);
            }
        }

        private static bool IsAdmin()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var principal = new WindowsPrincipal(identity);
                if (principal.IsInRole(WindowsBuiltInRole.Administrator))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }

        public static Process GetGameProcess(string pName)
        {
            Process[] pList = Process.GetProcessesByName(pName);
            if (pList.Length > 0)
            {
                return pList[0];
            }
            return null;
        }

        public static bool isHaveProcess(string pName)
        {
            Process[] pList = Process.GetProcesses();
            foreach (Process myProcess in pList)
            {
                if (myProcess.ProcessName == pName)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
