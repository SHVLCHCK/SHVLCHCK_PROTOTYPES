// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Animation;
using Shvlchck.Games.TurnedEarth.Commanding;
using Shvlchck.Games.TurnedEarth.Drawing;
using Shvlchck.Games.TurnedEarth.Files;
using Shvlchck.Games.TurnedEarth.Rules;
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Animating;

/// <summary>
/// What everybody does in the picture: they walk, strike, are hit and go home. The rules have long decided everything, so this only shows
/// it, and the next command ends all of it at once.
/// </summary>
/// <remarks>
/// It knows only what a <see cref="DoneCommand"/> and a <see cref="SideView"/> say, and so nothing about whoever is in the dark. A blow
/// that nobody sees coming shows only whoever it strikes.
/// </remarks>
internal sealed class FigureActs
{
    /// <summary>Movements are played in steps of this length, however long a step of the game is or how fast the player watches.</summary>
    private const int StepsPerSecond = 60;

    /// <summary>So near, in tiles between the middles, somebody is run over by the badger.</summary>
    private const float TouchDistance = 1.7f;

    private readonly FigurePlaces places;
    private readonly FigureSheets sheets;
    private readonly FigureLook look;
    private readonly Figure[] figures;
    private readonly List<Effect> flying = [];
    private readonly List<Effect> touching = [];
    private readonly List<Effect> atTheEnd = [];
    private readonly List<ActMoment> happened = [];
    private readonly float[] distances;
    private double waitingSteps;

    /// <summary>Who digs, and which tiles, until the earth leaves the shovel.</summary>
    private Digging? digging;

    /// <param name="battle">The battle.</param>
    /// <param name="places">Where everybody is. From now on, whoever is pushed goes only when the blow has landed.</param>
    /// <param name="sheets">The movements.</param>
    /// <param name="look">How fast everything is.</param>
    public FigureActs(Battle battle, FigurePlaces places, FigureSheets sheets, FigureLook look)
    {
        this.places = places;
        this.sheets = sheets;
        this.look = look;
        places.DoPushesWait = true;
        distances = new float[battle.PieceCount];
        figures = [.. Enumerable.Range(0, battle.PieceCount).Select(piece => CreateFigure(battle, piece))];
    }

    /// <summary>For how long this has been going on, for everything that moves without end, such as water.</summary>
    public float Seconds { get; private set; }

    /// <summary>True while somebody does something other than standing.</summary>
    public bool IsAnybodyActing => flying.Count > 0 || touching.Count > 0 || atTheEnd.Count > 0 || Array.Exists(figures, static figure => figure.IsActing);

    /// <summary>True while something follows that has to wait for another movement, such as the badger that climbs out after a blow.</summary>
    public bool IsAnythingWaiting => atTheEnd.Count > 0;

    /// <summary>What flies through the air now.</summary>
    public IReadOnlyList<Effect> Flying => flying;

    /// <summary>What has happened in the picture in the last step. A movement that was skipped says nothing.</summary>
    public IReadOnlyList<ActMoment> Happened => happened;

    /// <summary>Plays one step. <see cref="FigurePlaces.Step"/> comes before it.</summary>
    /// <param name="view">What the watching side knows after the commands.</param>
    /// <param name="done">The commands of this step.</param>
    /// <param name="seconds">How much time passes for the movements. It is infinite when the player skips them.</param>
    public void Step(SideView view, IReadOnlyList<DoneCommand> done, float seconds)
    {
        happened.Clear();

        if (done.Count > 0 || !float.IsFinite(seconds))
        {
            Finish();
        }

        if (!float.IsFinite(seconds))
        {
            Settle(view);
            return;
        }

        foreach (DoneCommand command in done)
        {
            Follow(command);
        }

        Seconds += seconds;

        for (int piece = 0; piece < figures.Length; piece++)
        {
            distances[piece] += places.GetDistance(piece);
        }

        // Sixty times a sixtieth is a little less than one.
        const double Almost = 1e-4;
        waitingSteps += seconds * StepsPerSecond;

        for (; waitingSteps >= 1d - Almost; waitingSteps--)
        {
            PlayStep(view);
        }
    }

    /// <summary>Ends all movements at once. Whoever was on their way out is gone.</summary>
    public void Finish()
    {
        flying.Clear();
        touching.Clear();
        atTheEnd.Clear();
        digging = null;

        foreach (Figure figure in figures)
        {
            figure.Finish();
        }
    }

