namespace CheatCS2
{
    public class SpinBot
    {
        public static bool IsEnabled = false;
        public static float SpinSpeed = 1.0f;
        public static float PitchAngle = 89f;
        public static int Mode = 1;
        public static int ToggleKey = 0x20;
        public static int UpdateDelayMs = 1000;

        public static float NormalizeAngle(float angle) 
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
    }
}
