using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SaeSync.Entity;
using SaeSync.Process;

namespace SyncAspelSP
{
    internal class Program
    {
        static void Main(string[] args)
        {
             //Console.WriteLine(DateTime.Now.ToLongTimeString());

            List<SyncData> sincroniza = new List<SyncData>();
            List<SyncData> sincroniza_newCustomers = new List<SyncData>();

            List<Bitacora> _bitacora = new List<Bitacora>();

            SaeSync.Process.SyncCustomer proc = new SaeSync.Process.SyncCustomer();
            //List<SyncData> clientes_sync = new List<SyncData>();
            //clientes_sync = proc.ProcessSync();

            Console.WriteLine(DateTime.Now.ToLongDateString());
            Console.WriteLine("Sincronizacion SAE SaeSync.WinService: Start Inicio de proceso");


            try
            {
                sincroniza_newCustomers = proc.ProcessSync_NewCustomers();
                Console.WriteLine("Sincronizacion SAE SaeSync.WinService: Start RegistrosLeidos ProcessSync_NewCustomers " + sincroniza_newCustomers.Count.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sincronizacion SAE SaeSync.WinService: Start Excepcion ProcessSync_NewCustomers " + ex.Message);
            }

            try
            {
                sincroniza = proc.ProcessSync();
                Console.WriteLine("Sincronizacion SAE SaeSync.WinService: Start RegistrosLeidos ProcessSync  " + sincroniza.Count.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine("Sincronizacion SAE SaeSync.WinService: Start Excepcion ProcessSync" + ex.Message);
            }


            proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Fin de proceso", DateTime.Now.ToLongDateString());


        }
    }
}
