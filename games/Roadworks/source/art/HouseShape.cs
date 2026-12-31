// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Roadworks.Art;

/// <summary>Where a house stands.</summary>
/// <param name="Corners">Its corners counterclockwise, seen from above. X is to the right, and Y is to the near side.</param>
/// <param name="Bottom">Where its walls begin, below the ground.</param>
/// <param name="Ground">The highest ground beside it.</param>
/// <param name="Top">Where its walls end and its roof begins.</param>
/// <param name="Street">The closest place on the road. The door is on that side.</param>
internal sealed record HousePlace(IReadOnlyList<Vector2> Corners, float Bottom, float Ground, float Top, Vector2 Street);

/// <summary>Builds a house from its outline: walls, windows, a door and a roof.</summary>
/// <remarks>Everything is measured in the world, so a finished house needs no place of its own.</remarks>
internal static class HouseShape
{
    /// <summary>How far frames stick out of the wall.</summary>
    private const float FrameDepth = 0.09f;

    /// <summary>How much higher the lowest part of the wall is than the ground.</summary>
    private const float BaseHeight = 0.55f;

    /// <summary>How thick a roof is.</summary>
    private const float RoofThickness = 0.16f;

    /// <summary>Whether a roof covers the whole house. Otherwise the game has to draw a flat one.</summary>
    public static bool HasRoof(HousePlace place)
    {
        return HouseOutline.HasNoInwardCorner(place.Corners) || HouseOutline.FindRectangles(place.Corners).Count > 0;
    }

    public static ShapeBuilder Create(HousePlace place, HouseStyle style, RandomNumbers random)
    {
        ShapeBuilder shape = new();
        Color wall = random.Pick(style.Walls);
        Color roof = random.Pick(style.Roofs);
        Color door = random.Pick(style.Doors);
        bool isShop = style.Awnings is not null && random.NextBool(0.45f);
        int front = FindFront(place);

        for (int side = 0; side < place.Corners.Count; side++)
        {
            AddSide(shape, place, side, style, wall);
            AddOpenings(shape, place, side, style, door, hasDoor: side == front, isShop && side == front ? random.Pick(style.Awnings!) : null);
        }

        shape.Place = Matrix4x4.Identity;
        AddRoofs(shape, place, style, wall, roof, random);
        return shape;
    }

    /// <summary>The side whose middle is closest to the street.</summary>
    private static int FindFront(HousePlace place)
    {
        return Enumerable.Range(0, place.Corners.Count).MinBy(side =>
            Vector2.DistanceSquared((place.Corners[side] + GetNext(place, side)) / 2f, place.Street));
    }

    private static Vector2 GetNext(HousePlace place, int side)
    {
        return place.Corners[(side + 1) % place.Corners.Count];
    }

    private static Vector3 GetPoint(Vector2 flat, float height)
    {
        return new Vector3(flat.X, height, flat.Y);
    }

    private static void AddSide(ShapeBuilder shape, HousePlace place, int side, HouseStyle style, Color wall)
    {
        (Vector2 left, Vector2 right) = (place.Corners[side], GetNext(place, side));
        float baseTop = place.Ground + BaseHeight;
        shape.Place = Matrix4x4.Identity;
        shape.AddQuad(GetPoint(left, place.Bottom), GetPoint(right, place.Bottom), GetPoint(right, baseTop), GetPoint(left, baseTop), style.Base);
        shape.AddQuad(GetPoint(left, baseTop), GetPoint(right, baseTop), GetPoint(right, place.Top), GetPoint(left, place.Top), wall);
    }

    /// <summary>Puts 0,0,0 to the lower left corner of a side: X goes along the wall, Y goes up and Z goes away from it.</summary>
    private static Matrix4x4 GetWallPlace(Vector2 left, Vector2 right, float ground)
    {
        Vector2 along = Vector2.Normalize(right - left);
        return new Matrix4x4(
            along.X, 0f, along.Y, 0f,
            0f, 1f, 0f, 0f,
            -along.Y, 0f, along.X, 0f,
            left.X, ground, left.Y, 1f);
    }

    private static void AddOpenings(
        ShapeBuilder shape, HousePlace place, int side, HouseStyle style, Color door, bool hasDoor, Color? awning)
    {
        (Vector2 left, Vector2 right) = (place.Corners[side], GetNext(place, side));
        float length = Vector2.Distance(left, right);
        float height = place.Top - place.Ground;
        int floors = Math.Max((int)MathF.Round(height / style.FloorHeight), 1);
        int columns = (int)MathF.Floor((length - 0.8f) / style.WindowGap);
        float floorHeight = height / floors;
        shape.Place = GetWallPlace(left, right, place.Ground);

        if (style.Beams is Color beams)
        {
            AddBeams(shape, length, height, floors, columns, beams);
        }

        for (int floor = 0; floor < floors; floor++)
        {
            float middle = (floor * floorHeight) + (floorHeight * 0.56f);

            for (int column = 0; column < columns; column++)
            {
                float along = GetColumn(column, columns, length);

                if (floor == 0 && hasDoor && column == columns / 2)
                {
                    AddDoor(shape, along, style, door);
                }
                else if (floor == 0 && awning is Color awningColor)
                {
                    AddShopWindow(shape, along, style, awningColor);
                }
                else
                {
                    AddWindow(shape, along, middle, style, floor > 0 ? door : null);
                }
            }
        }
    }

