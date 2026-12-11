using Newtonsoft.Json;
using System.IO;
using System.ServiceModel.Web;
using System.Text;

namespace SICER.EXT.TOSCR.Libreria.Extensions
{
    public static class GenericExtensions
    {
        public static Stream GetJsonStream(this object obj)
        {
            WebOperationContext.Current.OutgoingResponse.ContentType = "application/json; charset=utf-8";
            return new MemoryStream(Encoding.UTF8.GetBytes(obj.ToJson()));
        }

        public static string ToJson(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static object FromJson(this string obj)
        {
            return JsonConvert.DeserializeObject(obj);
        }

    }
}
