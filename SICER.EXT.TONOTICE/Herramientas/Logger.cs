using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Herramientas
{
    public class Logger
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(typeof(Logger));

        private static Logger oLogger = new Logger();
        public static Logger LoggerInstance()
        {
            return oLogger;
        }

        public void LogError(Exception pE, string url, string ipUsuario, string nombreServidor, string nombreUsuario)
        {
            logger.Info($"Error ocurrido el     : {DateTime.Now:dd/MM/yyyy hh:mm:ss tt}");
            logger.Info($"Al usuario            : {nombreUsuario}");
            logger.Info($"Método o url          : {url}");
            logger.Info($"Dirección IP remota   : {ipUsuario}");
            logger.Info($"Servidor              : {nombreServidor}");
            logger.Info($"Tipo de error         : {pE.GetType().FullName}");
            logger.Info($"InnerException        : {pE.InnerException}");
            logger.Info($"StackTrace            : {pE.StackTrace}");
            logger.Info($"TargetSite            : {pE.TargetSite}");
            logger.Info($"Mensaje de error      : {pE.Message}");
            logger.Info($"Fuente de error       : {pE.Source}");
            logger.Info("----------------------------------------------------------------");
        }
    }
}
