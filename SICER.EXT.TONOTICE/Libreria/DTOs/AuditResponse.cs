using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Libreria.DTOs
{
    public class AuditResponse
    {
        /// <summary>
        /// Código de respuesta de la solicitud
        /// </summary>
        public string responseCode { get; set; }
        /// <summary>
        /// Mensaje de respuesta de la solicitud
        /// </summary>
        public string responseMessage { get; set; }
        /// <summary>
        /// Código de estado de la solicitud
        /// </summary>
        public int statusCode { get; set; }
    }
}
