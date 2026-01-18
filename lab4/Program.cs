using System.Diagnostics;
using System.Text;

var folder = args.Length > 0 ? args[0] : Directory.GetCurrentDirectory();

Console.WriteLine($"Папка: {folder}");
if (!Directory.Exists(folder))
{
    Console.WriteLine("Директория не найдена");
    return;
}

var sw = Stopwatch.StartNew();
var spacesWhole = await SpaceCounter.CountSpacesWholeFileAsync(folder);
sw.Stop();
Console.WriteLine($"Сценарий 1 (задача на файл, чтение целиком): пробелов = {spacesWhole}, время = {sw.ElapsedMilliseconds} мс");

sw.Restart();
var spacesPerLine = await SpaceCounter.CountSpacesPerLineTasksAsync(folder);
sw.Stop();
Console.WriteLine($"Сценарий 2 (задача на строку, построчно): пробелов = {spacesPerLine}, время = {sw.ElapsedMilliseconds} мс");

static class SpaceCounter
{
    public static async Task<long> CountSpacesWholeFileAsync(string folderPath)
    {
        var files = Directory.EnumerateFiles(folderPath, "*", SearchOption.TopDirectoryOnly).ToArray();

        var tasks = new Task<int>[files.Length];
        for (int i = 0; i < files.Length; i++)
        {
            var file = files[i];
            tasks[i] = Task.Run(async () =>
            {
                string text;
                try
                {
                    text = await File.ReadAllTextAsync(file, Encoding.UTF8);
                }
                catch
                {
                    return 0;
                }
                return CountSpaces(text);
            });
        }

        var results = await Task.WhenAll(tasks);
        long total = 0;
        for (int i = 0; i < results.Length; i++) total += results[i];
        return total;
    }

    public static async Task<long> CountSpacesPerLineTasksAsync(string folderPath)
    {
        var files = Directory.EnumerateFiles(folderPath, "*", SearchOption.TopDirectoryOnly);

        var allTasks = new List<Task<int>>();

        foreach (var file in files)
        {
            IEnumerable<string> lines;
            try
            {
                lines = File.ReadLines(file, Encoding.UTF8);
            }
            catch
            {
                continue;
            }

            foreach (var line in lines)
            {
                var localLine = line;
                allTasks.Add(Task.Run(() => CountSpaces(localLine)));
            }
        }

        var results = await Task.WhenAll(allTasks);
        long total = 0;
        for (int i = 0; i < results.Length; i++) total += results[i];
        return total;
    }

    static int CountSpaces(string text)
    {
        int count = 0;
        for (int i = 0; i < text.Length; i++)
            if (text[i] == ' ')
                count++;
        return count;
    }
}
