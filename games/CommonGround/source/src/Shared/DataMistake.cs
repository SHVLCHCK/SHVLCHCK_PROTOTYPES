// 261230_code
// 261230_documentation
using Shvlchck.Core;

namespace Shvlchck.Games.CommonGround.Shared;

internal static class DataMistake
{
    public const string ErrorCode = "COMMONGROUND1";

    public static ShvlchckException In(string fileName, string message)
    {
        return new ShvlchckException(ErrorCode, $"{fileName}: {message}");
    }
}
