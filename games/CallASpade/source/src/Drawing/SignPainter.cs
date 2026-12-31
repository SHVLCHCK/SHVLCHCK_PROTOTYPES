// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>Draws numbers and signs that lie on the table or on a card.</summary>
internal sealed class SignPainter : IDisposable
{
    private const int MostDigits = 10;

    private readonly Texture texture;
    private readonly float numberWidth;
    private readonly Mesh[] digits;
    private readonly Mesh slash;
    private readonly Mesh shovel;
    private readonly Mesh pick;
    private readonly Mesh hoe;
    private readonly Mesh bees;

    /// <param name="graphics">The graphics card.</param>
    /// <param name="signs">Where the pictures are.</param>
    /// <param name="picture">The picture with all signs. The painter frees it.</param>
    public SignPainter(GraphicsDevice graphics, SignPictures signs, Texture picture)
    {
        texture = picture;
        numberWidth = signs.NumberWidth;
        digits = [.. Enumerable.Range(0, 10).Select(digit => CreateMesh(graphics, picture, signs, signs.Zero with { Column = signs.Zero.Column + digit }, numberWidth))];
        slash = CreateMesh(graphics, picture, signs, signs.Slash, numberWidth);
        shovel = CreateMesh(graphics, picture, signs, signs.Shovel, width: 1f);
        pick = CreateMesh(graphics, picture, signs, signs.Pick, width: 1f);
        hoe = CreateMesh(graphics, picture, signs, signs.Hoe, width: 1f);
        bees = CreateMesh(graphics, picture, signs, signs.Bees, width: 1f);
    }

    /// <summary>Draws a number.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="surface">What it lies on.</param>
    /// <param name="center">Its middle, from the middle of the surface.</param>
    /// <param name="height">Its height.</param>
    /// <param name="color">Its color.</param>
    /// <param name="number">The number, 0 or higher.</param>
    /// <param name="total">A second number that follows after a line, such as 9 in 4/9, or null.</param>
    public void DrawNumber(Frame frame, in Pose surface, Vector3 center, float height, Color color, int number, int? total = null)
    {
        Span<int> signs = stackalloc int[MostDigits];
        int count = 0;
        AddDigits(signs, ref count, number);

        if (total is int second)
        {
            signs[count++] = digits.Length;
            AddDigits(signs, ref count, second);
        }

        float step = height * numberWidth;

        for (int index = 0; index < count; index++)
        {
            float right = (index - ((count - 1) / 2f)) * step;
            Mesh mesh = signs[index] == digits.Length ? slash : digits[signs[index]];
            Draw(frame, mesh, surface, center + new Vector3(right, 0f, 0f), height, color);
        }
    }

    /// <summary>Draws a tool. For no tool, it draws nothing.</summary>
    public void DrawTool(Frame frame, in Pose surface, Vector3 center, float size, Tool tool)
    {
        Mesh? mesh = tool switch
        {
            Tool.Shovel => shovel,
            Tool.Pick => pick,
            Tool.Hoe => hoe,
            _ => null,
        };

        if (mesh is not null)
        {
            Draw(frame, mesh, surface, center, size, Color.White);
        }
    }

    /// <summary>Draws the bees that close a hole.</summary>
    public void DrawBees(Frame frame, in Pose surface, Vector3 center, float size)
    {
        Draw(frame, bees, surface, center, size, Color.White);
    }

    public void Dispose()
    {
        texture.Dispose();

        foreach (Mesh mesh in (ReadOnlySpan<Mesh>)[.. digits, slash, shovel, pick, hoe, bees])
        {
            mesh.Dispose();
        }
    }

    private static void AddDigits(Span<int> signs, ref int count, int number)
    {
        if (number >= 10)
        {
            AddDigits(signs, ref count, number / 10);
        }

        signs[count++] = number % 10;
    }

    /// <summary>Makes a flat piece with a height of 1, and cuts what is empty beside a narrow sign.</summary>
    private static Mesh CreateMesh(GraphicsDevice graphics, Texture picture, SignPictures signs, PictureCell cell, float width)
    {
        MeshBuilder builder = new();
        float half = width / 2f;
        Vector2 size = new(picture.Width, picture.Height);
        builder.AddPiece(
            [new(-half, 0f, 0.5f), new(half, 0f, 0.5f), new(half, 0f, -0.5f), new(-half, 0f, -0.5f)],
            Vector3.UnitY,
            Color.White,
            place => new Vector2((cell.Column + 0.5f + place.X) * signs.Size, (cell.Row + 0.5f + place.Z) * signs.Size) / size);
        return graphics.CreateMesh(builder.Build());
    }

    private void Draw(Frame frame, Mesh mesh, in Pose surface, Vector3 center, float size, Color color)
    {
        frame.Draw(new MeshInstance(mesh, texture)
        {
            Position = surface.FindPlace(center),
            Rotation = surface.Rotation,
            Scale = new Vector3(size * surface.Scale),
            Tint = color,
            IsLit = false,
        });
    }
}
