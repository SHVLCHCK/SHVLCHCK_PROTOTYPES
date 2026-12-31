// 261230_code
// 261230_documentation
using Shvlchck.Engine;
using Shvlchck.Games.CommonGround.Shared;

// The name of a corner as the first word starts the game right there. CornerList has all of them.
return args is [string first, .. string[] others] && CornerList.Find(first) is CornerEntry corner
    ? GameRunner.Run(others, start => new CommonGroundGame(start, corner))
    : GameRunner.Run(args, start => new CommonGroundGame(start));
