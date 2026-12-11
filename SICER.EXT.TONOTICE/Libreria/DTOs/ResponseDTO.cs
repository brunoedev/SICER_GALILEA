using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Libreria.DTOs
{
    public class ResponseDTO
    {
        /// <summary>
        /// Flag Respuesta, 1: OK, 0: ERROR
        /// </summary>
        public int Flag { get; set; }
        /// <summary>
        /// Id
        /// </summary>
        public int Id { get; set; }
    }
}
