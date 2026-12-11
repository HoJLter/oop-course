using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using oop_course.Models;

namespace oop_course.Repositories
{
    public class ExerciseRepository
    {
        private readonly List<Exercise> _exs;

        public ExerciseRepository() : this(Path.Combine(AppContext.BaseDirectory, "Resources", "exercises.json"))
        {
        }

        public ExerciseRepository(string filePath)
        {
            string json = File.ReadAllText(filePath);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            _exs = JsonSerializer.Deserialize<List<Exercise>>(json, options) ?? [];
        }

        public List<Exercise> GetAll()
        {
            return new List<Exercise>(_exs);
        }

        public Exercise? GetByID(int id)
        {
            var exercises = this.GetAll();

            foreach (var ex in exercises)
            {
                if (ex.Id == id)
                {
                    return ex;
                }
            }

            return null;
        }
    }
}
