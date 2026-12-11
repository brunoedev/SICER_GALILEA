using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Libreria.DTOs
{
    public class ResponseModel<T> where T : class
    {
        /// <summary>
        /// ResponseModel Constructor
        /// </summary>
        public ResponseModel()
        {
            IsValid = false;
            EntityList = new List<T>();
        }

        /// <summary>
        /// Indicador de generación (1 = correcto, 0 = error)
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Entidad de Auditoria
        /// </summary>
        public AuditResponse auditResponse { get; set; }

        /// <summary>
        /// Entidad
        /// </summary>
        public T Entity { get; set; }

        /// <summary>
        /// Lista de entidad
        /// </summary>
        public List<T> EntityList { get; set; }
    }
}
