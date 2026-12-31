// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Cars;
using Shvlchck.Core;
using Shvlchck.Games.Roadworks.Art;
using Shvlchck.Games.Roadworks.Effects;
using Shvlchck.Games.Roadworks.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Roadworks.Drawing;

/// <summary>Draws a buggy with its wheels and its driver. All cars share the same meshes.</summary>
internal sealed class CarPicture : IDisposable
{
    /// <summary>How far the steering wheel leans away from the driver, in radians.</summary>
    private const float SteeringWheelTilt = -0.45f;

    /// <summary>Where the hands hold the steering wheel: this far to each side, as a share of its radius.</summary>
    private const float HandShare = 0.98f;

    /// <summary>How much of a driver's lean the head takes back, to keep the eyes level.</summary>
    private const float HeadLeveling = 0.6f;

    private readonly Texture white;
    private readonly BuggyFile look;
    private readonly Mesh paint;
    private readonly Mesh steeringWheel;
    private readonly Mesh wheel;
    private readonly DriverMeshes hero;
    private readonly DriverMeshes others;
    private readonly Vector3 hip;
    private readonly Vector3 steeringWheelPlace;

    public CarPicture(GraphicsDevice graphics, Texture white, BuggyFile look, CarSettings car)
    {
        this.white = white;
        this.look = look;
        WheelPlaces wheels = GetWheelPlaces(car);
        paint = graphics.CreateMesh(BuggyShape.CreatePaintedPart(look.Sizes, wheels).CreateMesh());
        steeringWheel = graphics.CreateMesh(BuggyShape.CreateSteeringWheel(look.Sizes, look.Colors).CreateMesh());
        wheel = graphics.CreateMesh(WheelShape.Create(car.Wheels.Radius, look.Wheels).CreateMesh());
        hero = new DriverMeshes(graphics, look, look.Hero, wheels);
        others = new DriverMeshes(graphics, look, look.Others, wheels);
        hip = BuggyShape.GetHip(look.Sizes);
        steeringWheelPlace = BuggyShape.GetSteeringWheelPlace(look.Sizes);
    }

    public void Dispose()
    {
        paint.Dispose();
        steeringWheel.Dispose();
        wheel.Dispose();
        hero.Dispose();
        others.Dispose();
    }

    /// <summary>Where the wheels are while the car stands still.</summary>
    public static WheelPlaces GetWheelPlaces(CarSettings car)
    {
        // A spring that swings this often is pressed together this far by the weight on it. The mass makes no difference.
        const float Gravity = 9.81f;
        float swing = MathF.Tau * car.Springs.SwingsPerSecond;
        float up = car.Wheels.SpringTop - car.Springs.Length + (Gravity / (swing * swing));
        return new WheelPlaces(car.Wheels.ToSide, car.Wheels.ToFront, car.Wheels.ToBack, up, car.Wheels.Radius);
    }

    /// <summary>Draws one car.</summary>
    /// <param name="frame">The picture.</param>
    /// <param name="car">The car.</param>
    /// <param name="motion">How its driver moves.</param>
    /// <param name="color">The color of its paint.</param>
    /// <param name="isHero">Whether the player's driver sits in it.</param>
    /// <param name="blend">How far the drawn moment is between the last two steps.</param>
    public void Draw(Frame frame, Car car, DriverMotion motion, Color color, bool isHero, float blend)
    {
        Pose body = new(
            Vector3.Lerp(car.PreviousPosition, car.Body.Position, blend), Quaternion.Slerp(car.PreviousRotation, car.Body.Rotation, blend));
        DriverMeshes meshes = isHero ? hero : others;
        Draw(frame, paint, body, color);
        Draw(frame, meshes.Seated, body, Color.White);

        for (int index = 0; index < car.Wheels.Count; index++)
        {
            Wheel drawnWheel = car.Wheels[index];
            Draw(frame, wheel, body.Add(drawnWheel.PlaceInCar, drawnWheel.RotationInCar), Color.White);
        }

        DrawDriver(frame, meshes, body, motion.GetPose(blend), color);
    }

