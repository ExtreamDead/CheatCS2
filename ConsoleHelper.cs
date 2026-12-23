using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

public enum Position
{
    None = 0,
    TopLeft = 1,
    Top = 2,
    TopRight = 3,
    Left = 4,
    Center = 5,
    Right = 6,
    BottomLeft = 7,
    Bottom = 8,
    BottomRight = 9
}

public class MenuItem
{
    public string Name;
    public string KeyBind;
    public bool Enabled;

    public MenuItem(string name, string keyBind, bool enabled = false)
    {
        this.Name = name;
        this.KeyBind = keyBind;
        this.Enabled = enabled;
    }
}


public enum GradientDirection
{
    Vertical,
    Horizontal,
    Diagonal
}

public class RgbColor
{
    public byte R, G, B;
    public RgbColor(byte r, byte g, byte b)
    {
        this.R = r;
        this.G = g;
        this.B = b;
    }
}


public class ConsoleHelper
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr GetStdHandle(int nStdHandle);

    [DllImport("kernel32.dll")]
    private static extern bool GetConsoleMode(IntPtr hConsoleHandle, out uint lpMode);

    [DllImport("kernel32.dll")]
    private static extern bool SetConsoleMode(IntPtr hConsoleHandle, uint dwMode);

    static ConsoleHelper()
    {
        Console.OutputEncoding = Encoding.UTF8;
        IntPtr handle = GetStdHandle(-11);
        uint mode;
        if (GetConsoleMode(handle, out mode))
            SetConsoleMode(handle, mode | 0x0004);
    }

    // Буквы с OhMyLogo
    private static readonly Dictionary<char, string[]> BlockFont = new Dictionary<char, string[]>
    {
        ['A'] = new[] {
            " ██████╗ ",
            "██╔═══██╗",
            "████████║",
            "██╔═══██║",
            "██║   ██║",
            "╚═╝   ╚═╝"
        },
        ['B'] = new[] {
            "██████╗ ",
            "██╔══██╗",
            "██████╔╝",
            "██╔══██╗",
            "██████╔╝",
            "╚═════╝ "
        },
        ['C'] = new[] {
            " ██████╗",
            "██╔════╝",
            "██║     ",
            "██║     ",
            "╚██████╗",
            " ╚═════╝"
        },
        ['D'] = new[] {
            "██████╗ ",
            "██╔══██╗",
            "██║  ██║",
            "██║  ██║",
            "██████╔╝",
            "╚═════╝ "
        },
        ['E'] = new[] {
            "███████╗",
            "██╔════╝",
            "█████╗  ",
            "██╔══╝  ",
            "███████╗",
            "╚══════╝"
        },
        ['F'] = new[] {
            "███████╗",
            "██╔════╝",
            "█████╗  ",
            "██╔══╝  ",
            "██║     ",
            "╚═╝     "
        },
        ['G'] = new[] {
            " ██████╗ ",
            "██╔════╝ ",
            "██║  ███╗",
            "██║   ██║",
            "╚██████╔╝",
            " ╚═════╝ "
        },
        ['H'] = new[] {
            "██╗  ██╗",
            "██║  ██║",
            "███████║",
            "██╔══██║",
            "██║  ██║",
            "╚═╝  ╚═╝"
        },
        ['I'] = new[] {
            "██╗",
            "██║",
            "██║",
            "██║",
            "██║",
            "╚═╝"
        },
        ['J'] = new[] {
            "     ██╗",
            "     ██║",
            "     ██║",
            "██   ██║",
            "╚█████╔╝",
            " ╚════╝ "
        },
        ['K'] = new[] {
            "██╗  ██╗",
            "██║ ██╔╝",
            "█████╔╝ ",
            "██╔═██╗ ",
            "██║  ██╗",
            "╚═╝  ╚═╝"
        },
        ['L'] = new[] {
            "██╗     ",
            "██║     ",
            "██║     ",
            "██║     ",
            "███████╗",
            "╚══════╝"
        },
        ['M'] = new[] {
            "███╗   ███╗",
            "████╗ ████║",
            "██╔████╔██║",
            "██║╚██╔╝██║",
            "██║ ╚═╝ ██║",
            "╚═╝     ╚═╝"
        },
        ['N'] = new[] {
            "███╗   ██╗",
            "████╗  ██║",
            "██╔██╗ ██║",
            "██║╚██╗██║",
            "██║ ╚████║",
            "╚═╝  ╚═══╝"
        },
        ['O'] = new[] {
            " ██████╗ ",
            "██╔═══██╗",
            "██║   ██║",
            "██║   ██║",
            "╚██████╔╝",
            " ╚═════╝ "
        },
        ['P'] = new[] {
            "██████╗ ",
            "██╔══██╗",
            "██████╔╝",
            "██╔═══╝ ",
            "██║     ",
            "╚═╝     "
        },
        ['Q'] = new[] {
            " ██████╗ ",
            "██╔═══██╗",
            "██║   ██║",
            "██║▄▄ ██║",
            "╚██████╔╝",
            " ╚══▀▀═╝ "
        },
        ['R'] = new[] {
            "██████╗ ",
            "██╔══██╗",
            "██████╔╝",
            "██╔══██╗",
            "██║  ██║",
            "╚═╝  ╚═╝"
        },
        ['S'] = new[] {
            "███████╗",
            "██╔════╝",
            "███████╗",
            "╚════██║",
            "███████║",
            "╚══════╝"
        },
        ['T'] = new[] {
            "████████╗",
            "╚══██╔══╝",
            "   ██║   ",
            "   ██║   ",
            "   ██║   ",
            "   ╚═╝   "
        },
        ['U'] = new[] {
            "██╗   ██╗",
            "██║   ██║",
            "██║   ██║",
            "██║   ██║",
            "╚██████╔╝",
            " ╚═════╝ "
        },
        ['V'] = new[] {
            "██╗   ██╗",
            "██║   ██║",
            "██║   ██║",
            "╚██╗ ██╔╝",
            " ╚████╔╝ ",
            "  ╚═══╝  "
        },
        ['W'] = new[] {
            "██╗    ██╗",
            "██║    ██║",
            "██║ █╗ ██║",
            "██║███╗██║",
            "╚███╔███╔╝",
            " ╚══╝╚══╝ "
        },
        ['X'] = new[] {
            "██╗  ██╗",
            "╚██╗██╔╝",
            " ╚███╔╝ ",
            " ██╔██╗ ",
            "██╔╝ ██╗",
            "╚═╝  ╚═╝"
        },
        ['Y'] = new[] {
            "██╗   ██╗",
            "╚██╗ ██╔╝",
            " ╚████╔╝ ",
            "  ╚██╔╝  ",
            "   ██║   ",
            "   ╚═╝   "
        },
        ['Z'] = new[] {
            "███████╗",
            "╚══███╔╝",
            "  ███╔╝ ",
            " ███╔╝  ",
            "███████╗",
            "╚══════╝"
        },
        ['0'] = new[] {
            " ██████╗ ",
            "██╔═████╗",
            "██║██╔██║",
            "████╔╝██║",
            "╚██████╔╝",
            " ╚═════╝ "
        },
        ['1'] = new[] {
            " ██╗",
            "███║",
            "╚██║",
            " ██║",
            " ██║",
            " ╚═╝"
        },
        ['2'] = new[] {
            "██████╗ ",
            "╚════██╗",
            " █████╔╝",
            "██╔═══╝ ",
            "███████╗",
            "╚══════╝"
        },
        ['3'] = new[] {
            "██████╗ ",
            "╚════██╗",
            " █████╔╝",
            " ╚═══██╗",
            "██████╔╝",
            "╚═════╝ "
        },
        ['4'] = new[] {
            "██╗  ██╗",
            "██║  ██║",
            "███████║",
            "╚════██║",
            "     ██║",
            "     ╚═╝"
        },
        ['5'] = new[] {
            "███████╗",
            "██╔════╝",
            "███████╗",
            "╚════██║",
            "███████║",
            "╚══════╝"
        },
        ['6'] = new[] {
            " ██████╗ ",
            "██╔════╝ ",
            "███████╗ ",
            "██╔═══██╗",
            "╚██████╔╝",
            " ╚═════╝ "
        },
        ['7'] = new[] {
            "███████╗",
            "╚════██║",
            "    ██╔╝",
            "   ██╔╝ ",
            "   ██║  ",
            "   ╚═╝  "
        },
        ['8'] = new[] {
            " █████╗ ",
            "██╔══██╗",
            "╚█████╔╝",
            "██╔══██╗",
            "╚█████╔╝",
            " ╚════╝ "
        },
        ['9'] = new[] {
            " █████╗ ",
            "██╔══██╗",
            "╚██████║",
            " ╚═══██║",
            " █████╔╝",
            " ╚════╝ "
        },
        [' '] = new[] {
            "    ",
            "    ",
            "    ",
            "    ",
            "    ",
            "    "
        },
        ['-'] = new[] {
            "      ",
            "      ",
            "█████╗",
            "╚════╝",
            "      ",
            "      "
        }
    };

    public static void Write(string text, RgbColor startColor, RgbColor endColor, Position position = Position.Center, GradientDirection direction = GradientDirection.Diagonal)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        text = text.ToUpperInvariant();
        int height = 6;
        StringBuilder[] rows = new StringBuilder[height];
        for (int r = 0; r < height; r++)
        {
            rows[r] = new StringBuilder();
        }

        // Собираем слово
        foreach (char ch in text)
        {
            string[] glyph;
            if (!BlockFont.TryGetValue(ch, out glyph))
            {
                glyph = BlockFont[' '];
            }

            for (int r = 0; r < height; r++)
            {
                string line = glyph[r];
                rows[r].Append(line).Append(" ");
            }
        }

        string[] finalLines = new string[height];
        int maxWidth = 0;
        for (int r = 0; r < height; r++)
        {
            finalLines[r] = rows[r].ToString().TrimEnd();
            if (finalLines[r].Length > maxWidth)
            {
                maxWidth = finalLines[r].Length;
            }
        }

        int startX, startY;
        GetCoordinates(position, maxWidth, height, out startX, out startY);

        // Отрисовка
        StringBuilder sb = new StringBuilder();
        for (int y = 0; y < height; y++)
        {
            int consoleY = startY + y;
            if (consoleY < 0 || consoleY >= Console.WindowHeight)
            {
                continue;
            }

            Console.SetCursorPosition(Math.Max(0, startX), consoleY);
            sb.Clear();
            string line = finalLines[y];
            for (int x = 0; x < line.Length; x++)
            {
                char c = line[x];
                if (c == ' ')
                {
                    sb.Append(' ');
                    continue;
                }
                float t = 0f;
                switch (direction)
                {
                    case GradientDirection.Vertical:
                        t = (float)y / (height - 1);
                        break;
                    case GradientDirection.Horizontal:
                        t = maxWidth > 1 ? (float)x / (maxWidth - 1) : 0f;
                        break;
                    case GradientDirection.Diagonal:
                        float tx = maxWidth > 1 ? (float)x / (maxWidth - 1) : 0f;
                        float ty = (float)y / (height - 1);
                        t = (tx + ty) * 0.5f;
                        break;
                }
                RgbColor col = Interpolate(startColor, endColor, t);
                sb.Append($"\x1b[38;2;{col.R};{col.G};{col.B}m{c}");
            }
            sb.Append("\x1b[0m");
            Console.Write(sb.ToString());
        }
    }

    private static RgbColor Interpolate(RgbColor c1, RgbColor c2, float t)
    {
        if (t < 0f)
            t = 0f;
        if (t > 1f)
            t = 1f;
        return new RgbColor(
        (byte)(c1.R + (c2.R - c1.R) * t),
        (byte)(c1.G + (c2.G - c1.G) * t),
        (byte)(c1.B + (c2.B - c1.B) * t)
        );
    }

    private static void GetCoordinates(Position position, int width, int height, out int x, out int y)
    {
        int winW = Console.WindowWidth;
        int winH = Console.WindowHeight;
        x = 0;
        y = 0;
        switch (position)
        {
            case Position.Top:
            case Position.Center:
            case Position.Bottom:
                x = (winW - width) / 2;
                break;
            case Position.TopRight:
            case Position.Right:
            case Position.BottomRight:
                x = winW - width;
                break;
        }
        switch (position)
        {
            case Position.Left:
            case Position.Center:
            case Position.Right:
                y = (winH - height) / 2;
                break;
            case Position.BottomLeft:
            case Position.Bottom:
            case Position.BottomRight:
                y = winH - height;
                break;
        }
        x = Math.Max(0, x);
        y = Math.Max(0, y);
    }

    public static Dictionary<string, bool> Swith = new Dictionary<string, bool>();
    public static int SelectedIndex = 0;

    public static void ConsoleSwith()
    {
        char selectorBar = '│';
        int Indentation = 25;

        int CountSwithItem = Swith.Count;
        if (CountSwithItem == 0)
        {
            return;
        }

        var keys = Swith.Keys.ToList();

        for (int i = 0; i < CountSwithItem; i++)
        {
            string name = keys[i];
            bool state = Swith[name];

            if (i == SelectedIndex)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"{selectorBar}");
            }
            else
            {
                Console.Write(" ");
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" {name}");

            Console.CursorLeft = Indentation;

            if (state)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" Вкл");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Выкл");
            }
        }
        Console.ForegroundColor = ConsoleColor.White;
    }
}