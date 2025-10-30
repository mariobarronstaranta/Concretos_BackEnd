using SaeSync.Entity;
using SaeSync.Process;
using System;
using System.Collections.Generic;

namespace SaeSync.Cliente
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inicio de Proceso de Generacion de Archivo");
            Process.XMLPorte CP = new XMLPorte();
            CP.GeneraProcesoArchivoCPorte();



            Console.WriteLine("FIN de Proceso de Generacion de Archivo");



            Console.WriteLine("Inicio de Proceso de Sincronizacion");
            Console.WriteLine(DateTime.Now.ToLongTimeString());

            Process.SycRemisiones Proceso = new SycRemisiones();
            Proceso.SincronizaRemisiones();

            Console.WriteLine("Fin de Proceso de Sincronizacion");
            Console.WriteLine(DateTime.Now.ToLongTimeString());





            //SincronizaRemisiones()
            //Console.WriteLine(DateTime.Now.ToLongTimeString());

            //List<SyncData> sincroniza = new List<SyncData>();
            //List<SyncData> sincroniza_newCustomers = new List<SyncData>();

            //List<Bitacora> _bitacora = new List<Bitacora>();

            //Process.SyncCustomer proc = new SyncCustomer();
            //proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Inicio de proceso", DateTime.Now.ToLongDateString());


            //try
            //{
            //    sincroniza_newCustomers = proc.ProcessSync_NewCustomers();
            //    proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "RegistrosLeidos ProcessSync_NewCustomers  ", sincroniza_newCustomers.Count.ToString());
            //}
            //catch (Exception ex)
            //{
            //    proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Excepcion ProcessSync_NewCustomers", ex.Message);
            //}

            //try
            //{
            //    sincroniza = proc.ProcessSync();
            //    proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "RegistrosLeidos ProcessSync  ", sincroniza.Count.ToString());
            //}
            //catch (Exception ex)
            //{
            //    proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Excepcion ProcessSync", ex.Message);
            //}


            //proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.WinService: Start", "Fin de proceso", DateTime.Now.ToLongDateString());


        }
    }
}
