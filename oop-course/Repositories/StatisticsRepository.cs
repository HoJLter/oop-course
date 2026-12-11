using System.Text.Json;
using oop_course.Models;

namespace oop_course.Repositories
{
    public class StatisticsRepository
    {
        private static readonly object WriteLock = new();
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        private readonly string _filePath;
        private readonly string[] _legacyPaths;

        public StatisticsRepository() : this(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "OopCourse", "results.json"),
            Path.Combine(Environment.CurrentDirectory, "Resources", "results.json"),
            Path.Combine(AppContext.BaseDirectory, "Resources", "results.json"))
        {
        }

        public StatisticsRepository(string filePath, params string[] legacyPaths)
        {
            _filePath = Path.GetFullPath(filePath);
            _legacyPaths = legacyPaths.Select(Path.GetFullPath).Distinct().ToArray();
        }

        public List<TrainingResult> GetAll()
        {
            if (File.Exists(_filePath))
                return ReadResults(_filePath);

            foreach (var legacyPath in _legacyPaths)
            {
                if (!File.Exists(legacyPath))
                    continue;

                var results = ReadResults(legacyPath);
                if (results.Count > 0)
                    return results;
            }

            return [];
        }

        public void Add(TrainingResult result)
        {
            lock (WriteLock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
                using var writeLock = new FileStream(_filePath + ".lock", FileMode.OpenOrCreate,
                    FileAccess.ReadWrite, FileShare.None);

                var results = GetAll();
                if (result.Id != Guid.Empty && results.Any(saved => saved.Id == result.Id))
                    return;

                results.Add(result);
                string temporaryPath = _filePath + ".tmp";
                try
                {
                    File.WriteAllText(temporaryPath, JsonSerializer.Serialize(results, JsonOptions));
                    File.Move(temporaryPath, _filePath, overwrite: true);
                }
                finally
                {
                    File.Delete(temporaryPath);
                }
            }
        }

        private static List<TrainingResult> ReadResults(string path)
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete);
            return JsonSerializer.Deserialize<List<TrainingResult>>(file) ?? [];
        }
    }
}
