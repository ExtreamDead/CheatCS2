using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace CheatCS2
{
    public class Memory
    {
        [DllImport("kernel32.dll")]
        private static extern System.IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        private static extern bool ReadProcessMemory(System.IntPtr hProcess, System.IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

        [DllImport("kernel32.dll")]
        private static extern bool WriteProcessMemory(System.IntPtr hProcess, System.IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesWritten);

        public static System.IntPtr Handle { get; private set; }
        public static System.IntPtr ClientBase { get; private set; }
        public static System.IntPtr Engine2Base { get; private set; }

        public static void Start()
        {
            Process cs2 = Process.GetProcessesByName("cs2")[0];
            Handle = OpenProcess(0x0038 | 0x0400, false, cs2.Id);
            ClientBase = GetModuleBase(cs2, "client.dll");
            Engine2Base = GetModuleBase(cs2, "engine2.dll");
        }

        public static System.IntPtr GetModuleBase(Process proc, string dllName)
        {
            System.IntPtr moduleBase = System.IntPtr.Zero; 

            foreach (ProcessModule module in proc.Modules)
            {
                if (module.ModuleName == dllName)
                {
                    moduleBase = module.BaseAddress; 
                    break;
                }
            }
            return moduleBase;
        }

        public static long ClientAddr(int offset)
        {
            return ClientBase.ToInt64() + offset;
        }
        public static long EngineAddr(int offset)
        {
            return Engine2Base.ToInt64() + offset;
        }

        public static T Read<T>(long address) where T : struct
        {
            int size = Marshal.SizeOf<T>();
            byte[] buffer = new byte[size];
            ReadProcessMemory(Handle, (System.IntPtr)address, buffer, size, out _);

            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            T result = Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
            handle.Free();

            return result;
        }

        // Запись памяти
        public static bool Write<T>(long address, T value) where T : struct
        {
            int size = Marshal.SizeOf<T>();
            byte[] buffer = new byte[size];

            GCHandle handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
            Marshal.StructureToPtr(value, handle.AddrOfPinnedObject(), false);
            handle.Free();

            return WriteProcessMemory(Handle, (System.IntPtr)address, buffer, size, out _);
        }

        // временный вариант для получение имени игрока (я так думаю)
        public static string GetPlayerName(long playerControllerAddress, int offset)
        {
            // буфер
            byte[] buffer = new byte[128];
            int length = 0;

            while (length < buffer.Length)
            {
                byte b = Memory.Read<byte>(playerControllerAddress + offset + length);
                if (b == 0)
                {
                    break;
                }

                buffer[length] = b;
                length++;
            }

            return Encoding.UTF8.GetString(buffer, 0, length);
        }

    }
}