    private void DrawDriver(Frame frame, DriverMeshes meshes, Pose body, DriverPose driver, Color color)
    {
        Quaternion tilt = Quaternion.CreateFromAxisAngle(Vector3.UnitX, SteeringWheelTilt);
        Pose column = body.Add(steeringWheelPlace, tilt);
        Pose wheelPose = column.Add(Vector3.Zero, GetTurn(-driver.Steering * look.Sizes.SteeringWheelDegrees));
        Pose hands = column.Add(Vector3.Zero, GetTurn(-driver.Steering * MathF.Min(look.Moves.ArmDegrees, look.Sizes.SteeringWheelDegrees)));
        Draw(frame, steeringWheel, wheelPose, Color.White);

        Pose upperBody = body.Add(hip, Quaternion.CreateFromAxisAngle(Vector3.UnitZ, driver.Lean));
        upperBody = upperBody with { Size = meshes.Size };
        Draw(frame, meshes.Body, upperBody, Color.White);
        DrawHead(frame, meshes, upperBody, driver, color);

        DrawArm(frame, meshes, upperBody, hands, side: -1f);
        DrawArm(frame, meshes, upperBody, hands, side: 1f);
    }

    private void DrawHead(Frame frame, DriverMeshes meshes, Pose upperBody, DriverPose driver, Color color)
    {
        Quaternion turn = Quaternion.CreateFromAxisAngle(Vector3.UnitZ, -driver.Lean * HeadLeveling)
            * Quaternion.CreateFromAxisAngle(Vector3.UnitY, -driver.Steering * 0.25f);
        Pose head = upperBody.Add(DriverShape.Neck, turn);
        Draw(frame, meshes.Head, head, Color.White);

        if (meshes.Helmet is not null)
        {
            Draw(frame, meshes.Helmet, head, color);
        }

        if (meshes.TailStart is not null && meshes.TailEnd is not null)
        {
            // The end follows the wind more than the start, so the ponytail bends.
            Pose start = head.Add(DriverShape.PonytailRoot, GetTailTurn(driver.TailAside * 0.6f, driver.TailUp * 0.6f));
            Vector3 middle = start.GetPlace(new Vector3(0f, 0f, DriverShape.PonytailHalf));
            Pose end = head with { Position = middle };
            Draw(frame, meshes.TailStart, start, Color.White);
            Draw(frame, meshes.TailEnd, end.Add(Vector3.Zero, GetTailTurn(driver.TailAside, driver.TailUp)), Color.White);
        }
    }

    /// <summary>Bends an arm so that its hand is on the steering wheel.</summary>
    private void DrawArm(Frame frame, DriverMeshes meshes, Pose upperBody, Pose hands, float side)
    {
        Vector3 hand = hands.GetPlace(new Vector3(side * look.Sizes.SteeringWheelRadius * HandShare, 0f, 0f));
        Vector3 shoulder = upperBody.GetPlace(DriverShape.GetShoulder(side));
        Vector3 outward = Vector3.Transform(new Vector3(side * 0.75f, -1f, 0.1f), upperBody.Rotation);
        Vector3 elbow = FindElbow(shoulder, hand, outward, DriverShape.ArmHalf * meshes.Size);
        Draw(frame, meshes.UpperArm, new Pose(shoulder, LookAlong(elbow - shoulder)) { Size = meshes.Size }, Color.White);
        Draw(frame, meshes.LowerArm, new Pose(elbow, LookAlong(hand - elbow)) { Size = meshes.Size }, Color.White);
    }

    /// <summary>Finds the elbow of an arm whose two halves have the same length.</summary>
    /// <param name="shoulder">Where the arm begins.</param>
    /// <param name="hand">Where it should end.</param>
    /// <param name="outward">About which way the elbow points.</param>
    /// <param name="half">The length of each half.</param>
    public static Vector3 FindElbow(Vector3 shoulder, Vector3 hand, Vector3 outward, float half)
    {
        Vector3 way = hand - shoulder;
        float length = way.Length();
        Vector3 along = way / length;
        Vector3 bend = Vector3.Normalize(outward - (along * Vector3.Dot(outward, along)));
        float height = MathF.Sqrt(MathF.Max((half * half) - (length * length / 4f), 0f));
        return shoulder + (way / 2f) + (bend * height);
    }

    private void Draw(Frame frame, Mesh mesh, Pose pose, Color tint)
    {
        frame.Draw(new MeshInstance(mesh, white)
        {
            Position = pose.Position,
            Rotation = pose.Rotation,
            Scale = new Vector3(pose.Size),
            Tint = tint,
        });
    }

