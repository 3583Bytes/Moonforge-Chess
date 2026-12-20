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

    [TestCase("r3k1r1/8/8/8/8/1N6/2p5/4K3 b q - 0 1", "c2c1", "b3c1", "e8c8", 0)]
    [TestCase("4k3/2P5/1n6/8/8/8/8/R3K1R1 w Q - 0 1", "c7c8", "b6c8", "e1c1", 7)]
    [TestCase("1r2k2r/8/8/8/8/6N1/5p2/4K3 b k - 0 1", "f2f1", "g3f1", "e8g8", 0)]
    [TestCase("4k3/5P2/6n1/8/8/8/8/1R2K2R w K - 0 1", "f7f8", "g6f8", "e1g1", 7)]
    public void CapturedPromotionDoesNotCancelUnmovedRooksRight(
        string fen, string promotion, string capture, string castle, int row)
    {
        var engine = new Engine(fen) { PromoteToPieceType = ChessPieceType.Rook };
        Assert.That(engine.MovePieceAN(promotion), Is.True, promotion);
        Assert.That(engine.MovePieceAN(capture), Is.True, capture);
        Assert.That(engine.FEN.Split(' ')[2], Is.EqualTo(fen.Split(' ')[2]));

        int file = castle[2] - 'a';
        bool OffersCastle(Engine position) => position.GetValidMoves(4, (byte)row)
            .Any(move => move[0] == file && move[1] == row);

        Assert.That(OffersCastle(new Engine(engine.FEN)), Is.True, "Reloaded position");
        Assert.That(OffersCastle(engine), Is.True, "Played position");
        Assert.That(engine.MovePieceAN(castle), Is.True, castle);
    }
}
