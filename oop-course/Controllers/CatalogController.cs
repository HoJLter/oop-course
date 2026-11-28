using oop_course.Models;
using oop_course.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_course.Controllers
{
    internal class CatalogController
    {
        private readonly ExerciseRepository _exerciseRepository;

        public CatalogController(ExerciseRepository repo)
        { 
            _exerciseRepository = repo;
        }

        public List<Exercise> GetExerciseList()
        {
            return _exerciseRepository.GetAll();
        }

        public Exercise? GetExerciseById(int id)
        {
            return _exerciseRepository.GetByID(id);
        }
    }
}
