using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Task4.ProcessFinder.Cli
{

    internal static class Native
    {
        // P/Invoke to our exported functions (exact names, Unicode, stdcall).
        [DllImport("Task4.ProcessFinder.dll",
            EntryPoint = "FindProcess",
            CharSet = CharSet.Unicode,
            CallingConvention = CallingConvention.StdCall,
            ExactSpelling = true)]
        public static extern int FindProcess(string processName, ref int pid);

        [DllImport("Task4.ProcessFinder.dll",
            EntryPoint = "FindProcessInSession",
            CharSet = CharSet.Unicode,
            CallingConvention = CallingConvention.StdCall,
            ExactSpelling = true)]
        public static extern int FindProcessInSession(string processName, int sessionId, ref int pid);

        // Helper: current session ID via Win32
        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentProcessId();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool ProcessIdToSessionId(uint dwProcessId, out uint pSessionId);

        public static int GetCurrentSessionId()
        {
            uint sid;
            if (!ProcessIdToSessionId(GetCurrentProcessId(), out sid))
                return 0;
            return (int)sid;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ProcessFinder Demo (.NET Framework 4.7.2)");
            Console.WriteLine("ProcessFinder.dll (matching x64) sits next to this EXE.");
            Console.WriteLine();

            // Example 1: find notepad.exe in ANY session
            int pid = 0;
            int ret = Native.FindProcess("notepad.exe", ref pid);
            Console.WriteLine($"FindProcess(\"notepad.exe\") => return={ret}, pid={pid}");

            // Example 2: find in CURRENT session only
            int sessionId = Native.GetCurrentSessionId();
            pid = 0;
            ret = Native.FindProcessInSession("notepad.exe", sessionId, ref pid);
            Console.WriteLine($"FindProcessInSession(\"notepad.exe\", session {sessionId}) => return={ret}, pid={pid}");

            Console.WriteLine();
            Console.WriteLine("Tip: launch Notepad, then run this program again to see a non-zero PID.");
        }
    }
}
