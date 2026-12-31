// 261227_code
// 261227_documentation
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.TurnedEarth.Drawing;

/// <summary>
/// Which ground and which walls a side knows. The edges of grounds and walls come from it, so they give nothing away about a tile that
/// the side has never seen.
/// </summary>
/// <param name="look">Which picture each kind of ground has.</param>
/// <param name="usualGround">The kind of ground that lies everywhere in this place and needs no picture of its own.</param>
internal sealed class SeenGrounds(IReadOnlyDictionary<string, GroundLook> look, string usualGround) : IGroundTiles
{
    /// <summary>What the side knows. Set it before each picture.</summary>
    public SideView? View { get; set; }

    public int Columns => GetView().Columns;

    public int Rows => GetView().Rows;

    public string? GetGround(int column, int row)
    {
        return GetView().GetTile(new GridPlace(column, row)).Ground is GroundKind ground && ground.Key != usualGround
            ? look[ground.Key].Laid
            : null;
    }

    /// <summary>Says whether the side knows a wall there. Outside of the map the tile at its edge goes on.</summary>
    public bool IsWall(int column, int row)
    {
        SideView view = GetView();
        GridPlace nearest = new(Math.Clamp(column, 0, view.Columns - 1), Math.Clamp(row, 0, view.Rows - 1));
        return view.GetTile(nearest).Ground is GroundKind ground && look[ground.Key].IsWall == true;
    }

    private SideView GetView()
    {
        return View ?? throw new InvalidOperationException("There is no view yet.");
    }
}

/// <summary>Where the ditches are that a side knows. They lie on top of every ground, and two beside each other are one long ditch.</summary>
internal sealed class SeenDitches : IGroundTiles
{
    /// <summary>The name of the picture.</summary>
    public const string Name = "ditch";

    /// <summary>What the side knows. Set it before each picture.</summary>
    public SideView? View { get; set; }

    public int Columns => GetView().Columns;

    public int Rows => GetView().Rows;

    public string? GetGround(int column, int row)
    {
        return GetView().GetTile(new GridPlace(column, row)).Earth == Earth.Ditch ? Name : null;
    }

    /// <summary>A ditch ends at a wall, so there are none here.</summary>
    public bool IsWall(int column, int row)
    {
        return false;
    }

    private SideView GetView()
    {
        return View ?? throw new InvalidOperationException("There is no view yet.");
    }
}
