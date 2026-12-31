// 261228_code
// 261228_documentation
using Shvlchck.PixelArt.Portraits;

namespace Shvlchck.Games.WellSpoken.Art.Places;

/// <summary>A place of the story, made of pictures that move against each other a little, and of things that are not always there.</summary>
/// <param name="Name">Its name in <c>scenery.json</c>.</param>
/// <param name="Layers">The pictures, from the back to the front.</param>
/// <param name="Things">What a place can have besides, such as a moon.</param>
internal sealed record DrawnPlace(string Name, IReadOnlyList<DrawnLayer> Layers, IReadOnlyList<DrawnThing> Things);

/// <summary>One picture of a place. It is repeated to the left and right, so its two sides fit together.</summary>
/// <param name="Name">The second part of its file name.</param>
/// <param name="Speed">How fast it moves when the view moves, from 0 for very far away to 1.</param>
/// <param name="IsInFront">True when it is in front of the people.</param>
/// <param name="Picture">The picture. Its middle column is in the middle of the stage.</param>
internal sealed record DrawnLayer(string Name, float Speed, bool IsInFront, PixelPicture Picture);

/// <summary>A thing at a fixed place on a layer.</summary>
/// <param name="Name">Its name, which no other thing of any place has.</param>
/// <param name="Layer">The number of the layer on which it is, from 0.</param>
/// <param name="X">Where the middle of its picture is, in pixels from the middle of the layer.</param>
/// <param name="Y">Where the lower edge of its picture is, in pixels from that of the layer.</param>
/// <param name="Frames">Its pictures. More than one follow each other all the time.</param>
/// <param name="SecondsPerFrame">How long each of them shows.</param>
internal sealed record DrawnThing(string Name, int Layer, int X, int Y, IReadOnlyList<PixelPicture> Frames, float SecondsPerFrame = 0.2f);
