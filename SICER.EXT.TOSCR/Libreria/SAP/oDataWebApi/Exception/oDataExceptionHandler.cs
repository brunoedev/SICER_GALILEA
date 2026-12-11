using Newtonsoft.Json;

namespace SICER.EXT.TOSCR.Libreria.SAP.oDataWebApi.Exception
{
    public class oDataExceptionHandler
    {
        public oDataExceptionHandler(string content)
        {
            var exception = JsonConvert.DeserializeObject<ErrorResponseModel>(content);

            response = exception;
            ErrorMessage = response != null ? response.error.message : string.Empty;
        }

        private ErrorResponseModel response { get; set; }

        public string ErrorMessage { get; set; }
    }
}


