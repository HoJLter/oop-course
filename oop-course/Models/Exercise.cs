using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace oop_course.Models
{
    public class Exercise
    {
        public int Id { get; }
        public string Title { get; }
        public string ExerciseText { get; }
        public int Difficulty {  get; }

        public Exercise(int id, string title, string exerciseText, int difficulty)
        {
            Id = id;
            Title = title;
            ExerciseText = exerciseText;
            Difficulty = difficulty;
        }
    }
}