    /// <summary>Says which picture of somebody shows.</summary>
    public FigurePose GetPose(int piece)
    {
        Figure figure = figures[piece];
        float gone = figure.Playing is { Movement: MovementNames.Leave } ? GetShare(figure.Player) : 0f;
        Vector2 home = figure.GoesHome ? GetStep(figure.Side) * (look.TilesHome * gone) : Vector2.Zero;

        // They fade only in the second half, so that everybody sees first what happens to them.
        const float FadesFrom = 0.5f;
        float opacity = 1f - (Math.Max(0f, gone - FadesFrom) / (1f - FadesFrom));
        return new FigurePose(figure.Player.Cell, figure.Player.Animation.Name, home, opacity);
    }

    /// <summary>Says whether somebody still does something, or is about to.</summary>
    public bool IsActing(int piece)
    {
        return figures[piece].IsActing;
    }

    /// <summary>Gives how many hearts somebody has lost to blows that have not landed yet in the picture.</summary>
    public int GetHeartsStillThere(int piece)
    {
        return figures[piece].HeartsStillThere;
    }

    /// <summary>
    /// Gives somebody who is not in the <see cref="SideView"/> any more but still has to be seen: they go home, or dig themselves in.
    /// Everybody else gives null.
    /// </summary>
    public SeenPiece? FindWhoeverGoes(int piece)
    {
        return figures[piece].IsAwaited || figures[piece].IsLeavingTheMap ? figures[piece].Seen : null;
    }

    /// <summary>Says whether somebody is about to throw earth on a tile, and it is not in the air yet.</summary>
    public bool IsEarthAwaited(GridPlace tile)
    {
        return digging is Digging earth && earth.Onto == tile;
    }

    private static Vector2 GetStep(GridDirection direction)
    {
        GridPlace step = default(GridPlace).Next(direction);
        return new Vector2(step.Column, step.Row);
    }

    private static float GetShare(AnimationPlayer player)
    {
        return player.HasEnded ? 1f : player.Frame / (float)player.Animation.FrameCount;
    }

    private static GridDirection FindDirection(Vector2 from, Vector2 to)
    {
        Vector2 way = to - from;
        return MathF.Abs(way.X) >= MathF.Abs(way.Y)
            ? way.X >= 0f ? GridDirection.Right : GridDirection.Left
            : way.Y >= 0f ? GridDirection.Up : GridDirection.Down;
    }

    private static GridDirection TurnAround(GridDirection direction)
    {
        return direction switch
        {
            GridDirection.Right => GridDirection.Left,
            GridDirection.Left => GridDirection.Right,
            GridDirection.Up => GridDirection.Down,
            _ => GridDirection.Up,
        };
    }

    private static Vector2 GetMiddle(GridArea area)
    {
        return new Vector2(area.Place.Column, area.Place.Row) + new Vector2(area.Size / 2f);
    }

    private Figure CreateFigure(Battle battle, int piece)
    {
        // The villagers come from the left in most battles, so both sides look at each other.
        Side side = battle.GetSide(piece);
        GridDirection looksTo = side == Side.Villagers ? GridDirection.Right : GridDirection.Left;
        return new Figure(sheets.Get(battle.GetKind(piece)), side, looksTo, battle.GetKind(piece).Size);
    }

    private void Follow(DoneCommand done)
    {
        switch (done.Command.Kind)
        {
            case CommandKind.Strike:
                FollowStrike(done);
                break;

            case CommandKind.Dig or CommandKind.Feed or CommandKind.Whistle:
                FollowSpecial(done);
                break;

            case CommandKind.DigIn when done.Actor is SeenPiece badger:
                figures[done.Command.Piece].Begin(new Act(MovementNames.DigIn, null, null), badger);
                break;

            case CommandKind.CarryOut:
                FollowBadger(done);
                break;
        }

        FollowEndOfTurn(done);
    }

