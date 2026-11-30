using System;
using System.Collections.Generic;
using System.Text;

namespace Authentication.Common
{
    public class Utils
    {
        public static string NormalizeString(string value) => value.Trim().ToLower();
        public static string EnumToCode<TEnum>(TEnum? value) where TEnum : struct, Enum => 
            value?.ToString("D") ?? throw new InvalidOperationException("Unknown Enum value");
    }
}
