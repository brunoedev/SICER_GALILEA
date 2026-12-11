using log4net;
using SICER.EXT.TOSCR.Herramientas;
using SICER.EXT.TOSCR.Procesos;
using System;
using System.Reflection;
using System.Threading.Tasks;
using SICER.EXT.TOSCR.Libreria.Helpers;

namespace SICER.EXT.TOSCR
{
    class Program
    {
        static readonly ILog log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        static void Main(string[] args)
        {
            if (!AppProcessHelper.SetSingleInstance())
            {
                log.Info("Application is already running!");
                Environment.Exit(-1); //Application is already running!
            }

            ApiHelper.InitializeClient();

            Task task3 = Task.Factory.StartNew(() => new ControlDeCuentasPorPagar());
            Task.WaitAll(task3);
            //Task task4 = Task.Factory.StartNew(() => new ReplicacionDeCompensaciones());
            //Task.WaitAll(task4);

            //Task task1 = Task.Factory.StartNew(() => new MantenimientoDeFondosDeTerceros());
            //Task task2 = Task.Factory.StartNew(() => new TransferenciaEntreFondos());


            //Task.WaitAll(task3, task4);
            //Task.WaitAll(task3);

            //Console.WriteLine("All threads complete. Press any key.");
            //Console.Read();
        }
    }
}
