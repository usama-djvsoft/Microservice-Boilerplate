using System;

namespace UserMgmtService.Shared.Helpers;

public static class EnumHelper
{
    public static string GetCode<TEnum>(TEnum value) where TEnum : Enum
        => value.ToString();

    public static TEnum? ParseCode<TEnum>(string code) where TEnum : struct, Enum
        => Enum.TryParse<TEnum>(code, out var result) ? result : (TEnum?)null;
}
