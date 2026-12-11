using System;
using System.Globalization;

namespace SICER.EXT.TOSAP.Libreria.Extensions
{
    public static class EnumExtensions
    {
        public static string GetEnumName(this int enumValue, Type enumType, EnumStringFormat format = EnumStringFormat.None)
        {
            var enumName = Enum.GetName(enumType, enumValue).Replace("_", " ");

            switch (format)
            {
                case EnumStringFormat.ToUpper:
                    enumName = enumName.ToUpper();
                    break;
                case EnumStringFormat.ToLower:
                    enumName = enumName.ToLower();
                    break;
                case EnumStringFormat.ToTitleCase:
                    enumName = enumName.ToLower();
                    CultureInfo ci = new CultureInfo("es-ES");
                    ci = new CultureInfo("es-ES");
                    TextInfo textInfo = ci.TextInfo;
                    enumName = textInfo.ToTitleCase(enumName);
                    break;
                case EnumStringFormat.None:
                default:
                    break;
            }

            (typeof(EnumStringFormat)).ToArray();

            return enumName;
        }

        public static string[,] ToArray(this Type enumType)
        {
            var arr = Enum.GetValues(enumType);
            var multiArr = new string[arr.Length, 2];

            for (int i = 0; i < arr.Length; i++)
            {
                multiArr[i, 0] = ((int)arr.GetValue(i)).ToString();
                multiArr[i, 1] = Enum.GetName(enumType, arr.GetValue(i)).Replace("_", " ");
            }

            return multiArr;
        }
    }

    public enum EnumStringFormat
    {
        None = 0,
        ToUpper = 1,
        ToLower = 2,
        ToTitleCase = 3
    }
}
