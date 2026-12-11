using log4net;
using SICER.EXT.TONOTICE.Herramientas;
using SICER.EXT.TONOTICE.Procesos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE
{
    class Program
    {
        static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        static void Main(string[] args)
        {
            try
            {
                if (!AppProcessHelper.SetSingleInstance())
                {
                    log.Info("Application is already running!");
                    Environment.Exit(-1); //Application is already running!
                }

                Libreria.Helpers.ApiHelper.InitializeClient();


                //=====================ACTUALMENTE FUNCIONANDO=================================

                Task task1 = Task.Factory.StartNew(() => new FundExpirationNotice());
                Task.WaitAll(task1);

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
        }
    }
}
