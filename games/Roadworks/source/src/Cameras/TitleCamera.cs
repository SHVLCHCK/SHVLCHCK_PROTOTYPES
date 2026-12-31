// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Cameras;

/// <summary>Shows a car that stands still, and slowly goes to one side of it and back to the other.</summary>
internal sealed class TitleCamera
{
    private readonly Camera camera = new() { View = CameraView.Perspective };
    private float previousSeconds;
    private float seconds;

    /// <summary>Lets time pass.</summary>
    public void Step(float stepSeconds)
    {
        previousSeconds = seconds;
        seconds += stepSeconds;
    }

    /// <summary>Gets the camera for drawing.</summary>
    /// <param name="settings">Where it is.</param>
    /// <param name="car">Where the car is.</param>
    /// <param name="forward">Which way the car points.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps.</param>
    public Camera GetCamera(TitleCameraSettings settings, Vector3 car, Vector3 forward, float blend)
    {
        float time = float.Lerp(previousSeconds, seconds, blend);
        float sway = settings.SwayDegrees * MathF.Sin(MathF.Tau * time / settings.SwaySeconds);
        float turn = float.DegreesToRadians(settings.Degrees + sway);

        Vector3 front = Vector3.Normalize(forward with { Y = 0f });
        Vector3 toRight = new(-front.Z, 0f, front.X);
        Vector3 toCamera = (front * MathF.Cos(turn)) + (toRight * MathF.Sin(turn));
        Vector3 eye = car + (toCamera * settings.Distance) + (Vector3.UnitY * settings.Height);

        // Seen from the camera, this is the direction to the left.
        Vector3 toLeft = new(-toCamera.Z, 0f, toCamera.X);
        Vector3 target = car + (toLeft * settings.LookBeside) + (Vector3.UnitY * settings.LookAbove);
        camera.FieldOfView = float.DegreesToRadians(settings.DegreesOfView);
        camera.LookFrom(eye, target);
        return camera;
    }
}