    private void FollowStrike(DoneCommand done)
    {
        if (done.Blow is not BlowResult blow)
        {
            return;
        }

        bool isMissed = blow.StoppedBy != ChargeStop.Nothing;
        Effect effect = new(done.Command.Target, done.Target)
        {
            IsOut = blow.IsOut,
            Hearts = blow.Hearts,
            IsFelt = !blow.IsShruggedOff,
            IsBlowSeen = done.Actor is not null,
            Striker = done.Command.Piece,
            From = done.Actor is SeenPiece actor ? GetMiddle(actor.Area) : null,
            Thrown = done.Actor is SeenPiece thrower ? sheets.FindThrown(thrower.Kind) : null,
        };

        if (effect.Thrown is null && done.Way.Count > 0)
        {
            // Whoever charges strikes from the place where they end up.
            effect = effect with { From = new Vector2(done.Way[^1].Column, done.Way[^1].Row) + new Vector2((done.Actor?.Kind.Size ?? 1) / 2f) };
        }

        AwaitBlow(effect);

        if (done.Actor is not SeenPiece striker || (done.Way.Count > 0 && done.IsHidden(done.Way.Count - 1)))
        {
            Apply(effect);
            return;
        }

        GridDirection? side = done.Target is SeenPiece target && effect.From is Vector2 from ? FindDirection(from, GetMiddle(target.Area)) : null;
        figures[done.Command.Piece].Begin(
            new Act(isMissed ? MovementNames.Hit : MovementNames.Strike, side, isMissed ? null : effect) { IsAfterCharge = done.Way.Count > 0 }, striker);
    }

    private void FollowSpecial(DoneCommand done)
    {
        if (done.Actor is not SeenPiece actor)
        {
            return;
        }

        GridPlace place = done.Target?.State.Place ?? done.Command.Place;
        bool hasGoal = done.Command.Kind != CommandKind.Whistle && place != actor.State.Place;
        GridDirection? side = hasGoal ? FindDirection(GetMiddle(actor.Area), GetMiddle(new GridArea(place, 1))) : null;
        figures[done.Command.Piece].Begin(new Act(MovementNames.Special, side, null), actor);

        if (done.Command.Kind == CommandKind.Dig)
        {
            digging = new Digging(done.Command.Piece, done.Command.Place, done.Command.Onto);
        }
    }

    private void FollowBadger(DoneCommand done)
    {
        if (done.Actor is not SeenPiece badger || done.Deed is not BadgerDeed deed)
        {
            return;
        }

        Vector2 from = GetMiddle(deed.EndsAt);
        bool isBurst = deed.Announced.Deed == AnnouncedDeed.Burst;

        foreach (DoneHit hit in done.Hits)
        {
            Effect effect = new(hit.Hit.Piece, hit.Who)
            {
                IsOut = hit.Hit.IsOut, Hearts = hit.Hit.Hearts, IsFelt = true, From = isBurst ? from : null, Striker = done.Command.Piece,
            };
            AwaitBlow(effect);

            if (isBurst)
            {
                Apply(effect);
            }
            else
            {
                touching.Add(effect);
            }
        }

        if (isBurst)
        {
            figures[done.Command.Piece].Begin(new Act(MovementNames.BurstUp, null, null), badger);
        }
        else
        {
            figures[done.Command.Piece].IsRunningIntoDitch = deed.IsStuck;
        }
    }

    private void FollowEndOfTurn(DoneCommand done)
    {
        foreach ((SeenPiece who, int hearts) in done.EndOfTurn.InCloud)
        {
            Effect effect = new(who.Number, who) { IsOut = hearts >= who.State.Hearts, Hearts = hearts, IsFelt = true };
            AwaitBlow(effect);
            atTheEnd.Add(effect);
        }

        if (done.EndOfTurn.WhoClimbsOut is SeenPiece badger)
        {
            figures[badger.Number].IsStillStuck = true;
            atTheEnd.Add(new Effect(badger.Number, badger) { IsClimbingOut = true });
        }
    }

    /// <summary>
    /// The hearts go only when the blow lands. Whoever is out is not in the battle any more, but must be seen until then.
    /// </summary>
    private void AwaitBlow(Effect effect)
    {
        figures[effect.Piece].HeartsStillThere += effect.Hearts;

        if (effect.IsOut && effect.Who is SeenPiece who)
        {
            figures[effect.Piece].Await(who);
        }
    }

