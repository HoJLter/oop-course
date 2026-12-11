using oop_course.Models;

namespace oop_course.Tests
{
    [TestClass]
    public class TrainingSessionTests
    {
        private readonly TrainingSession _session = new(new Exercise(1, "Короткий текст", "кот", 1));

        [TestMethod]
        [DataRow("кот", 0, 100.0)]
        [DataRow("кор", 1, 100.0 * 2 / 3)]
        public void FinishCalculatesResultFromFinalInput(string input, int errors, double accuracy)
        {
            _session.UpdateInput("ка");
            _session.UpdateInput("к");
            _session.UpdateInput(input);
            _session.Finish();

            var result = _session.Result!;
            Assert.AreEqual(SessionStatus.Completed, _session.Status);
            Assert.AreEqual(3, result.CharactersCount);
            Assert.AreEqual(errors, result.ErrorsCount);
            Assert.AreEqual(accuracy, result.Accuracy, 0.0001);
        }

        [TestMethod]
        public void ResultCalculatesSpeedFromDuration()
        {
            var result = new TrainingResult(1, "Короткий текст", DateTime.UnixEpoch,
                TimeSpan.FromSeconds(30), 3, 1);

            Assert.AreEqual(6.0, result.Speed, 0.0001);
        }

        [TestMethod]
        public void FinishRejectsCreatedIncompleteAndCancelledSession()
        {
            Assert.ThrowsExactly<InvalidOperationException>(() => _session.Finish());
            Assert.AreEqual(SessionStatus.Created, _session.Status);
            _session.UpdateInput("к");
            Assert.ThrowsExactly<InvalidOperationException>(() => _session.Finish());
            Assert.AreEqual(SessionStatus.Running, _session.Status);
            _session.Cancel();
            Assert.ThrowsExactly<InvalidOperationException>(() => _session.Finish());
            Assert.ThrowsExactly<InvalidOperationException>(() => _session.UpdateInput("кот"));
            Assert.IsNull(_session.Result);
        }

        [TestMethod]
        [DataRow("", SessionStatus.Created)]
        [DataRow("к", SessionStatus.Running)]
        public void RejectsOverlongInputWithoutChangingSession(string initialInput, SessionStatus status)
        {
            _session.UpdateInput(initialInput);
            Assert.ThrowsExactly<ArgumentException>(() => _session.UpdateInput("коты"));

            Assert.AreEqual(status, _session.Status);
            Assert.AreEqual(initialInput, _session.TypedText);
            Assert.IsNull(_session.Result);
        }

        [TestMethod]
        public void CompletedSessionRejectsFurtherTransitions()
        {
            _session.UpdateInput("кот");
            _session.Finish();
            var result = _session.Result;

            Assert.ThrowsExactly<InvalidOperationException>(() => _session.Finish());
            Assert.ThrowsExactly<InvalidOperationException>(() => _session.Cancel());
            Assert.ThrowsExactly<InvalidOperationException>(() => _session.UpdateInput("кор"));
            Assert.AreSame(result, _session.Result);
        }
    }
}
