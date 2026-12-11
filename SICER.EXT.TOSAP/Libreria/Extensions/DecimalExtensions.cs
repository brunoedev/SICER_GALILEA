using SICER.EXT.TOSAP.Herramientas;
using System;

namespace SICER.EXT.TOSAP.Libreria.Extensions
{
    public static class DecimalExtensions
    {
        public static string ToWords(this Decimal value)
        {
            return new ImportToWords().Convert(value.ToString(), true, "SOLES");
        }
    }
}
