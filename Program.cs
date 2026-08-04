using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace MusicLinker
{
    internal class Program
    {
        const string SRC_PATH = "D:\\Music\\Master";
        const string DST_PATH = "D:\\Music\\rekordbox";

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool CreateHardLink(
            string lpFileName,
            string lpExistingFileName,
            IntPtr lpSecurityAttributes
        );
        
        static void Main(string[] args)
        {
            try
            {
                Run();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex);
                Console.ResetColor();

                Console.WriteLine();
                Console.Write("Press any key to continue . . .");
                Console.ReadKey(true);

                return;
            }
        }

        static void Run()
        {
            if (!Directory.Exists(SRC_PATH))
            {
                Console.Error.WriteLine($"Source not found: {SRC_PATH}");
                return;
            }

            Console.WriteLine($"Source      : {SRC_PATH}");
            Console.WriteLine($"Destination : {DST_PATH}");

            foreach (string sourceFile in Directory.EnumerateFiles(SRC_PATH, "*", SearchOption.AllDirectories))
            {
                string relative = Path.GetRelativePath(SRC_PATH, sourceFile);

                string destPath = Path.Combine(DST_PATH, relative);
                string destDir = Path.GetDirectoryName(destPath)!;

                Directory.CreateDirectory(destDir);

                if (File.Exists(destPath))
                {
                    Console.WriteLine($"Already exists: {destPath}");
                    continue;
                }

                if (!CreateHardLink(destPath, sourceFile, IntPtr.Zero))
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }

                Console.WriteLine($"Linked: {relative}");
            }

            return;
        }
    }
}
