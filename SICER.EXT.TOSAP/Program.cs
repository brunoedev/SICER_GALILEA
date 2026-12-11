using log4net;
using SICER.EXT.TOSAP.Herramientas;
using SICER.EXT.TOSAP.Procesos;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace SICER.EXT.TOSAP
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

                Task task1 = Task.Factory.StartNew(() => new MigrarProveedores());
                Task.WaitAll(task1);

                Task task2 = Task.Factory.StartNew(() => new MigrarInformesDeGasto());
                Task.WaitAll(task2);

                Task task3 = Task.Factory.StartNew(() => new MigrarFundTransacs());
                Task.WaitAll(task3);

                Task task5 = Task.Factory.StartNew(() => new MigrarInformesCancelados());
                Task.WaitAll(task5);

                //=====================ACTUALMENTE FUNCIONANDO=================================

                //Task task4 = Task.Factory.StartNew(() => new MigrarTpFundTransacs());
                //Task.WaitAll(task3);

                //Console.WriteLine("All threads complete. Press any key.");
                //Console.Read();

            }
            catch (Exception ex)
            {
                Console.Write(ex.Message);
            }
        }
    }
}
