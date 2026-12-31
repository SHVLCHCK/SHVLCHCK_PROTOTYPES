// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.CallASpade.Files;
using Shvlchck.Games.CallASpade.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Games.CallASpade.Drawing;

/// <summary>Makes the 3D shapes of the table: boards, the earth with its holes, the bottom of a hole and a piece of honey.</summary>
internal static class TableMeshes
{
    /// <summary>Into how many straight pieces a circle is cut. It must be a multiple of 8, so that some of them end at the corners of the square around it.</summary>
    private const int CirclePieces = 48;

    /// <summary>Makes the wood and the earth of the table. The holes are real, so the light and the eye reach into them.</summary>
    /// <param name="table">The sizes.</param>
    /// <param name="pictures">Where the pictures of the wood and the earth are.</param>
    /// <param name="layout">The places of the holes.</param>
    /// <param name="picture">The size of the picture with all parts.</param>
    public static MeshData CreateTable(TableFile table, TablePictures pictures, TableLayout layout, ScreenSize picture)
    {
        MeshBuilder builder = new();
        TableTexture texture = new(pictures, picture);
        float halfWidth = table.Holes.Spacing * Duel.HoleCount / 2f;
        float halfDepth = table.Holes.Spacing / 2f;
        AddBoards(builder, table.Wood, texture, halfWidth, halfDepth);
        AddFrame(builder, table.Wood, texture, halfWidth, halfDepth);

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            AddEarth(builder, layout.GetHoleCenter(hole), halfDepth, table.Holes.Radius, texture);
        }

