// 261228_code
// 261228_documentation
using System.Numerics;
using Shvlchck.PixelArt.Portraits;
using static Shvlchck.PixelArt.Portraits.SoftShapes;

namespace Shvlchck.Games.WellSpoken.Art;

/// <summary>
/// Somebody from the hips up. They are made of parts with pictures of their own, from the back to the front, and the game puts a picture of
/// each part together at every moment. So a mouth can follow a voice while the eyes blink and the head turns.
/// </summary>
internal abstract class Person
{
    /// <summary>How far a head and a body turn at most, in degrees.</summary>
    public const float HeadDegrees = 32f;
    public const float BodyDegrees = 20f;

    protected static readonly ArtAxis HeadTurn = new("headTurn", -1f, 1f, 11);
    protected static readonly ArtAxis BodyTurn = new("bodyTurn", -1f, 1f, 9);
    protected static readonly ArtAxis HairSwing = new("hairSwing", -1f, 1f, 7);

    private static readonly ArtAxis Lids = new("lids", 0f, 1.2f, 7);
    private static readonly ArtAxis EyeSmile = new("eyeSmile", 0f, 1f, 3);
    private static readonly ArtAxis LookX = new("lookX", -1f, 1f, 5);
    private static readonly ArtAxis LookY = new("lookY", -1f, 1f, 3);
    private static readonly ArtAxis BrowTilt = new("browTilt", -3f, 3f, 7);
    private static readonly ArtAxis MouthCurve = new("mouthCurve", -1f, 1f, 5);
    private static readonly ArtAxis MouthOpen = new("mouthOpen", 0f, 1f, 6);
    private static readonly ArtAxis MouthWidth = new("mouthWidth", 0.6f, 1.2f, 3);
    private static readonly ArtAxis LeftArm = new("leftArm", -1f, 1f, 17);
    private static readonly ArtAxis RightArm = new("rightArm", -1f, 1f, 17);

    /// <summary>The name of the files.</summary>
    public abstract string Name { get; }

    /// <summary>Where the hips are, which do not move, and the shoulders, which move the most when somebody breathes or leans.</summary>
    public abstract float HipsY { get; }

    public abstract float ShouldersY { get; }

    /// <summary>Around this height the head leans.</summary>
    public abstract float NeckY { get; }

    /// <summary>The height of the eyes.</summary>
    public int EyesY => (int)Eyes.Y;

    protected abstract EyeLook Eyes { get; }

    protected abstract BrowLook Brows { get; }

    protected abstract MouthLook Mouth { get; }

    /// <summary>How far to the side and how high somebody can reach, in pixels.</summary>
    protected static readonly ArtArea Everywhere = new(-135, 330, 270, 330);

    /// <summary>Gives all parts from the back to the front.</summary>
    public abstract IReadOnlyList<ArtPart> CreateParts();

    protected static ArtPart CreateBody(Action<PortraitPainter, Turn> draw)
    {
        return new ArtPart("body", "body", Everywhere, [BodyTurn], (painter, numbers) =>
        {
            draw(painter, new Turn(numbers[0] * BodyDegrees));
            painter.DrawOutline(VillageColors.ChooseOutline);
        });
    }

    /// <summary>Makes a part of the head that turns with it.</summary>
    protected static ArtPart CreateHeadPart(string name, Action<PortraitPainter, Turn> draw)
    {
        return new ArtPart(name, "head", Everywhere, [HeadTurn], (painter, numbers) =>
        {
            draw(painter, new Turn(numbers[0] * HeadDegrees));
            painter.DrawOutline(VillageColors.ChooseOutline);
        });
    }

    /// <summary>Makes hair that hangs. It turns with the head and swings a moment later.</summary>
    protected static ArtPart CreateHangingPart(string name, bool hasOutline, Action<PortraitPainter, Turn, float> draw)
    {
        return new ArtPart(name, "head", Everywhere, [HeadTurn, HairSwing], (painter, numbers) =>
        {
            draw(painter, new Turn(numbers[0] * HeadDegrees), numbers[1]);

            if (hasOutline)
            {
                painter.DrawOutline(VillageColors.ChooseOutline);
            }
        });
    }

    /// <summary>Makes cloth that hangs from the body and swings a moment later.</summary>
    protected static ArtPart CreateSwingingCloth(string name, Action<PortraitPainter, float> draw)
    {
        return new ArtPart(name, "body", Everywhere, [HairSwing], (painter, numbers) =>
        {
            draw(painter, numbers[0]);
            painter.DrawOutline(VillageColors.ChooseOutline);
        });
    }

    /// <summary>Makes a part of the head that goes down when the mouth opens, such as a beard.</summary>
    protected static ArtPart CreateJaw(string name, Action<PortraitPainter, Turn, float> draw)
    {
        return new ArtPart(name, "face", Everywhere, [HeadTurn, MouthOpen], (painter, numbers) =>
        {
            draw(painter, new Turn(numbers[0] * HeadDegrees), numbers[1]);
            painter.DrawOutline(VillageColors.ChooseOutline);
        });
    }

    protected IEnumerable<ArtPart> CreateFace()
    {
        int eyes = (int)(Eyes.X + Eyes.HalfWidth + Eyes.Z) + 6;
        ArtArea eyeArea = new(-eyes, (int)Eyes.Y + 14, 2 * eyes, 26);
        ArtArea browArea = new(-eyes, (int)Brows.Y + 14, 2 * eyes, 26);
        int mouth = (int)(Mouth.HalfWidth + Mouth.Z) + 6;
        ArtArea mouthArea = new(-mouth, (int)Mouth.Y + 10, 2 * mouth, (int)Mouth.Drop + 20);
        yield return new ArtPart("mouth", "face", mouthArea, [HeadTurn, MouthCurve, MouthOpen, MouthWidth], (painter, numbers) =>
            Mouth.Draw(painter, new Turn(numbers[0] * HeadDegrees), numbers[1], numbers[2], numbers[3]));
        yield return new ArtPart("eyes", "face", eyeArea, [HeadTurn, Lids, EyeSmile, LookX, LookY], (painter, numbers) =>
            Eyes.Draw(painter, new Turn(numbers[0] * HeadDegrees), numbers[1], numbers[2], new Vector2(numbers[3], numbers[4])));
        yield return new ArtPart("brows", "brows", browArea, [HeadTurn, BrowTilt], (painter, numbers) =>
            Brows.Draw(painter, new Turn(numbers[0] * HeadDegrees), numbers[1]));
    }

    /// <summary>Makes both arms. Each has a pose at -1, 0 and 1, and goes from one to another through 0.</summary>
    protected static IEnumerable<ArtPart> CreateArms(ArmLook look)
    {
        yield return CreateArm("left arm", LeftArm, side: -1, look);
        yield return CreateArm("right arm", RightArm, side: 1, look);
    }

    private static ArtPart CreateArm(string name, ArtAxis axis, int side, ArmLook look)
    {
        return new ArtPart(name, "body", Everywhere, [axis], (painter, numbers) => look.Draw(painter, side, numbers[0]));
    }
}
