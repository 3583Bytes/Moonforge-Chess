using ChessEngine.Engine;
using NUnit.Framework;

namespace ChessCoreEngine.Tests;

[TestFixture]
public class RepetitionTests
{
    private static void PlayCycle(Engine engine)
    {
        foreach (var move in new[] { "g1f3", "g8f6", "f3g1", "f6g8" })
            Assert.That(engine.MovePieceAN(move), Is.True, move);
    }

    [Test]
    public void ContinuingAfterThreefoldRepetitionClearsStaleMate()
    {
        var engine = new Engine();
        PlayCycle(engine);
        PlayCycle(engine);
        Assert.That(engine.RepeatedMove, Is.True);

        Assert.That(engine.MovePieceAN("e2e4"), Is.True);
        Assert.That(engine.RepeatedMove, Is.False);
        Assert.That(engine.StaleMate, Is.False);
    }

    [Test]
    public void TwoCyclesReturnToStartingPositionForThirdTime()
    {
        var engine = new Engine();
        PlayCycle(engine);
        Assert.That(engine.GetRepeatedMove(), Is.EqualTo(2));
        Assert.That(engine.RepeatedMove, Is.False);
        PlayCycle(engine);
        Assert.That(engine.GetRepeatedMove(), Is.EqualTo(3));
        Assert.That(engine.RepeatedMove, Is.True);
    }

    [Test]
    public void NewPositionDoesNotInheritPreviousRepetitionCount()
    {
        var engine = new Engine();
        PlayCycle(engine);
        Assert.That(engine.MovePieceAN("g1f3"), Is.True);
        Assert.That(engine.GetRepeatedMove(), Is.EqualTo(2));
        Assert.That(engine.MovePieceAN("e7e5"), Is.True);
        Assert.That(engine.GetRepeatedMove(), Is.EqualTo(1));
    }

    [Test]
    public void SetPositionStartsFreshHistoryWithoutAddingAMove()
    {
        const string fen = "4k1n1/8/8/8/8/8/8/4K1N1 w - - 12 7";
        var engine = new Engine(fen);
        PlayCycle(engine);
        engine.SetPosition(fen);
        Assert.That(engine.GetMoveHistory(), Is.Empty);
        Assert.That(engine.GetRepeatedMove(), Is.EqualTo(1));
        PlayCycle(engine);
        Assert.That(engine.GetRepeatedMove(), Is.EqualTo(2));
    }
}
