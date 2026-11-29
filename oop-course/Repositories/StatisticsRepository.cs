
using System.Text.Json;
using oop_course.Models;

namespace oop_course.Repositories
{
    public class StatisticsRepository
    {
        private readonly string _filePath;

        public StatisticsRepository()
        {
            _filePath = "Resources/results.json";
        }

        public List<TrainingResult> GetAll()
        {
            if (!File.Exists(_filePath))
            {
                return new List<TrainingResult>();
            }

            string json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<TrainingResult>>(json) ?? new List<TrainingResult>();
        }

        public void Add(TrainingResult result)
        {
            var results = GetAll();

            results.Add(result);

            string json = JsonSerializer.Serialize(
                results,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(_filePath, json);
        }
    }
}
