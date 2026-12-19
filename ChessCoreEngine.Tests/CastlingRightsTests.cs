using ChessEngine.Engine;
using NUnit.Framework;

namespace ChessCoreEngine.Tests;

[TestFixture]
public class CastlingRightsTests
{
    [TestCase("w", "a1a3", "b7b6", "a3a1", "b6b5", 2)]
    [TestCase("w", "h1h3", "b7b6", "h3h1", "b6b5", 6)]
    [TestCase("b", "a8a6", "b2b3", "a6a8", "b3b4", 2)]
    [TestCase("b", "h8h6", "b2b3", "h6h8", "b3b4", 6)]
    public void ReturningRookDoesNotRestoreCastling(string side, string rookOut,
        string reply, string rookBack, string secondReply, int forbiddenFile)
    {
        var engine = new Engine($"r3k2r/1p6/8/8/8/8/1P6/R3K2R {side} KQkq - 0 1");
        byte row = side == "w" ? (byte)7 : (byte)0;
        bool CanCastle(int file) =>
            engine.GetValidMoves(4, row).Any(move => move[0] == file && move[1] == row);

        Assert.That(CanCastle(forbiddenFile), Is.True);
        foreach (var move in new[] { rookOut, reply, rookBack, secondReply })
            Assert.That(engine.MovePieceAN(move), Is.True, move);

        Assert.That(CanCastle(forbiddenFile), Is.False);
        Assert.That(CanCastle(8 - forbiddenFile), Is.True);
    }
}
