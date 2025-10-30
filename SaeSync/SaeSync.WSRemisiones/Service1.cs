using SaeSync.Entity;
using SaeSync.Process;
using System;
using System.Collections.Generic;
using System.ServiceProcess;
namespace SaeSync.WSRemisiones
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
            Process.SycRemisiones Proceso = new SycRemisiones();
            Proceso.SincronizaRemisiones();
        }

        protected override void OnStop()
        {
            th.Abort();
        }
    }
}
