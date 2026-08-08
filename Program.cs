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
        const string IGNORE_PATH = "D:\\Music\\.syncignore";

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
            if (!Directory.Exists(DST_PATH))
            {
                Console.Error.WriteLine($"Destination not found: {DST_PATH}");
                return;
            }

            Console.WriteLine($"Source      : {SRC_PATH}");
            Console.WriteLine($"Destination : {DST_PATH}");
            Console.WriteLine($"SyncIgnore  : {IGNORE_PATH}");

            // .syncignore読み込み、リスト展開
            var ignoreList = new List<string>();
            ignoreList = File.ReadAllLines(IGNORE_PATH).ToList();
            ignoreList = ignoreList.Select((s) => Path.Combine(SRC_PATH, s)).ToList();

            foreach (string sourceFile in Directory.EnumerateFiles(SRC_PATH, "*", SearchOption.AllDirectories))
            {
                // ignoreに書かれた曲は無視
                if (ignoreList.Exists(x => x == sourceFile))
                    continue;

                string relative = Path.GetRelativePath(SRC_PATH, sourceFile);
                string destPath = Path.Combine(DST_PATH, relative);

                // ディレクトリ作成
                Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
                if (File.Exists(destPath))
                    continue;

                // ハードリンク作成
                if (!CreateHardLink(destPath, sourceFile, IntPtr.Zero))
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                Console.WriteLine($"Linked: {relative}");
            }

            Console.WriteLine();
            Console.WriteLine("Created HardLink. Please Enter any key...");
            Console.ReadLine();
            return;
        }
    }
}
