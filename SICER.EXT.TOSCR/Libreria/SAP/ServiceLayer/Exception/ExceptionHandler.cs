using Newtonsoft.Json;

namespace SICER.EXT.TOSCR.Libreria.SAP.ServiceLayer.Exception
{
    public class ExceptionHandler
    {
        public ExceptionHandler(string content)
        {
            var serviceLayerException = JsonConvert.DeserializeObject<ServiceLayerException>(content);

            response = serviceLayerException?.error;
            ErrorMessage = response != null ? response.message.value : string.Empty;
        }

        public ErrorResponseModel response { get; set; }

        public string ErrorMessage { get; set; }
    }
}
