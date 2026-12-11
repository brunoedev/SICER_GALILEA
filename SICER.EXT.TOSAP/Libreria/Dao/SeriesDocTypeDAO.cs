using SICER.EXT.TOSAP.Libreria.Domains;
using System.Collections.Generic;
using System.Configuration;

namespace SICER.EXT.TOSAP.Libreria.Dao
{
    public static class SeriesDocTypeDAO
    {
        public static List<SeriesDocType> GetSeriesDocTypes(int? id, int? idPolicy, int? docSubType, string docType = "")
        {

            var res = new List<SeriesDocType>();
            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");

                var restResponse = new Helpers.HttpClientApiResult<SeriesDocType, object>()
                   .ResponseDataGet($"{uriBase}/api/SeriesDocType/Search?IdPolicy={idPolicy}&DocSerie={docType}&DocSubType={docSubType}");

                if (restResponse?.IsValid ?? false)
                {
                    res.AddRange(restResponse.EntityList);
                }
            }
            catch (System.Exception ex) { }

            return res ?? new List<SeriesDocType>(); ;
        }
    }
}
