using SaeSync.Entity;
using SaeSync.Process;
using System;
using System.Collections.Generic;
using System.ServiceProcess;

namespace SaeSync.WinService
{
    
    public partial class Service1 : ServiceBase
    {
        System.Threading.Thread th;
        public Service1()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            th = new System.Threading.Thread(Inicio);
            th.Start();
        }

        private void Inicio()
        {
            int minutos = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["Espera"].ToString());
            int milisegundos = minutos * 60 * 1000;

            while (true)
            {
                System.Threading.Thread.Sleep(milisegundos);
                Start();
            }
        }

        static void Start()
        {
            //Console.WriteLine(DateTime.Now.ToLongTimeString());

            List<SyncData> sincroniza = new List<SyncData>();
            List<SyncData> sincroniza_newCustomers = new List<SyncData>();

            List<Bitacora> _bitacora = new List<Bitacora>();

            Process.SyncCustomer proc = new SyncCustomer();
            proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Inicio de proceso", DateTime.Now.ToLongDateString());


            try
            {
                sincroniza_newCustomers = proc.ProcessSync_NewCustomers();
                proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "RegistrosLeidos ProcessSync_NewCustomers  ", sincroniza_newCustomers.Count.ToString());
            }
            catch (Exception ex)
            {
                proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Excepcion ProcessSync_NewCustomers", ex.Message);
            }

            try
            {
                sincroniza = proc.ProcessSync();
                proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "RegistrosLeidos ProcessSync  ", sincroniza.Count.ToString());
            }
            catch (Exception ex)
            {
                proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Excepcion ProcessSync", ex.Message);
            }


            proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Fin de proceso", DateTime.Now.ToLongDateString());

        }

        protected override void OnStop()
        {
            th.Abort();
        }
    }
}