        return builder.Build();
    }

    /// <summary>Makes the walls of all holes, with a ring for each number that is dug.</summary>
    public static MeshData CreateHoleWalls(TableFile table, IReadOnlyList<Color> colors, TableLayout layout)
    {
        MeshBuilder builder = new();

        for (int hole = 0; hole < Duel.HoleCount; hole++)
        {
            AddWall(builder, layout.GetHoleCenter(hole), table.Holes, colors);
        }

        return builder.Build();
    }

    /// <summary>Makes the bottom of a hole, which moves down as somebody digs.</summary>
    public static MeshData CreateHoleBottom(float radius, Color color)
    {
        MeshBuilder builder = new();
        builder.AddPiece(CreateCircle(radius, height: 0f), Vector3.UnitY, color);
        return builder.Build();
    }

    /// <summary>Makes a round piece of honey around the middle.</summary>
    public static MeshData CreateHoneyPiece(float radius, float thickness, Color color)
    {
        MeshBuilder builder = new();
        Vector3[] top = CreateCircle(radius, thickness / 2f);
        Vector3[] bottom = CreateCircle(radius, -thickness / 2f);
        builder.AddPiece(top, Vector3.UnitY, color);
        AddRing(builder, top, bottom, isSeenFromOutside: true, color);
        return builder.Build();
    }

    /// <summary>
    /// The boards go from left to right, and leave out the earth. Each row is made of several boards, which begin at another place in every
    /// row, as on a real table.
    /// </summary>
    private static void AddBoards(MeshBuilder builder, WoodShape wood, TableTexture texture, float halfWidth, float halfDepth)
    {
        const float shiftOfRow = 0.37f;
        int rowCount = (int)MathF.Ceiling((wood.Front - wood.Back) / wood.BoardWidth);

        for (int row = 0; row < rowCount; row++)
        {
            float back = wood.Back + (row * wood.BoardWidth);
            float length = texture.BoardLength;
            float left = (-wood.Width / 2f) - (row * shiftOfRow % 1f * length);

            for (int number = 0; left < wood.Width / 2f; number++)
            {
                AddBoard(builder, new Board(left, back, length, wood.BoardWidth, (row * 3) + number), texture, halfWidth, halfDepth);
                left += length;
            }
        }
    }

    private static void AddBoard(MeshBuilder builder, in Board board, TableTexture texture, float halfWidth, float halfDepth)
    {
        Board placed = board;
        float right = board.Left + board.Length;
        float front = board.Back + board.Width;
        Add(board.Left, right, board.Back, MathF.Min(front, -halfDepth));
        Add(board.Left, right, MathF.Max(board.Back, halfDepth), front);
        float besideBack = MathF.Max(board.Back, -halfDepth);
        float besideFront = MathF.Min(front, halfDepth);
        Add(board.Left, MathF.Min(right, -halfWidth), besideBack, besideFront);
        Add(MathF.Max(board.Left, halfWidth), right, besideBack, besideFront);

        void Add(float from, float to, float farEdge, float nearEdge)
        {
            builder.AddFloor(from, to, farEdge, nearEdge, 0f, Color.White, place => texture.FindOnBoard(place, placed));
        }
    }

    private static void AddFrame(MeshBuilder builder, WoodShape wood, TableTexture texture, float halfWidth, float halfDepth)
    {
        float width = wood.FrameWidth;
        float height = wood.FrameHeight;
        Func<Vector3, Vector2> alongX = place => texture.FindOnFrame(place.X + halfWidth + width, MathF.Abs(place.Z) - halfDepth);
        Func<Vector3, Vector2> alongZ = place => texture.FindOnFrame(place.Z + halfDepth, MathF.Abs(place.X) - halfWidth);
        builder.AddBlock(-halfWidth - width, halfWidth + width, -halfDepth - width, -halfDepth, height, Color.White, alongX);
        builder.AddBlock(-halfWidth - width, halfWidth + width, halfDepth, halfDepth + width, height, Color.White, alongX);
        builder.AddBlock(-halfWidth - width, -halfWidth, -halfDepth, halfDepth, height, Color.White, alongZ);
        builder.AddBlock(halfWidth, halfWidth + width, -halfDepth, halfDepth, height, Color.White, alongZ);
    }

    /// <summary>Adds a square of earth with a round hole in it.</summary>
    private static void AddEarth(MeshBuilder builder, Vector3 center, float halfSize, float radius, TableTexture texture)
    {
        Vector3[] edge = CreateCircle(radius, height: 0f);

        for (int index = 0; index < CirclePieces; index++)
        {
            Vector3 first = edge[index];
            Vector3 second = edge[(index + 1) % CirclePieces];
            builder.AddPiece(
                [center + first, center + second, center + PushToSquare(second, halfSize), center + PushToSquare(first, halfSize)],
                Vector3.UnitY,
                Color.White,
                place => texture.FindOnEarth(place - center, halfSize));
        }
    }

    /// <summary>Adds the wall of a hole, with a ring for each number that is dug.</summary>
    private static void AddWall(MeshBuilder builder, Vector3 center, HoleRow holes, IReadOnlyList<Color> colors)
    {
        for (int depth = 0; depth < holes.DeepestSeen; depth++)
        {
            Vector3[] top = CreateCircle(holes.Radius, -depth * holes.DepthOfOne);
            Vector3[] bottom = CreateCircle(holes.Radius, -(depth + 1) * holes.DepthOfOne);
            AddRing(
                builder,
                [.. top.Select(place => center + place)],
                [.. bottom.Select(place => center + place)],
                isSeenFromOutside: false,
                colors[depth % colors.Count]);
        }
    }

    private static void AddRing(MeshBuilder builder, Vector3[] top, Vector3[] bottom, bool isSeenFromOutside, Color color)
    {
        Vector3 center = top.Aggregate(Vector3.Zero, (sum, place) => sum + place) / top.Length;

        for (int index = 0; index < top.Length; index++)
        {
            int next = (index + 1) % top.Length;
            Vector3 outward = Vector3.Normalize(((top[index] + top[next]) / 2f) - center);
            builder.AddPiece([top[index], top[next], bottom[next], bottom[index]], isSeenFromOutside ? outward : -outward, color);
        }
    }

    private static Vector3[] CreateCircle(float radius, float height)
    {
        return
        [
            .. Enumerable.Range(0, CirclePieces).Select(index =>
            {
                (float sine, float cosine) = MathF.SinCos(index * MathF.Tau / CirclePieces);
                return new Vector3(cosine * radius, height, sine * radius);
            }),
        ];
    }

    private static Vector3 PushToSquare(Vector3 place, float halfSize)
    {
        return place * (halfSize / MathF.Max(MathF.Abs(place.X), MathF.Abs(place.Z)));
    }
}
