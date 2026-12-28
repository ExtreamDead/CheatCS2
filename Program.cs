using GameOverlay.Drawing;
using GameOverlay.Windows;
using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;

namespace CheatCS2
{
    internal class Program
    {
        private static GraphicsWindow _window;
        public static SolidBrush _redBrush;
        private static string NameProcess = "cs2";

        public static int ScreenWidth = 1920;
        public static int ScreenHeight = 1200;

        // Лучше включать
        public static bool TestOptimisation = true;
        private static int ColorIndex = 6;

        static void Main(string[] args)
        {
            IntPtr hdc = Helper.GetDC(IntPtr.Zero);
            if (hdc != IntPtr.Zero)
            {
                int w = Helper.GetDeviceCaps(hdc, 118);
                int h = Helper.GetDeviceCaps(hdc, 117);
                if (w > 0 && h > 0)
                {
                    ScreenWidth = w;
                    ScreenHeight = h;
                }
                Helper.ReleaseDC(IntPtr.Zero, hdc);
            }

            ConsoleHelper.Swith.Add("BoneEsp", true);
            ConsoleHelper.Swith.Add("Aim", true);
            ConsoleHelper.Swith.Add("LinesEsp", false);
            ConsoleHelper.Swith.Add("Esp", false);
            ConsoleHelper.Swith.Add("Test", false);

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
            Console.Clear();

            if (!isHaveProcess(NameProcess))
            {
                Console.WriteLine("кс2 не запущен!");
                Console.ReadKey();
                return;
            }

            Memory.Start();

            Graphics gfx;

            if (TestOptimisation)
            {
                gfx = new Graphics()
                {
                    MeasureFPS = false,
                    PerPrimitiveAntiAliasing = false,
                    TextAntiAliasing = false
                };

                _window = new GraphicsWindow(0, 0, ScreenWidth, ScreenHeight, gfx)
                {
                    FPS = 60,
                    IsTopmost = true,
                    IsVisible = true
                };
            }
            else
            {
                gfx = new Graphics()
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
            }

            _window.SetupGraphics += Window_SetupGraphics;
            _window.DrawGraphics += Window_DrawGraphics;
            _window.DestroyGraphics += Window_DestroyGraphics;

            _window.Create();
            _window.Join();
        }

        private static void Window_SetupGraphics(object sender, SetupGraphicsEventArgs e)
        {
            _redBrush = e.Graphics.CreateSolidBrush(Settings.chamsColors[ColorIndex]);
            var gfx = e.Graphics;
            VersionPanel.Init(gfx);
        }

        private static void Window_DestroyGraphics(object sender, DestroyGraphicsEventArgs e)
        {
            VersionPanel.Dispose(); 
        }

        private static void Window_DrawGraphics(object sender, DrawGraphicsEventArgs e)
        {
            var gfx = e.Graphics;
            gfx.ClearScene();
            EntityManager.UpdateEntities();

            if (ConsoleHelper.Swith["BoneEsp"] == true)
            {
                BoneESP.Render(gfx, _redBrush);
            }
            if (ConsoleHelper.Swith["Aim"] == true)
            {
                AimBot.Render(gfx, _redBrush);
            }
            if (ConsoleHelper.Swith["LinesEsp"] == true)
            {
                LinesESP.Render(gfx, _redBrush);
            }
            if (ConsoleHelper.Swith["Esp"] == true)
            {
                Rect2D_ESP.Render(gfx, _redBrush);
            }
            if (ConsoleHelper.Swith["Test"] == true)
            {
                Rect3D_ESP.Render(gfx, _redBrush);
            }
        }

        private static bool IsAdmin()
        {
            using (var identity = WindowsIdentity.GetCurrent())
            {
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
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