    private static float GetColumn(int column, int columns, float length)
    {
        return length * (column + 0.5f) / columns;
    }

    private static void AddBeams(ShapeBuilder shape, float length, float height, int floors, int columns, Color color)
    {
        const float Thickness = 0.2f;

        for (int floor = 1; floor <= floors; floor++)
        {
            AddPanel(shape, new Vector2(length / 2f, (height * floor / floors) - (Thickness / 2f)), new Vector2(length, Thickness), 0.05f, color);
        }

        for (int post = 0; post <= columns; post++)
        {
            float along = Math.Clamp(length * post / Math.Max(columns, 1), Thickness / 2f, length - (Thickness / 2f));
            float low = height / floors;
            AddPanel(shape, new Vector2(along, (low + height) / 2f), new Vector2(Thickness, height - low), 0.05f, color);
        }
    }

    private static void AddWindow(ShapeBuilder shape, float along, float middle, HouseStyle style, Color? shutters)
    {
        Vector2 size = new(style.WindowWidth, style.WindowHeight);
        Vector2 place = new(along, middle);
        AddPanel(shape, place, size + new Vector2(0.26f), FrameDepth, style.Frames);
        AddPanel(shape, place, size, FrameDepth + 0.02f, style.Glass);
        AddPanel(shape, place, new Vector2(0.07f, size.Y), FrameDepth + 0.05f, style.Frames);
        AddPanel(shape, place - new Vector2(0f, (size.Y / 2f) + 0.16f), new Vector2(size.X + 0.4f, 0.12f), FrameDepth + 0.14f, style.Frames);

        if (shutters is Color color)
        {
            foreach (float side in new[] { -1f, 1f })
            {
                AddPanel(shape, place + new Vector2(side * size.X * 0.82f, 0f), new Vector2(size.X * 0.4f, size.Y + 0.1f), 0.07f, color);
            }
        }
    }

    private static void AddShopWindow(ShapeBuilder shape, float along, HouseStyle style, Color awning)
    {
        const int Stripes = 4;
        float width = style.WindowGap * 0.78f;
        AddPanel(shape, new Vector2(along, 1.35f), new Vector2(width, 2f), FrameDepth, style.Frames);
        AddPanel(shape, new Vector2(along, 1.42f), new Vector2(width - 0.3f, 1.6f), FrameDepth + 0.02f, style.Glass);

        for (int stripe = 0; stripe < Stripes; stripe++)
        {
            float left = along - (width / 2f) + (stripe * width / Stripes);
            float right = left + (width / Stripes);
            Color color = stripe % 2 == 0 ? awning : Color.Blend(Color.White, awning, 0.08f);
            Vector3[] bottom = [new(left, 2.3f, 1.1f), new(right, 2.3f, 1.1f), new(right, 2.85f, 0f), new(left, 2.85f, 0f)];
            shape.AddTube(bottom, [.. bottom.Select(corner => corner + new Vector3(0f, 0.06f, 0f))], color, hasEnds: true);
        }
    }

    private static void AddDoor(ShapeBuilder shape, float along, HouseStyle style, Color color)
    {
        AddPanel(shape, new Vector2(along, 1.2f), new Vector2(1.6f, 2.6f), FrameDepth, style.Frames);
        AddPanel(shape, new Vector2(along, 1.12f), new Vector2(1.2f, 2.3f), FrameDepth + 0.03f, color);
        AddPanel(shape, new Vector2(along, 1.85f), new Vector2(0.7f, 0.5f), FrameDepth + 0.06f, style.Glass);
        shape.AddBox(new Vector3(along, -0.2f, 0.4f), new Vector3(1.9f, 0.6f, 0.9f), style.Base);
    }

    /// <summary>Adds a flat box on the wall, without the back that nobody sees.</summary>
    private static void AddPanel(ShapeBuilder shape, Vector2 middle, Vector2 size, float depth, Color color)
    {
        (float left, float right) = (middle.X - (size.X / 2f), middle.X + (size.X / 2f));
        (float low, float high) = (middle.Y - (size.Y / 2f), middle.Y + (size.Y / 2f));
        Vector3[] back = [new(left, low, 0f), new(right, low, 0f), new(right, high, 0f), new(left, high, 0f)];
        Vector3[] front = [.. back.Select(corner => corner with { Z = depth })];
        shape.AddTube(back, front, color, hasEnds: false);
        shape.AddQuad(front[0], front[1], front[2], front[3], color);
    }

