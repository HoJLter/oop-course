using System.Text.Json;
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

        private void CreateEmptyHistory()
        {
            Directory.CreateDirectory(Path.Combine(_directory, "data"));
            File.WriteAllText(ResultsPath, "[]");
        }

        [TestMethod]
        public void CorrectInputSavesOneResult()
        {
            CreateEmptyHistory();
            var exercise = _main.GetExerciseList().Single();
            _main.StartTraining(exercise.Id);
            Assert.IsNull(_main.TrainingStartedAt);
            Assert.IsNull(_main.UpdateTrainingInput("к"));
            Assert.IsNotNull(_main.TrainingStartedAt);

            var result = _main.UpdateTrainingInput("кот");
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.ErrorsCount);
            Assert.AreEqual(100.0, result.Accuracy, 0.0001);

            using var file = JsonDocument.Parse(File.ReadAllText(ResultsPath));
            Assert.AreEqual(1, file.RootElement.GetArrayLength());
            var saved = file.RootElement[0];
            Assert.AreEqual(1, saved.GetProperty("ExerciseId").GetInt32());
            Assert.AreEqual(3, saved.GetProperty("CharactersCount").GetInt32());
            Assert.AreEqual(0, saved.GetProperty("ErrorsCount").GetInt32());
            Assert.AreEqual(100.0, saved.GetProperty("Accuracy").GetDouble(), 0.0001);

            var history = new StatisticsRepository(ResultsPath).GetAll();
            Assert.AreEqual(1, history.Count);
            Assert.AreEqual(exercise.Title, history[0].ExerciseTitle);
            Assert.AreEqual(100.0, history[0].Accuracy, 0.0001);
        }

        [TestMethod]
        public void InputWithOneErrorSavesOneResult()
        {
            CreateEmptyHistory();
            _main.StartTraining(1);
            _main.UpdateTrainingInput("к");
            _main.UpdateTrainingInput("ко");
            var result = _main.UpdateTrainingInput("кор");

            Assert.IsNotNull(result);
            Assert.AreEqual(1, result.ErrorsCount);
            Assert.AreEqual(66.7, Math.Round(result.Accuracy, 1), 0.0001);

            using var file = JsonDocument.Parse(File.ReadAllText(ResultsPath));
            Assert.AreEqual(1, file.RootElement.GetArrayLength());
            var saved = file.RootElement[0];
            Assert.AreEqual(1, saved.GetProperty("ExerciseId").GetInt32());
            Assert.AreEqual(3, saved.GetProperty("CharactersCount").GetInt32());
            Assert.AreEqual(1, saved.GetProperty("ErrorsCount").GetInt32());
            Assert.AreEqual(66.7, Math.Round(saved.GetProperty("Accuracy").GetDouble(), 1), 0.0001);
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
        public void CancelledTrainingLeavesHistoryUnchanged()
        {
            CreateEmptyHistory();
            _main.StartTraining(1);
            _main.UpdateTrainingInput("к");
            _main.CancelTraining();

            Assert.ThrowsExactly<InvalidOperationException>(() => _training.FinishTraining());
            Assert.ThrowsExactly<InvalidOperationException>(() => _main.UpdateTrainingInput("кот"));
            Assert.AreEqual("[]", File.ReadAllText(ResultsPath));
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