    private void PlayStep(SideView view)
    {
        for (int piece = 0; piece < figures.Length; piece++)
        {
            PlayStepOf(view, piece);
        }

        for (int index = touching.Count - 1; index >= 0; index--)
        {
            Effect effect = touching[index];

            if (!places.IsGoing(effect.Striker)
                || Vector2.Distance(GetMiddleNow(effect.Striker), GetMiddleNow(effect.Piece)) <= TouchDistance)
            {
                touching.RemoveAt(index);
                Apply(effect with { From = GetMiddleNow(effect.Striker) });
            }
        }

        for (int index = flying.Count - 1; index >= 0; index--)
        {
            Effect effect = flying[index] with { Flown = flying[index].Flown + (look.ThrownTilesPerSecond / StepsPerSecond) };
            flying[index] = effect;

            if (effect.Flown >= effect.Distance)
            {
                flying.RemoveAt(index);
                Apply(effect);
            }
        }

        if (atTheEnd.Count > 0 && flying.Count == 0 && touching.Count == 0 && !places.IsAnybodyGoing
            && !Array.Exists(figures, static figure => figure.IsActing))
        {
            foreach (Effect effect in atTheEnd)
            {
                Apply(effect);
            }

            atTheEnd.Clear();
        }
    }

    private void PlayStepOf(SideView view, int piece)
    {
        Figure figure = figures[piece];
        float distance = distances[piece];
        distances[piece] = 0f;

        if (figure.Next is Act next && !places.IsGoing(piece))
        {
            StartNext(piece, next);
        }

        if (figure.IsRunningIntoDitch && !places.IsGoing(piece))
        {
            figure.IsRunningIntoDitch = false;
            AddMoment(ActMomentKind.GotStuck, piece);
        }

        if (figure.Playing is null)
        {
            ShowWhatGoesOn(view, piece);
        }

        figure.Player.Step(distance);

        if (figure.Playing is Act playing)
        {
            if (playing.Effect is Effect effect && figure.Player.Moments.Contains(MovementNames.HitMoment))
            {
                Land(effect);
            }

            FollowDigging(piece, figure.Player);

            if (figure.Player.HasEnded || figure.HasGoneOn)
            {
                figure.End();
                ShowWhatGoesOn(view, piece);
            }
        }
    }

    private void StartNext(int piece, Act act)
    {
        figures[piece].StartNext(act);

        ActMomentKind? kind = act.Movement switch
        {
            MovementNames.BurstUp => ActMomentKind.BurstUp,
            MovementNames.DigIn => ActMomentKind.DigsIn,
            MovementNames.ClimbOut => ActMomentKind.ClimbsOut,
            _ => null,
        };

        if (kind is ActMomentKind begins)
        {
            AddMoment(begins, piece);
        }
    }

    private void AddMoment(ActMomentKind kind, int piece)
    {
        int size = figures[piece].Size;
        Vector2 feet = places.GetPlace(piece, blend: 1f) + new Vector2(size / 2f, size > 1 ? look.LargeFeetHeight : look.FeetHeight);
        happened.Add(new ActMoment(kind, feet) { Piece = piece });
    }

    /// <summary>Says when the shovel enters the ground, and when the earth leaves it.</summary>
    private void FollowDigging(int piece, AnimationPlayer player)
    {
        if (digging is not Digging earth || earth.Piece != piece)
        {
            return;
        }

        Vector2 dug = GetMiddle(new GridArea(earth.Dug, 1));

        if (player.Moments.Contains(MovementNames.SpecialMoment))
        {
            happened.Add(new ActMoment(ActMomentKind.EarthLoosened, dug) { Piece = piece });
        }

        if (player.Moments.Contains(MovementNames.ThrowMoment))
        {
            happened.Add(new ActMoment(ActMomentKind.EarthThrown, dug) { OtherPlace = GetMiddle(new GridArea(earth.Onto, 1)), Piece = piece });
            digging = null;
        }
        else if (player.HasEnded)
        {
            digging = null;
        }
    }

    /// <summary>Lets somebody walk or stand as they are now.</summary>
    private void ShowWhatGoesOn(SideView view, int piece)
    {
        Figure figure = figures[piece];

        if (places.IsGoing(piece) && places.GetHeading(piece) is Vector2 heading && heading != Vector2.Zero)
        {
            bool isCharging = figure.Has(MovementNames.Charge) && (figure.Next is { IsAfterCharge: true } || !figure.Has(MovementNames.Walk));
            figure.Show(isCharging ? MovementNames.Charge : MovementNames.Walk, FindDirection(Vector2.Zero, heading));
            return;
        }

        PieceState state = view.FindPiece(piece)?.State ?? default;
        bool isAiming = figure.Size > 1 && view.Announced.Deed == AnnouncedDeed.Charge;
        string movement = (state.IsStuck || figure.IsStillStuck) && figure.Has(MovementNames.Stuck) ? MovementNames.Stuck
            : isAiming && figure.Has(MovementNames.Aim) ? MovementNames.Aim
            : state.IsDazed && figure.Has(MovementNames.Dazed) ? MovementNames.Dazed
            : MovementNames.Stand;
        figure.Show(movement, isAiming ? view.Announced.Direction : figure.Side);
    }

