using SICER.EXT.TONOTICE.Libreria.Attributes;
using System;
using System.Globalization;
using System.Reflection;

namespace SICER.EXT.TONOTICE.Libreria.Extensions
{
    public static class StringExtensions
    {
        public static bool IsNullOrAsterisk(this String str)
        {
            if (string.IsNullOrEmpty(str) || str.Equals("*")) return true;
            else return false;
        }
        /// <summary>
        /// Will get the string value for a given enums value, this will
        /// only work if you assign the StringValue attribute to
        /// the items in your enum.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string GetStringValue(this Enum value)
        {
            // Get the type
            Type type = value.GetType();

            // Get fieldinfo for this type
            FieldInfo fieldInfo = type.GetField(value.ToString());

            // Get the stringvalue attributes
            StringValueAttribute[] attribs = fieldInfo.GetCustomAttributes(
                typeof(StringValueAttribute), false) as StringValueAttribute[];

            // Return the first if there was a match.
            return attribs.Length > 0 ? attribs[0].StringValue : null;
        }

        public static string GetStringBySize(this String value, int size)
        {
            if (value != null && value.Length > size)
            {
                value = value.Substring(0, size);
            }
            return value ?? string.Empty;
        }

        public static string ToTitleCase(this String value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                value = value.ToLower();
                CultureInfo ci = new CultureInfo("es-ES");
                ci = new CultureInfo("es-ES");
                TextInfo textInfo = ci.TextInfo;
                value = textInfo.ToTitleCase(value);
            }
            else
            {
                value = string.Empty;
            }
            return value;
        }
    }
}
