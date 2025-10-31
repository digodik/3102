using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string projectDir = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;

        Console.Write("Введіть назву теки з конфігурацією: ");
        string folderName = Console.ReadLine() ?? "";

        string configDir = Path.Combine(projectDir, folderName);
        Directory.CreateDirectory(configDir);

        string configPath = Path.Combine(configDir, "appsettings.txt");
        string tmpPath = Path.Combine(configDir, "appsettings.tmp");
        string backupPath = Path.Combine(configDir, "appsettings.bak");

        Console.WriteLine($"\nТека конфігурації: {configDir}");
        Console.WriteLine($"Основний файл: {Path.GetFileName(configPath)}");
        Console.WriteLine($"Резервна копія: {Path.GetFileName(backupPath)}\n");

        string[] txtFile =
        {
            "I wanna sleep",
            "I am tired",
            "really"
        };

        try
        {
            using (var fs = new FileStream(tmpPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var writer = new StreamWriter(fs, new UTF8Encoding(false)))
            {
                foreach (string line in txtFile)
                    await writer.WriteLineAsync(line);

                await writer.FlushAsync();
                fs.Flush(true);
            }

            if (File.Exists(configPath))
            {
                File.Replace(tmpPath, configPath, backupPath, ignoreMetadataErrors: true);
                Console.WriteLine("Конфігурацію оновлено успішно.");
                Console.WriteLine($"Резервна копія створена: {Path.GetFileName(backupPath)}");
            }
            else
            {
                File.Move(tmpPath, configPath);
                Console.WriteLine("Створено новий файл конфігурації.");
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Помилка вводу/виводу: {ex.Message}");
        }

    }
}
