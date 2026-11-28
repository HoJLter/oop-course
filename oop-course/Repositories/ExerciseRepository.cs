using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using oop_course.Models;

namespace oop_course.Repositories
{
    class ExerciseRepository
    {
        public List<Exercise> GetAll()
        {
            string json = File.ReadAllText("Resources/exercises.json");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            List<Exercise>? exercises = JsonSerializer.Deserialize<List<Exercise>>(json, options);
            
            return exercises is not null ? exercises: new List<Exercise>();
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
