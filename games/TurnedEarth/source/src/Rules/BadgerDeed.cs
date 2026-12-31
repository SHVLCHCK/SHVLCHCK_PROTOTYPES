// 261227_code
// 261227_documentation
using Shvlchck.Grids;

namespace Shvlchck.Games.TurnedEarth.Rules;

/// <summary>What came of something that the badger had announced.</summary>
/// <param name="Announced">What it had announced.</param>
/// <param name="EndsAt">Where it stands now.</param>
/// <param name="IsStuck">True when a ditch holds it.</param>
/// <param name="IsStoppedBySomebody">True when a charge ended before somebody who could not be pushed aside, or before a second one.</param>
internal readonly record struct BadgerDeed(Announcement Announced, GridArea EndsAt, bool IsStuck, bool IsStoppedBySomebody);

/// <summary>What the badger did to somebody who was in its way.</summary>
/// <param name="Piece">Who it was.</param>
/// <param name="Hearts">How many hearts they lost.</param>
/// <param name="IsOut">True when they have none left.</param>
/// <param name="PushedTo">Where they stand now, or null when they are out or nobody could push them aside.</param>
/// <param name="IsHeld">True when they were pushed into a ditch, which holds them.</param>
internal readonly record struct BadgerHit(int Piece, int Hearts, bool IsOut, GridPlace? PushedTo, bool IsHeld);
