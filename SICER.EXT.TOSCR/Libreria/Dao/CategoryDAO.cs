using Newtonsoft.Json;
using SICER.EXT.TOSCR.Libreria.Domains;
using SICER.EXT.TOSCR.Libreria.Enums.UriColl;
using SICER.EXT.TOSCR.Libreria.Exception;
using SICER.EXT.TOSCR.Libreria.Helpers;
using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Net;
using System.ServiceModel.Web;

namespace SICER.EXT.TOSCR.Libreria.Dao
{
    public static class CategoryDAO
    {

        public static Category GetCategoryById(int iId, bool bValidateNullResponse = false)
        {
            Category obj = null;

            try
            {
                var uriBase = ConfigurationManager.AppSettings.Get("ClientSettingsProvider.ServiceUri");
                var response = new HttpClientApiResult<Category, object>()
                    .ResponseDataGet($"{uriBase}/api/Category/{iId}");

                if (response.IsValid)
                {
                    obj = response.Entity;
                }
            }
            catch (System.Exception ex) { }

            if (bValidateNullResponse && obj == null)
            {
                throw new WebFaultException<FundException>(
                     new FundException()
                     {
                         Codigo = "-9999",
                         Descripcion = $"El objeto {nameof(Category)} con ID N° {iId} no ha sido identificado.",

                     }, HttpStatusCode.InternalServerError);

                //throw new Exception($"El objeto {nameof(Category)} con ID N° {iId} no ha sido identificado.");
            }

            return obj;
        }
    }
}
