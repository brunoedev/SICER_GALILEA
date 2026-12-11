using SICER.EXT.TOSAP.Libreria.Domains;
using SICER.EXT.TOSAP.Libreria.DTOs;
using SICER.EXT.TOSAP.Libreria.Helpers;
using SICER.EXT.TOSAP.Libreria.Models;
using System.Collections.Generic;
using System.Configuration;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class SeriesNumberDAO
    {
        public static List<SeriesNumber> list(string idCompany, int documentType, int docsubtype)
        {
            var res = new List<SeriesNumber>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var mParams = new List<ParamModel>();
                mParams.Add(new ParamModel("idCompany", idCompany));
                mParams.Add(new ParamModel("documentType", documentType.ToString()));
                mParams.Add(new ParamModel("idCompany", docsubtype.ToString()));

                var restResponse = new HttpClientApiResult<SeriesNumber, object>()
                   .ResponseDataGet($"{uriBase}/api/SeriesNumber/Search", mParams);

                if (restResponse?.IsValid ?? false)
                {
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return res;
        }

        public static ResponseModel<ResponseDTO> UpdateSeriesNumber(SeriesNumber seriesNumber)
        {
            var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
            var result = new HttpClientApiResult<ResponseDTO, SeriesNumber>()
                                        .ResponseDataPut($"{uriBase}/api/SeriesNumber", seriesNumber);

            if ((result?.IsValid ?? false) == false)
            {
                throw new System.Exception(!string.IsNullOrEmpty(result.auditResponse?.responseMessage) ?
                        result.auditResponse?.responseMessage :
                        "No se pudo establecer conexión con el servidor");
            }

            return result;
        }
    }
}
