using System;
using System.ComponentModel;
using System.Reflection;
using UserMgmtService.Shared.Attributes;

namespace UserMgmtService.Shared.Extensions;

public static class EnumExtension
{
    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());

        if (field != null && Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) is DescriptionAttribute attr)
        {
            return attr.Description;
        }

        return value.ToString();
    }
    public static string GetName(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        if (field?.GetCustomAttribute<NameAttribute>() is NameAttribute attr)
            return attr.Name;

        return value.ToString();
    }

}