    /// <summary>Lets everybody stand as they are, after everything was skipped.</summary>
    private void Settle(SideView view)
    {
        for (int piece = 0; piece < figures.Length; piece++)
        {
            ShowWhatGoesOn(view, piece);
        }
    }

    /// <summary>The blow has been struck. Something that is thrown has to fly first.</summary>
    private void Land(Effect effect)
    {
        if (effect.Thrown is null || effect.From is not Vector2 from || effect.Who is not SeenPiece who)
        {
            Apply(effect);
            return;
        }

        flying.Add(effect with { To = GetMiddle(who.Area), Distance = Vector2.Distance(from, GetMiddle(who.Area)) });
    }

    private void Apply(Effect effect)
    {
        places.LetGo(effect.Piece);
        figures[effect.Piece].HeartsStillThere -= effect.Hearts;

        if (effect is { IsBlowSeen: true, Who: SeenPiece struck, From: Vector2 blowFrom })
        {
            happened.Add(new ActMoment(ActMomentKind.Struck, GetMiddle(struck.Area)) { OtherPlace = blowFrom, Piece = effect.Striker, Struck = effect.Piece });
        }

        // Nobody may learn anything about somebody in the dark.
        if (effect.Who is not SeenPiece who || !effect.IsFelt && !effect.IsClimbingOut)
        {
            return;
        }

        Figure figure = figures[effect.Piece];

        if (effect.IsClimbingOut)
        {
            figure.IsStillStuck = false;
            figure.Begin(new Act(MovementNames.ClimbOut, null, null), who);
            return;
        }

        GridDirection? toStriker = effect.From is Vector2 from ? FindDirection(GetMiddle(who.Area), from) : null;
        bool goesHome = effect.IsOut && figure.GoesHome;
        GridDirection? side = goesHome && toStriker is GridDirection striker ? TurnAround(striker) : toStriker;

        // The badger can only be hit while it is stuck, and then it cannot turn.
        figure.Begin(new Act(effect.IsOut ? MovementNames.Leave : MovementNames.Hit, figure.Size > 1 ? null : side, null), who);
        StartNext(effect.Piece, figure.Next!);
    }

    private Vector2 GetMiddleNow(int piece)
    {
        return places.GetPlace(piece, blend: 1f) + new Vector2(figures[piece].Size / 2f);
    }

    /// <summary>What a blow does to somebody in the picture.</summary>
    /// <param name="Piece">Whom.</param>
    /// <param name="Who">The same, as the watching side sees them, or null when it does not.</param>
    internal readonly record struct Effect(int Piece, SeenPiece? Who)
    {
        public bool IsOut { get; init; }

        /// <summary>How many hearts it takes.</summary>
        public int Hearts { get; init; }

        /// <summary>False when the thick skin of the badger shrugs it off.</summary>
        public bool IsFelt { get; init; }

        /// <summary>True for a blow of somebody whom the watching side sees.</summary>
        public bool IsBlowSeen { get; init; }

        public bool IsClimbingOut { get; init; }

        /// <summary>Where it comes from, in tiles, or null when nobody can tell.</summary>
        public Vector2? From { get; init; }

        public Vector2 To { get; init; }

        /// <summary>The file of what flies, or null.</summary>
        public string? Thrown { get; init; }

        /// <summary>Who strikes them or runs into them.</summary>
        public int Striker { get; init; }

        public float Flown { get; init; }

        public float Distance { get; init; }

        /// <summary>Gives the place of something that flies.</summary>
        public Vector2 GetPlace()
        {
            return Vector2.Lerp(From ?? To, To, Distance > 0f ? Math.Min(1f, Flown / Distance) : 1f);
        }

        /// <summary>Gives the side to which something flies.</summary>
        public GridDirection GetSide()
        {
            return FindDirection(From ?? To, To);
        }
    }

