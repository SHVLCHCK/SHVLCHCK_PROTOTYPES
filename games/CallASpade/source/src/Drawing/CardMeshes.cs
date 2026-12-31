// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>The 3D shapes of all cards. Each has its own part of one picture on its front, and the same back.</summary>
internal sealed class CardMeshes : IDisposable
{
    /// <summary>Into how many straight pieces a round corner is cut.</summary>
    private const int CornerPieces = 5;

    private readonly Dictionary<Card, Mesh> meshes = [];
    private readonly Mesh treasure;
    private readonly Mesh hidden;

    /// <param name="graphics">The graphics card.</param>
    /// <param name="setups">All cards that can be in a game.</param>
    /// <param name="shape">The size of a card.</param>
    /// <param name="look">Where the pictures are.</param>
    /// <param name="picture">The size of the picture with all cards.</param>
    public CardMeshes(GraphicsDevice graphics, IEnumerable<DuelSetup> setups, CardShape shape, LookFile look, ScreenSize picture)
    {
        CardPictures pictures = look.Cards;

        foreach (Card card in setups.SelectMany(setup => setup.Cards).Distinct())
        {
            meshes.Add(card, graphics.CreateMesh(Create(shape, look, GetCell(pictures, card), picture)));
        }

        treasure = graphics.CreateMesh(Create(shape, look, pictures.Treasure, picture));
        hidden = graphics.CreateMesh(Create(shape, look, pictures.Back, picture));
    }

    /// <summary>A treasure card without numbers.</summary>
    public Mesh Treasure => treasure;

    /// <summary>A card with a back on both sides. Whoever draws a hidden card does not need to know which one it is.</summary>
    public Mesh Hidden => hidden;

    public Mesh Get(Card card)
    {
        return meshes[card];
    }

    public void Dispose()
    {
        foreach (Mesh mesh in meshes.Values)
        {
            mesh.Dispose();
        }

        treasure.Dispose();
        hidden.Dispose();
    }

    /// <summary>Makes a thin card around the middle, with its front up and its upper edge to the back.</summary>
    /// <param name="shape">The size.</param>
    /// <param name="look">The pictures and the color of the edge.</param>
    /// <param name="front">The picture on the front.</param>
    /// <param name="picture">The size of the picture with all cards.</param>
    public static MeshData Create(CardShape shape, LookFile look, PictureCell front, ScreenSize picture)
    {
        Vector2[] outline = CreateOutline(shape);
        float height = shape.Thickness / 2f;
        MeshBuilder builder = new();
        builder.AddPiece(
            [.. outline.Select(place => new Vector3(place.X, height, place.Y))],
            Vector3.UnitY,
            Color.White,
            place => FindTexturePlace(new Vector2(place.X, place.Z), shape, look.Cards, front, picture));

        // Turned over from left to right, the back has its left edge where the front has its right one.
        builder.AddPiece(
            [.. outline.Select(place => new Vector3(place.X, -height, place.Y))],
            -Vector3.UnitY,
            Color.White,
            place => FindTexturePlace(new Vector2(-place.X, place.Z), shape, look.Cards, look.Cards.Back, picture));

        // The upper edge of every picture is plain paper, which the color of the edge darkens.
        Vector2 paper = FindTexturePlace(new Vector2(0f, -shape.Height * 0.49f), shape, look.Cards, front, picture);

        for (int index = 0; index < outline.Length; index++)
        {
            Vector2 first = outline[index];
            Vector2 second = outline[(index + 1) % outline.Length];
            Vector2 along = second - first;
            Vector3 outward = Vector3.Normalize(new Vector3(-along.Y, 0f, along.X));
            outward = Vector3.Dot(outward, new Vector3(first.X, 0f, first.Y)) < 0f ? -outward : outward;
            builder.AddPiece(
                [new(first.X, height, first.Y), new(second.X, height, second.Y), new(second.X, -height, second.Y), new(first.X, -height, first.Y)],
                outward,
                look.CardEdge,
                _ => paper);
        }

        return builder.Build();
    }

    /// <summary>Finds the picture of a card. The numbers of a tool follow each other to the right.</summary>
    public static PictureCell GetCell(CardPictures pictures, Card card)
    {
        PictureCell cell = card.Kind switch
        {
            CardKind.Digging => card.Tool switch
            {
                Tool.Shovel => pictures.Shovel,
                Tool.Pick => pictures.Pick,
                _ => pictures.Hoe,
            },
            CardKind.Heap => pictures.Heap,
            CardKind.HoneyCake => pictures.HoneyCake,
            CardKind.Bees => pictures.Bees,
            CardKind.Hammer => pictures.Hammer,
            CardKind.Spectacles => pictures.Spectacles,
            _ => pictures.Claw,
        };
        return card.Kind == CardKind.Digging ? cell with { Column = cell.Column + card.Number - 1 } : cell;
    }

    private static Vector2 FindTexturePlace(
        Vector2 place, CardShape shape, CardPictures pictures, PictureCell cell, ScreenSize picture)
    {
        // Half a pixel stays free at each side, so that no color of the neighbor comes in.
        Vector2 share = (place / new Vector2(shape.Width, shape.Height)) + new Vector2(0.5f);
        Vector2 pixel = new Vector2(cell.Column * pictures.Width, cell.Row * pictures.Height)
            + new Vector2(0.5f)
            + (share * new Vector2(pictures.Width - 1, pictures.Height - 1));
        return pixel / new Vector2(picture.Width, picture.Height);
    }

    private static Vector2[] CreateOutline(CardShape shape)
    {
        float radius = MathF.Min(shape.CornerRadius, MathF.Min(shape.Width, shape.Height) / 2f);
        Vector2 middle = new((shape.Width / 2f) - radius, (shape.Height / 2f) - radius);
        Vector2[] corners = [middle, middle with { X = -middle.X }, -middle, middle with { Y = -middle.Y }];
        return
        [
            .. from corner in Enumerable.Range(0, corners.Length)
               from piece in Enumerable.Range(0, CornerPieces + 1)
               let angle = (corner + ((float)piece / CornerPieces)) * MathF.PI / 2f
               select corners[corner] + (new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * radius),
        ];
    }
}
