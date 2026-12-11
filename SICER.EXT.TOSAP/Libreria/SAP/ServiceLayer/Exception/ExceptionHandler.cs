using Newtonsoft.Json;

namespace SICER.EXT.TOSAP.Libreria.SAP.ServiceLayer.Exception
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