    /// <summary>Somebody digs, and has not thrown the earth yet.</summary>
    /// <param name="Piece">Who digs.</param>
    /// <param name="Dug">The tile that is dug up.</param>
    /// <param name="Onto">The tile that gets the earth.</param>
    private readonly record struct Digging(int Piece, GridPlace Dug, GridPlace Onto);

    /// <summary>A movement that is played once.</summary>
    /// <param name="Movement">Which one.</param>
    /// <param name="Side">Where they turn for it, or null when they do not turn.</param>
    /// <param name="Effect">What happens at its moment, or null.</param>
    private sealed record Act(string Movement, GridDirection? Side, Effect? Effect)
    {
        /// <summary>True when the way before it is a charge and no walk.</summary>
        public bool IsAfterCharge { get; init; }
    }

    private sealed class Figure
    {
        private readonly AnimationSheet sheet;
        private readonly bool isVillager;

        public Figure(AnimationSheet sheet, Side side, GridDirection looksTo, int size)
        {
            this.sheet = sheet;
            isVillager = side == Rules.Side.Villagers;
            Side = looksTo;
            Size = size;
            Player = new AnimationPlayer(sheet, MovementNames.Get(MovementNames.Stand, looksTo), StepsPerSecond);
        }

        public AnimationPlayer Player { get; }

        public int Size { get; }

        public GridDirection Side { get; private set; }

        /// <summary>What they do as soon as they are at the end of their way.</summary>
        public Act? Next { get; private set; }

        public Act? Playing { get; private set; }

        /// <summary>Who they are, as the watching side saw them before.</summary>
        public SeenPiece? Seen { get; private set; }

        /// <summary>True from the command that takes them out until the blow lands.</summary>
        public bool IsAwaited { get; private set; }

        public bool IsStillStuck { get; set; }

        /// <summary>True for the badger during a charge that ends in a ditch.</summary>
        public bool IsRunningIntoDitch { get; set; }

        /// <summary>The hearts that blows take which have not landed yet.</summary>
        public int HeartsStillThere { get; set; }

        public bool IsActing => Next is not null || Playing is not null;

        /// <summary>True while they do the last thing before they are gone. Everybody else who is not in the view is in the dark.</summary>
        public bool IsLeavingTheMap => (Playing ?? Next) is { Movement: MovementNames.Leave or MovementNames.DigIn };

        /// <summary>Villagers who are out go home. Raiders fall over and are gone.</summary>
        public bool GoesHome => isVillager;

        /// <summary>True when the movement has gone on to another one, such as a rat that rests after its bite.</summary>
        public bool HasGoneOn => Playing is Act playing && !Player.Animation.Name.StartsWith(playing.Movement, StringComparison.Ordinal);

        public bool Has(string movement)
        {
            return sheet.Contains(MovementNames.Get(movement, Side));
        }

        public void Await(SeenPiece who)
        {
            Seen = who;
            IsAwaited = true;
        }

        public void Begin(Act act, SeenPiece who)
        {
            Next = act;
            Seen = who;
        }

        public void StartNext(Act act)
        {
            Next = null;
            Playing = act;
            IsAwaited = false;
            Side = act.Side ?? Side;
            Player.Play(MovementNames.Get(act.Movement, Side));
        }

        public void End()
        {
            Playing = null;
        }

        /// <summary>Shows a movement that goes on for as long as nothing else happens.</summary>
        public void Show(string movement, GridDirection side)
        {
            Side = side;
            string name = MovementNames.Get(movement, side);

            if (Player.Animation.Name != name)
            {
                Player.Play(name);
            }
        }

        public void Finish()
        {
            Next = null;
            Playing = null;
            IsAwaited = false;
            IsStillStuck = false;
            IsRunningIntoDitch = false;
            HeartsStillThere = 0;
        }
    }
}

/// <summary>Which picture of somebody shows.</summary>
/// <param name="Cell">The place in their pictures.</param>
/// <param name="Movement">The name of the movement, for tests and for whoever looks for a mistake.</param>
/// <param name="Offset">How far they have gone home, in tiles.</param>
/// <param name="Opacity">How much of them can still be seen, from 0 to 1.</param>
internal readonly record struct FigurePose(int Cell, string Movement, Vector2 Offset, float Opacity);
