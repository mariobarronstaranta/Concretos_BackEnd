using SaeSync.DataAceess;
using SaeSync.Entity;
using System;
using System.Collections.Generic;

namespace SaeSync.Process
{
    

    public class SycRemisiones : ISycRemisiones
    {
        DAOSYNC dataaccess = new DAOSYNC();

        public void EscribirBitacora(string Aplicacion, string Modulo, string Funcion, string Error)
        {
            DAOSYNC dac = new DAOSYNC();
            dac.EscribirBitacora(Aplicacion, Modulo, Funcion, Error);
        }

        public List<Conexiones> GetConnectionList(string cveciudad)
        {
            List<Conexiones> result = new List<Conexiones>();
            dataaccess = new DAOSYNC();
            result = dataaccess.GetConnections(cveciudad);

            return result;
        }

        public bool SincronizaRemisiones_PlantaCiudad(string CveCiudad, int IdPlanta)
        {
            Process.SycRemisiones proc = new SycRemisiones();
            proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "Start Process  ", DateTime.Now.ToString());

            bool salida = false;


            List<FACT0X> LISTA_BUSCA_REMISIONES_HEADER = new List<FACT0X>();
            bool val_insert = false;
            //Primero hay que traer los headers 
            LISTA_BUSCA_REMISIONES_HEADER = BUSCA_REMISIONES_HEADER_CIUDAD_PLANTA(CveCiudad, IdPlanta);
            //Ahora hay que barrerlos uno por uno
            //Y mandar llamar al SP del servidor Remoto de SQLEmpresa
            if (LISTA_BUSCA_REMISIONES_HEADER != null && LISTA_BUSCA_REMISIONES_HEADER.Count > 0)
            {
                foreach (FACT0X elemento in LISTA_BUSCA_REMISIONES_HEADER)
                {
                    //En chinga hay que preguntar a que ciudad pertenece
                    //El Metodo en el DAO tiene que recibir como parametro el connetion string
                    // Hay wey que cosas chingonas se me ocurren

                    proc = new SycRemisiones();
                    proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "INSERT_FACTC0X  ", elemento.CVE_DOC);
                    val_insert = INSERT_FACTC0X(elemento.CVECIDUAD, elemento);

                }
            }

            //En este punto hay que ir por todas las remisiones detalle para insertarlas en la tabla de 
            //Detalle de remisiones con todos los ingrediente

            //1- Hacer un SP 
            List<PARFACT0X> ListaDetalle = new List<PARFACT0X>();
            PARFACT0X ElementoDetalle = new PARFACT0X();
            proc = new SycRemisiones();

            ListaDetalle = proc.BUSCA_REMISIONES_DETALLE_CIUDAD_PLANTA(CveCiudad, IdPlanta);

