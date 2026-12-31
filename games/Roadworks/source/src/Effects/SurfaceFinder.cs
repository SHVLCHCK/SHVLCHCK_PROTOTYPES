// 261227_code
// 261227_documentation
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Physics;

namespace Shvlchck.Games.Roadworks.Effects;

/// <summary>Finds what a wheel stands on. The physics knows only how the ground feels.</summary>
internal sealed class SurfaceFinder
{
    /// <summary>The physics gives back the same object that the track gave to it.</summary>
    private readonly Dictionary<SurfaceMaterial, RoadSurface> surfaces = new(ReferenceEqualityComparer.Instance);

    public SurfaceFinder(RoadsFile roads)
    {
        foreach (RoadSurface surface in roads.Surfaces.Values)
        {
            surfaces[surface.Material] = surface;
        }
    }

    /// <summary>Gives the ground from the file, or null for ground that is not in it, such as the test area's.</summary>
    public RoadSurface? Find(SurfaceMaterial material)
    {
        return surfaces.GetValueOrDefault(material);
    }

    /// <summary>Whether wheels raise dust there also when they do not slide.</summary>
    public bool IsLoose(SurfaceMaterial material)
    {
        return Find(material)?.DustColor is not null;
    }
}
