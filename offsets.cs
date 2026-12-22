using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;

namespace CheatCS2
{
    public class offsets
    {
        // =========================================================================
        // Базовые офсеты
        // =========================================================================

        public static int dwLocalPlayerPawn = 0x255EAB8;          // Указатель на текущего локального игрока
        public static int dwLocalPlayerController = 0x2536300;    // Указатель на контроллер локального игрока
        public static int dwEntityList = 0x2714590;               // Начало списка всех сущностей в матче
        public static int dwViewMatrix = 0x25643D0;               // Матрица просмотра для перевода 3D координат мира в 2D координаты экрана
        public static int dwViewAngles = 0x2574BE8;               // QAngle/Vector3 — текущие углы обзора камеры локального игрока

        // =========================================================================
        // Контроллер игрока
        // =========================================================================

        public static int m_sSanitizedPlayerName = 0x878;         // Ссылка на строку — "чистый" никнейм игрока без скрытых спецсимволов
        public static int m_iszPlayerName = 0x6F0;                // Ссылка на строку — оригинальный никнейм игрока
        public static int m_hPlayerPawn = 0x92C;                  // Хэндл — связующий индекс, указывающий на живое тело этого контроллера
        public static int m_bPawnIsAlive = 0x934;                 // bool — флаг, жив ли привязанный к контроллеру персонаж

        // =========================================================================
        // Сущность / тело игрока
        // =========================================================================

        public static int m_hController = 0x14BC;                 // Хэндл — обратная ссылка с живого тела на его контроллер
        public static int m_iTeamNum = 0x3E7;                     // uint8 — номер команды
        public static int m_iHealth = 0x34C;                      // текущее количество здоровья игрока
        public static int m_iMaxHealth = 0x350;                   // максимальное здоровье игрока
        public static int m_lifeState = 0x354;                    // uint8 — жизненное состояние
        public static int m_vOldOrigin = 0x14A4;                  // Vector3 — трехмерные координаты ног игрока в пространстве мира
        public static int m_vecAbsVelocity = 0x3F8;               // Vector3 — вектор текущей скорости движения игрока по осям
        public static int m_vecViewOffset = 0xF60;                // Vector3 — смещение позиции глаз/камеры относительно координат ног
        public static int m_iShotsFired = 0x1EE8;                 // int32 — счетчик непрерывных выстрелов за текущую очередь
        public static int m_pGameSceneNode = 0x330;               // Указатель — нода графической сцены, необходима для отрисовки и получения костей скелета
        public static int m_entitySpottedState = 0x1F78;          // Структура EntitySpottedState_t — состояние видимости сущности на радаре и для других игроков
        public static int m_pAimPunchServices = 0x1598;           // Указатель/структура сервисов отдачи

        // =========================================================================
        // Вложенные структуры
        // =========================================================================

        public static int m_bSpottedByMask = 0xC;                 // uint32[2] — битовая маска ID игроков, которые видят цель
        public static int m_predictableBaseAngle = 0x50;          // QAngle — предсказуемый базовый угол отдачи
        public static int m_unpredictableBaseAngle = 0xA4;        // QAngle — непредсказуемый базовый угол отдачи

        // =========================================================================
        // Графическая нода и кости
        // =========================================================================

        public static int m_bDormant = 0x103;                     // bool — флаг "спящей" сущности
        public static int m_vecAbsOrigin = 0xC8;                  // Vector3 — абсолютная позиция отрисовки объекта
        public static int m_modelState = 0x140;                   // Указатель — структура внутри GameSceneNode, ведущая к массиву костей

        // • Голова и позвоночник
        public static int BONE_PELVIS = 2;                         // Таз (Основание скелета)   
        public static int BONE_SPINE = 3;                          // Живот / Нижняя часть позвоночника
        public static int BONE_CHEST = 4;                          // Грудь / Верхняя часть позвоночника
        public static int BONE_NECK = 6;                           // Шея
        public static int BONE_HEAD = 7;                           // Голова