            if (ListaDetalle != null && ListaDetalle.Count > 0)
            {
                val_insert = false;
                foreach (PARFACT0X elemento in ListaDetalle)
                {
                    proc = new SycRemisiones();
                    proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "Remisiones DEtalle  ", elemento.CVE_DOC.ToString() + "_" + elemento.REMISIONSP.ToString());

                    val_insert = INSERT_PARFACTC0X(elemento.CVECIUDAD, elemento);
                }

            }


            proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "Finish Process  ", DateTime.Now.ToString());
            return salida;
        }

        public bool SincronizaRemisiones()
        {
            Process.SycRemisiones proc = new SycRemisiones();
            proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "Start Process  ", DateTime.Now.ToString());

            bool salida = false;
            

            List<FACT0X> LISTA_BUSCA_REMISIONES_HEADER = new List<FACT0X>();
            bool val_insert = false;
            //Primero hay que traer los headers 
            LISTA_BUSCA_REMISIONES_HEADER = BUSCA_REMISIONES_HEADER();
            //Ahora hay que barrerlos uno por uno
            //Y mandar llamar al SP del servidor Remoto de SQLEmpresa
            if (LISTA_BUSCA_REMISIONES_HEADER != null && LISTA_BUSCA_REMISIONES_HEADER.Count > 0)
            {
                foreach (FACT0X elemento in LISTA_BUSCA_REMISIONES_HEADER)
                {
                    //En chinga hay que preguntar a que ciudad pertenece
                    //El Metodo en el DAO tiene que recibir como parametro el connetion string
                    // Hay wey que cosas chingonas se me ocurren

                    proc = new SycRemisiones();
                    proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "INSERT_FACTC0X  ", elemento.CVE_DOC);
                    val_insert = INSERT_FACTC0X(elemento.CVECIDUAD, elemento);

                }
            }

            //En este punto hay que ir por todas las remisiones detalle para insertarlas en la tabla de 
            //Detalle de remisiones con todos los ingrediente

            //1- Hacer un SP 
            List<PARFACT0X> ListaDetalle = new List<PARFACT0X>();
            PARFACT0X ElementoDetalle = new PARFACT0X();
            proc = new SycRemisiones();

            ListaDetalle = proc.BUSCA_REMISIONES_DETALLE();

            if(ListaDetalle != null && ListaDetalle.Count > 0)
            {
                val_insert = false;
                foreach (PARFACT0X elemento in ListaDetalle)
                {
                    proc = new SycRemisiones();
                    proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "Remisiones DEtalle  ", elemento.CVE_DOC.ToString() + "_" +  elemento.REMISIONSP.ToString());
                    
                    val_insert = INSERT_PARFACTC0X(elemento.CVECIUDAD, elemento);
                }
                
            }


                proc.EscribirBitacora("Sincronizacion Remisiones", "SincronizaRemisiones()", "Finish Process  ", DateTime.Now.ToString());
             return salida;
        }


        public bool INSERT_PARFACTC0X(string cveciduad, PARFACT0X elemento)
        {
            bool result = false;
            dataaccess = new DAOSYNC();
            result = dataaccess.INSERT_PARFACTC0X(cveciduad, elemento);

            return result;
        }

        //Primero hay que traer los headers 
        public bool INSERT_FACTC0X(string cveciduad, FACT0X elemento)
        {
            bool result = false;
            dataaccess = new DAOSYNC();
            result = dataaccess.INSERT_FACTC0X(cveciduad, elemento);

            return result;
        }

        //Primero hay que traer los headers 
        public List<FACT0X> BUSCA_REMISIONES_HEADER()
        {
            List<FACT0X> result = new List<FACT0X>();
            dataaccess = new DAOSYNC();
            result = dataaccess.BUSCA_REMISIONES_HEADER();

            return result;
        }

        public List<FACT0X> BUSCA_REMISIONES_HEADER_CIUDAD_PLANTA(string CveCiudad,int IdPlanta)
        {
            List<FACT0X> result = new List<FACT0X>();
            dataaccess = new DAOSYNC();
            result = dataaccess.BUSCA_REMISIONES_HEADER_CIUDAD_PLANTA(CveCiudad, IdPlanta);

            return result;
        }

        //BUSCA_REMISIONES_DETALLE_CIUDAD_PLANTA

        public List<PARFACT0X> BUSCA_REMISIONES_DETALLE_CIUDAD_PLANTA(string CveCiudad,int IdPlanta)
        {
            List<PARFACT0X> result = new List<PARFACT0X>();
            dataaccess = new DAOSYNC();
            result = dataaccess.BUSCA_REMISIONES_DETALLE_CIUDAD_PLANTA(CveCiudad, IdPlanta);

            return result;
        }

        public List<PARFACT0X> BUSCA_REMISIONES_DETALLE()
        {
            List<PARFACT0X> result = new List<PARFACT0X>();
            dataaccess = new DAOSYNC();
            result = dataaccess.BUSCA_REMISIONES_DETALLE();

            return result;
        }

        public List<Ciudad> Obtener_Ciudades()
        {
            List<Ciudad> result = new List<Ciudad>();
            dataaccess = new DAOSYNC();
            result = dataaccess.ObtenerCiudades();

            return result;
        }

        public List<Planta> Obtener_Plantas_Ciudad(string CveCiudad)
        {
            List<Planta> result = new List<Planta>();
            dataaccess = new DAOSYNC();
            result = dataaccess.ObtenerPlantasCiudad(CveCiudad);

            return result;
        }

        //Leer los headers

        //Insertarlos en la DB de SAE
        // Tenes que hacer los SPs en la DB para que jale el pedo


    }
}