    private static Quaternion GetTurn(float degrees)
    {
        return Quaternion.CreateFromAxisAngle(Vector3.UnitZ, float.DegreesToRadians(degrees));
    }

    /// <summary>Turns a ponytail that points to the back.</summary>
    private static Quaternion GetTailTurn(float aside, float up)
    {
        return Quaternion.CreateFromAxisAngle(Vector3.UnitY, -aside) * Quaternion.CreateFromAxisAngle(Vector3.UnitX, -up);
    }

    /// <summary>Turns something that points to the front so that it points along a way.</summary>
    private static Quaternion LookAlong(Vector3 way)
    {
        Vector3 direction = Vector3.Normalize(way);
        return Quaternion.CreateFromYawPitchRoll(
            MathF.Atan2(-direction.X, -direction.Z), MathF.Asin(Math.Clamp(direction.Y, -1f, 1f)), 0f);
    }

    /// <summary>Where a part is, how it is turned and how large it is.</summary>
    private readonly record struct Pose(Vector3 Position, Quaternion Rotation)
    {
        public float Size { get; init; } = 1f;

        /// <summary>The pose of something that is fixed to this one.</summary>
        public Pose Add(Vector3 place, Quaternion rotation)
        {
            return new Pose(GetPlace(place), Rotation * rotation) { Size = Size };
        }

        public Vector3 GetPlace(Vector3 place)
        {
            return Position + Vector3.Transform(place * Size, Rotation);
        }
    }

    /// <summary>The meshes that differ from driver to driver.</summary>
    private sealed class DriverMeshes : IDisposable
    {
        public DriverMeshes(GraphicsDevice graphics, BuggyFile look, DriverLook driver, WheelPlaces wheels)
        {
            Size = driver.Size;
            Seated = graphics.CreateMesh(CreateSeated(look, driver, wheels).CreateMesh());
            Body = graphics.CreateMesh(DriverShape.CreateBody(driver).CreateMesh());
            UpperArm = graphics.CreateMesh(DriverShape.CreateArm(driver, isLower: false).CreateMesh());
            LowerArm = graphics.CreateMesh(DriverShape.CreateArm(driver, isLower: true).CreateMesh());
            Head = graphics.CreateMesh((driver.HasHelmet ? DriverShape.CreateVisor(driver) : DriverShape.CreateHead(driver)).CreateMesh());

            if (driver.HasHelmet)
            {
                Helmet = graphics.CreateMesh(DriverShape.CreateHelmet().CreateMesh());
            }
            else
            {
                TailStart = graphics.CreateMesh(DriverShape.CreatePonytail(driver, isEnd: false).CreateMesh());
                TailEnd = graphics.CreateMesh(DriverShape.CreatePonytail(driver, isEnd: true).CreateMesh());
            }
        }

        public float Size { get; }

        /// <summary>What never moves in the car: everything that is not painted, the legs and the shovel.</summary>
        public Mesh Seated { get; }

        public Mesh Body { get; }

        public Mesh UpperArm { get; }

        public Mesh LowerArm { get; }

        /// <summary>The head, or what can be seen of it in a helmet.</summary>
        public Mesh Head { get; }

        /// <summary>The painted part of the helmet, or null.</summary>
        public Mesh? Helmet { get; }

        /// <summary>The two halves of the ponytail, or null.</summary>
        public Mesh? TailStart { get; }

        public Mesh? TailEnd { get; }

        public void Dispose()
        {
            Seated.Dispose();
            Body.Dispose();
            UpperArm.Dispose();
            LowerArm.Dispose();
            Head.Dispose();
            Helmet?.Dispose();
            TailStart?.Dispose();
            TailEnd?.Dispose();
        }

        private static ShapeBuilder CreateSeated(BuggyFile look, DriverLook driver, WheelPlaces wheels)
        {
            ShapeBuilder shape = BuggyShape.CreateOtherPart(look.Sizes, look.Colors, wheels);
            shape.AddShape(
                DriverShape.CreateLegs(driver).ToVertices(),
                Matrix4x4.CreateScale(driver.Size) * Matrix4x4.CreateTranslation(BuggyShape.GetHip(look.Sizes)));

            if (driver.HasShovel)
            {
                shape.AddShape(DriverShape.CreateShovel(driver).ToVertices(), BuggyShape.GetShovelPlace(look.Sizes));
            }

            return shape;
        }
    }
}