        // • Левая рука
        public static int BONE_L_SHOULDER = 9;                     // Левое плечо
        public static int BONE_L_ELBOW = 10;                       // Левый локоть
        public static int BONE_L_HAND = 11;                        // Левая кисть

        // • Правая рука
        public static int BONE_R_SHOULDER = 13;                    // Правое плечо
        public static int BONE_R_ELBOW = 14;                       // Правый локоть
        public static int BONE_R_HAND = 24;                        // Правая кисть

        // • Левая нога
        public static int BONE_L_HIP = 20;                         // Левое бедро
        public static int BONE_L_KNEE = 21;                        // Левый колено
        public static int BONE_L_FOOT = 22;                        // Левая стопа

        // • Правая нога
        public static int BONE_R_HIP = 17;                         // Правое бедро
        public static int BONE_R_KNEE = 18;                        // Правое колено
        public static int BONE_R_FOOT = 19;                        // Правая стопа

        public static readonly int[] AllBoneIds =
        {
            BONE_PELVIS, BONE_SPINE, BONE_CHEST, BONE_NECK, BONE_HEAD,
            BONE_L_SHOULDER, BONE_L_ELBOW, BONE_L_HAND,
            BONE_R_SHOULDER, BONE_R_ELBOW, BONE_R_HAND,
            BONE_L_HIP, BONE_L_KNEE, BONE_L_FOOT,
            BONE_R_HIP, BONE_R_KNEE, BONE_R_FOOT
        };

        public static readonly int[] BoneConnections =
        {
            BONE_PELVIS, BONE_SPINE,                // Готов
            BONE_SPINE, BONE_CHEST,                 // Готов
            BONE_CHEST, BONE_NECK,                  // Готов
            BONE_NECK, BONE_HEAD,                   // Готов

            BONE_NECK, BONE_L_SHOULDER,             // Готов
            BONE_L_SHOULDER, BONE_L_ELBOW,          // Готов
            BONE_L_ELBOW, BONE_L_HAND,              // Готов

            BONE_NECK, BONE_R_SHOULDER,             // Готов
            BONE_R_SHOULDER, BONE_R_ELBOW,          // Готов
            BONE_R_ELBOW, BONE_R_HAND,              // Готов

            BONE_PELVIS, BONE_L_HIP,                // Готов
            BONE_L_HIP, BONE_L_KNEE,                // Готов
            BONE_L_KNEE, BONE_L_FOOT,               // Готов

            BONE_PELVIS, BONE_R_HIP,                // Готов
            BONE_R_HIP, BONE_R_KNEE,                // Готов
            BONE_R_KNEE, BONE_R_FOOT                // Готов
        }; 

        public static void UpdateOffsets()
        {
            bool DownloadDumper = false;
            string DefaultNameDumper = "cs2-dumper.exe";
            string DefaultDir = @"C:\Program Files\Dumper_CS2";
            string DefaultPathDumper = Path.Combine(DefaultDir, DefaultNameDumper);
            string ArgumentStart = "-o \"E:\\dumper_output\" -f json";

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            // Если файла нет
            if (!File.Exists(DefaultPathDumper))
            {
                if (DownloadDumper)
                {
                    ExtractDumper(DefaultDir);
                }
                else
                {
                    // Код чтобы посмотреть офсеты через гитхаб
                }
            }
            else
            {
                try
                {
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = DefaultPathDumper,
                        Arguments = ArgumentStart,
                        UseShellExecute = true
                    };
                    Process.Start(startInfo);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось запустить дампер: {ex.Message}");
                }
            }
        }

        public static void ExtractDumper(string outputPath)
        {
            string resourceName = "CheatCS2.Resources.cs2-dumper.exe";

            Assembly assembly = Assembly.GetExecutingAssembly();

            using (Stream resourceStream = assembly.GetManifestResourceStream(resourceName))
            {
                if (resourceStream == null)
                {
                    throw new Exception("Ресурс не найден.");
                }

                // Создаем папку, если её нет
                string dir = Path.GetDirectoryName(outputPath);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                // Записываем байты из ресурсов на диск
                using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
                {
                    resourceStream.CopyTo(fileStream);
                }
            }
        }
    }
}
