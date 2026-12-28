using GameOverlay.Drawing;

namespace CheatCS2
{
    public class Settings
    {
        public static bool targetIsTeam { get; set; } = false;
        public static string[] colorNames = new string[]
        {
            "Красный",
            "Зеленый",
            "Синий",
            "Желтый",
            "Розовый",
            "Белый",
            "Голубой",
            "Оранжевый",
            "Фиолетовый",
            "Серый"
        };

        public static CustomColor[] chamsColors = new CustomColor[]
        {
            CustomColor.Red,
            CustomColor.Green,
            CustomColor.Blue,
            CustomColor.Yellow,
            CustomColor.Magenta,
            CustomColor.White,
            CustomColor.Cyan,
            CustomColor.Orange,
            CustomColor.Purple,
            CustomColor.Gray
        };
    }
}
