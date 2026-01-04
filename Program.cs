namespace CS12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string currentDir = AskStartDirectory();

            while (true)
            {
                DirectoryInfo di = new DirectoryInfo(currentDir);
                DirectoryInfo[] dirs;
                FileInfo[] files;

                try
                {
                    dirs = di.GetDirectories();
                    files = di.GetFiles();
                }
                catch
                {
                    Console.WriteLine("Can`t acces directory");
                    Console.ReadLine();
                    currentDir = AskStartDirectory();
                    continue;
                }

                PrintMenu(currentDir, dirs, files);

                Console.Write(":");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateFile(currentDir);
                        break;

                    case "2":
                        DeleteFile(currentDir);
                        break;

                    case "3":
                        CreateFolder(currentDir);
                        break;

                    case "4":
                        DeleteFolder(currentDir);
                        break;

                    case "5":
                        currentDir = GoBack(currentDir);
                        break;

                    case "6":
                        currentDir = GoIntoByNumber(currentDir, dirs);
                        break;

                    case "7":
                        currentDir = GoIntoByPath(currentDir);
                        break;

                    case "8":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static string AskStartDirectory()
        {
            while (true)
            {
                Console.Clear();
                Console.Write("Enter start directory:");
                string? path = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
                    return path;

                Console.WriteLine("Directory doesn`t exist");
                Console.ReadLine();
            }
        }

        static void PrintMenu(string path, DirectoryInfo[] dirs, FileInfo[] files)
        {
            Console.Clear();
            Console.WriteLine($"Directory: {path}");
            Console.WriteLine($"Directories count: {dirs.Length}");
            Console.WriteLine($"Files count: {files.Length}");
            Console.WriteLine();

            Console.WriteLine("Directories:");
            if (dirs.Length == 0)
                Console.WriteLine("  No dirs");
            else
            {
                for (int i = 0; i < dirs.Length; i++)
                    Console.WriteLine($"  {i + 1}. {dirs[i].Name} | Created: {dirs[i].CreationTime}");
            }

            Console.WriteLine();
            Console.WriteLine("Files:");
            if (files.Length == 0)
                Console.WriteLine("  No files");
            else
            {
                foreach (var f in files)
                    Console.WriteLine($"  {f.Name} | Type: {f.Extension} | Created: {f.CreationTime}");
            }

            Console.WriteLine();
            Console.WriteLine("1. Create file");
            Console.WriteLine("2. Del file");
            Console.WriteLine("3. Create folder");
            Console.WriteLine("4. Del folder");
            Console.WriteLine("5. Go to parent directory");
            Console.WriteLine("6. Go into directory by number");
            Console.WriteLine("7. Go into directory by path");
            Console.WriteLine("8. Exit");
            Console.WriteLine();
        }

        static void CreateFile(string dir)
        {
            Console.WriteLine("Enter file name: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrEmpty(name)) return;

            string path = Path.Combine(dir, name);

            Console.WriteLine("Enter text: ");
            Console.WriteLine("*Write nothing to finish");
            using StreamWriter sw = new(path);

            while (true)
            {
                string? line = Console.ReadLine();
                if (string.IsNullOrEmpty(line)) break;
                sw.WriteLine(line);
            }
        }
        static void DeleteFile(string dir)
        {
            Console.Write("Enter file name to delete: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) return;

            string path = Path.Combine(dir, name);

            if (File.Exists(path))
                File.Delete(path);
            else
                Console.WriteLine("File was not found");

            Console.ReadLine();
        }

        static void CreateFolder(string dir)
        {
            Console.Write("Enter folder name: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) return;

            Directory.CreateDirectory(Path.Combine(dir, name));
        }

        static void DeleteFolder(string dir)
        {
            Console.Write("Enter folder name to delete: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) return;

            string path = Path.Combine(dir, name);

            if (Directory.Exists(path))
                Directory.Delete(path, true);
            else
                Console.WriteLine("Folder was not found");

            Console.ReadLine();
        }

        static string GoBack(string dir)
        {
            DirectoryInfo? parent = Directory.GetParent(dir);
            return parent != null ? parent.FullName : dir;
        }

        static string GoIntoByNumber(string currentDir, DirectoryInfo[] dirs)
        {
            if (dirs.Length == 0)
            {
                Console.WriteLine("No directories found");
                Console.ReadLine();
                return currentDir;
            }

            Console.Write("Enter directory num: ");
            if (int.TryParse(Console.ReadLine(), out int n) &&
                n >= 1 && n <= dirs.Length)
            {
                return dirs[n - 1].FullName;
            }

            Console.WriteLine("Invalid num");
            Console.ReadLine();
            return currentDir;
        }

        static string GoIntoByPath(string currentDir)
        {
            Console.Write("Enter directory path: ");
            string? path = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
                return path;

            Console.WriteLine("Directory doesn`t exist");
            Console.ReadLine();
            return currentDir;
        }

    }
}