using SICER.EXT.TOSAP.Libreria.Extensions;
using System.Linq;

namespace SICER.EXT.TOSAP.Libreria.Enums.Domains
{
    public enum SeriesNumberDocumentTypeEnum
    {
        Fondos_de_cliente = 1,
        Solicitudes_de_fondo = 2,
        Fondos = 3,
        Informe_de_gasto = 4,
        Liquidacion_de_fondo = 5,
        Facturas_Desembolso = 6
    }

    public enum SeriesNumberDocSubTypeEnum
    {
        No_Type = 0
    }

    public static class SeriesNumberEnums
    {
        public static string[,] GetSeriesNumberDocSubTypeEnumArray(SeriesNumberDocumentTypeEnum seriesNumber)
        {
            string[,] defaultstr = new string[1, 2] { { "0", "Ninguno" } };
            switch (seriesNumber)
            {
                case SeriesNumberDocumentTypeEnum.Fondos_de_cliente:
                    return (typeof(TpFundTypeEnums)).ToArray();
                case SeriesNumberDocumentTypeEnum.Solicitudes_de_fondo:
                    return (typeof(FundRequestTypeEnum)).ToArray();
                case SeriesNumberDocumentTypeEnum.Fondos:
                    return (typeof(FundTypeEnum)).ToArray();
                case SeriesNumberDocumentTypeEnum.Informe_de_gasto:
                    return (typeof(ExpReportTypeEnums)).ToArray();
                case SeriesNumberDocumentTypeEnum.Liquidacion_de_fondo:
                default:
                    break;
            }

            return defaultstr;
        }
    }

}