    private static void AddRoofs(ShapeBuilder shape, HousePlace place, HouseStyle style, Color wall, Color roof, RandomNumbers random)
    {
        IReadOnlyList<FlatRectangle> rectangles = HouseOutline.FindRectangles(place.Corners);

        foreach (FlatRectangle rectangle in rectangles)
        {
            AddGableRoof(shape, rectangle, place.Top, style, wall, roof);
        }

        if (rectangles.Count > 0)
        {
            AddChimney(shape, rectangles[0], place.Top, style, random);
        }
        else if (HouseOutline.HasNoInwardCorner(place.Corners))
        {
            AddPointedRoof(shape, place, style, roof);
        }
    }

    /// <summary>A roof with two slopes. Its ridge goes along the longer side.</summary>
    private static void AddGableRoof(ShapeBuilder shape, FlatRectangle rectangle, float top, HouseStyle style, Color wall, Color roof)
    {
        bool isAlongX = rectangle.Size.X >= rectangle.Size.Y;
        float halfLength = (isAlongX ? rectangle.Size.X : rectangle.Size.Y) / 2f;
        float halfWidth = (isAlongX ? rectangle.Size.Y : rectangle.Size.X) / 2f;
        float rise = GetRise(style, halfWidth);
        float reach = halfWidth + style.RoofOverhang;
        float eave = -rise * style.RoofOverhang / halfWidth;
        shape.Place = Matrix4x4.CreateRotationY(isAlongX ? 0f : MathF.PI / 2f)
            * Matrix4x4.CreateTranslation(GetPoint(rectangle.Middle, top));

        // The wall goes up to the ridge at both ends.
        shape.AddTube(
            [new(-halfLength, 0f, -halfWidth), new(-halfLength, rise, 0f), new(-halfLength, 0f, halfWidth)],
            [new(halfLength, 0f, -halfWidth), new(halfLength, rise, 0f), new(halfLength, 0f, halfWidth)],
            wall,
            hasEnds: true);
        float end = halfLength + style.RoofOverhang;

        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] bottom =
            [
                new(-side * end, eave, side * reach), new(side * end, eave, side * reach), new(side * end, rise, 0f), new(-side * end, rise, 0f),
            ];
            shape.AddTube(bottom, [.. bottom.Select(corner => corner + new Vector3(0f, RoofThickness, 0f))], roof, hasEnds: true);
        }

        shape.AddBox(new Vector3(0f, rise + RoofThickness, 0f), new Vector3(end * 2f, 0.14f, 0.34f), ThingShapes.Darken(roof, 0.2f));
        shape.Place = Matrix4x4.Identity;
    }

    private static float GetRise(HouseStyle style, float halfWidth)
    {
        return MathF.Min(halfWidth * style.RoofSteepness, style.MostRoofHeight);
    }

    private static void AddChimney(ShapeBuilder shape, FlatRectangle rectangle, float top, HouseStyle style, RandomNumbers random)
    {
        Vector2 share = new(random.NextFloat(-0.28f, 0.28f), random.NextFloat(-0.28f, 0.28f));
        Vector2 middle = rectangle.Middle + (rectangle.Size * share);
        float rise = GetRise(style, MathF.Min(rectangle.Size.X, rectangle.Size.Y) / 2f);
        shape.AddBox(GetPoint(middle, top + (rise / 2f) + 0.5f), new Vector3(0.9f, rise + 1.2f, 0.9f), style.Base);
        shape.AddBox(GetPoint(middle, top + rise + 1.1f), new Vector3(1.1f, 0.22f, 1.1f), style.Frames);
    }

    /// <summary>A roof whose sides all meet at one point.</summary>
    private static void AddPointedRoof(ShapeBuilder shape, HousePlace place, HouseStyle style, Color roof)
    {
        Vector2 middle = place.Corners.Aggregate(Vector2.Add) / place.Corners.Count;
        float radius = place.Corners.Max(corner => Vector2.Distance(corner, middle));
        float rise = GetRise(style, radius);
        float eave = place.Top - (rise * style.RoofOverhang / radius);
        Vector3 tip = GetPoint(middle, place.Top + rise);

        for (int side = 0; side < place.Corners.Count; side++)
        {
            Vector3 left = GetEave(place.Corners[side]);
            Vector3 right = GetEave(GetNext(place, side));
            shape.AddTriangle(left, right, tip, roof);
            shape.AddTriangle(right, left, GetPoint(middle, eave), ThingShapes.Darken(roof, 0.3f));
        }

        shape.AddBar(tip - new Vector3(0f, 0.5f, 0f), tip + new Vector3(0f, 1.6f, 0f), 0.09f, style.Frames);

        Vector3 GetEave(Vector2 corner)
        {
            Vector2 way = Vector2.Normalize(corner - middle);
            return GetPoint(corner + (way * style.RoofOverhang), eave);
        }
    }
}
