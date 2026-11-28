using oop_course.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_course.Controllers
{
    public class TrainingController
    {
        public TrainingSession? Session { get; private set; }


        public void CreateSession(Exercise ex)
        {
            Session = new TrainingSession(ex);
        }

        public void UpdateInput(string input)
        {
            if (Session == null)
            {
                throw new Exception("Сессия не создана");
            }

            if (Session.Status == SessionStatus.Created)
            {
                Session.Start();
            }

            Session.UpdateInput(input);
        }

        public void FinishTraining()
        {
            if (Session == null)
            {
                throw new Exception("Сессия не создана");
            }

            Session.Finish();
        }

        public void CancelTraining()
        {
            Session?.Cancel();
        }
    }
}
