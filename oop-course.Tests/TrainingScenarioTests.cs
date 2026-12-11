using oop_course.Controllers;
using oop_course.Repositories;

namespace oop_course.Tests
{
    [TestClass]
    public class TrainingScenarioTests
    {
        private readonly string _directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        private string ResultsPath => Path.Combine(_directory, "data", "results.json");
        private MainController _main = null!;
        private TrainingController _training = null!;

        [TestInitialize]
        public void SetUp()
        {
            Directory.CreateDirectory(_directory);
            string exercisePath = Path.Combine(_directory, "exercises.json");
            File.WriteAllText(exercisePath, """
                [{"id":1,"title":"Короткий текст","exerciseText":"кот","difficulty":1}]
                """);

            var catalog = new CatalogController(new ExerciseRepository(exercisePath));
            var statistics = new StatisticsController(new StatisticsRepository(ResultsPath));
            _training = new TrainingController(statistics);
            _main = new MainController(catalog, _training, statistics);
        }

        [TestCleanup]
        public void CleanUp()
        {
            if (Directory.Exists(_directory))
                Directory.Delete(_directory, recursive: true);
        }

        [TestMethod]
        [DataRow("кот", 0, 100.0)]
        [DataRow("кор", 1, 100.0 * 2 / 3)]
        public void CompletedTrainingIsAvailableInHistory(string input, int errors, double accuracy)
        {
            var exercise = _main.GetExerciseList().Single();
            _main.StartTraining(exercise.Id);
            Assert.IsNull(_main.TrainingStartedAt);
            Assert.IsNull(_main.UpdateTrainingInput("ка"));
            Assert.IsNotNull(_main.TrainingStartedAt);
            Assert.IsNull(_main.UpdateTrainingInput("к"));

            var result = _main.UpdateTrainingInput(input)!;
            Assert.AreEqual(errors, result.ErrorsCount);
            Assert.AreEqual(accuracy, result.Accuracy, 0.0001);

            var saved = new StatisticsRepository(ResultsPath).GetAll().Single();
            Assert.AreNotEqual(Guid.Empty, result.Id);
            Assert.AreEqual(result.Id, saved.Id);
            Assert.AreEqual(exercise.Title, saved.ExerciseTitle);
            Assert.AreEqual(result.Duration, saved.Duration);
            Assert.AreEqual(result.Speed, saved.Speed);
            var statistics = _main.GetStatistics();
            Assert.AreEqual(1, statistics.History.Count);
            Assert.AreEqual(accuracy, statistics.AverageAccuracy, 0.0001);
        }

        [TestMethod]
        public void RepeatedCompletionSavesOnlyOnce()
        {
            _main.StartTraining(1);
            var result = _main.UpdateTrainingInput("кот");

            Assert.AreSame(result, _main.UpdateTrainingInput("кот"));
            Assert.AreSame(result, _training.FinishTraining());
            Assert.AreEqual(1, _main.GetStatistics().History.Count);

            _main.StartTraining(1);
            _main.UpdateTrainingInput("кот");
            Assert.AreEqual(2, _main.GetStatistics().History.Count);
        }

        [TestMethod]
        public void CancelledTrainingDoesNotCreateHistoryEntry()
        {
            _main.StartTraining(1);
            _main.UpdateTrainingInput("к");
            _main.CancelTraining();

            Assert.ThrowsExactly<InvalidOperationException>(() => _training.FinishTraining());
            Assert.ThrowsExactly<InvalidOperationException>(() => _main.UpdateTrainingInput("кот"));
            Assert.AreEqual(0, _main.GetStatistics().History.Count);
        }

        [TestMethod]
        public void FailedWriteCanBeRetriedWithTheSameResult()
        {
            _main.StartTraining(1);
            var dataDirectory = Path.GetDirectoryName(ResultsPath)!;
            File.WriteAllText(dataDirectory, "Блокирует создание каталога");
            Assert.Throws<IOException>(() => _main.UpdateTrainingInput("кот"));
            var result = _training.Session!.Result;
            Assert.IsNotNull(result);

            File.Delete(dataDirectory);
            Assert.AreSame(result, _main.UpdateTrainingInput("кот"));
            Assert.AreEqual(result.Id, _main.GetStatistics().History.Single().Id);
        }

        [TestMethod]
        public void FirstSavePreservesLegacyHistoryWithoutResultIds()
        {
            string legacyPath = Path.Combine(_directory, "old-results.json");
            File.WriteAllText(legacyPath, """
                [{"ExerciseId":1,"ExerciseTitle":"Старое упражнение","CompletedAt":"2026-01-01T12:00:00Z",
                  "Duration":"00:00:30","CharactersCount":3,"ErrorsCount":0}]
                """);

            _main.StartTraining(1);
            var result = _main.UpdateTrainingInput("кот")!;
            string migratedPath = Path.Combine(_directory, "new", "results.json");
            var repository = new StatisticsRepository(migratedPath, legacyPath);
            Assert.AreEqual(Guid.Empty, repository.GetAll().Single().Id);

            repository.Add(result);
            repository.Add(result);

            var history = new StatisticsRepository(migratedPath).GetAll();
            Assert.AreEqual(2, history.Count);
            Assert.AreEqual("Старое упражнение", history[0].ExerciseTitle);
            Assert.AreEqual(result.Id, history[1].Id);
        }
    }
}
