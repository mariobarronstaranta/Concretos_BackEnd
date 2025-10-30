using SaeSync.DataAceess;
using SaeSync.Entity;
using System;
using System.Collections.Generic;

namespace SaeSync.Process
{
    public class SyncCustomer : ISyncCustomer
    {
        DAO dataaccess = new DAO();
        DAOSYNC dataaccessSYNC = new DAOSYNC();

        public List<Order> ReadOrdersSyncCB3(string CveCiudad)
        {
            List<Order> result = new List<Order>();
            dataaccessSYNC = new DAOSYNC();
            result = dataaccessSYNC.ReadOrdersSyncCB3(CveCiudad);

            return result;
        }

        public List<customer> GetCustomersSyncCB3(string CveCiudad)
        {
            List<customer> result = new List<customer>();
            dataaccessSYNC = new DAOSYNC();
            result = dataaccessSYNC.GetCustomersSyncCB3(CveCiudad);

            return result;
        }

        public List<Bitacora> GetLastSycCustomerList()
        {
            List<Bitacora> result = new List<Bitacora>();
            dataaccess = new DAO();
            result = dataaccess.GetLastSycCustomerList();

            return result;
        }

        public List<Conexiones> GetConnectionList(string cveciudad)
        {
            List<Conexiones> result = new List<Conexiones>();
            dataaccess = new DAO();
            result = dataaccess.GetConnections(cveciudad);

            return result;
        }

        public List<Bitacora> GetLogSAE(Conexiones connection,Bitacora lastupdate)
        {
            List<Bitacora> result = new List<Bitacora>();
            dataaccess = new DAO();
            result = dataaccess.GetLogSAE(connection, lastupdate);

            return result;
        }

        public List<Cliente_SAE> GetNewSAECustomers(Conexiones connection)
        {
            List<Cliente_SAE> result = new List<Cliente_SAE>();
            dataaccess = new DAO();
            result = dataaccess.GetNewSAECustomers(connection);

            return result;
        }

        public List<Cliente_SAE> GetSAECustomers(Conexiones connection, Bitacora lastupdate)
        {
            List<Cliente_SAE> result = new List<Cliente_SAE>();
            dataaccess = new DAO();
            result = dataaccess.GetSAECustomers(connection, lastupdate);

            return result;
        }

        private int InsertaBitacora(string CveCiudad, DateTime FechaSincronizacion, bool EstatusClientes, bool EstatusProductos)
        {
            int result = 0;
            dataaccess = new DAO();
            result = dataaccess.InsertaBitacora( CveCiudad,  FechaSincronizacion,  EstatusClientes,  EstatusProductos);

            return result;
        }

        private void InsertaBitacora_Sae(int CVE_BITA, string CVE_CLIE,string CVE_CAMPANIA,string CVE_ACTIVIDAD,DateTime FECHAHORA,int CVE_USUARIO,string OBSERVACIONES,string STATUS,string NOM_USUARIO,string CVECIUDAD,int IdBitacora)
        {
            dataaccess = new DAO();
            dataaccess.InsertaBitacora_Sae(CVE_BITA, CVE_CLIE,CVE_CAMPANIA,CVE_ACTIVIDAD,FECHAHORA, CVE_USUARIO, OBSERVACIONES, STATUS, NOM_USUARIO, CVECIUDAD, IdBitacora);

        }

        private bool Inserta_CLIE(Cliente_SAE aspelclientes, string cveciudad, int idbitacora)
        {
            dataaccess = new DAO();
            bool result = false;
            result = dataaccess.Inserta_CLIE(aspelclientes, cveciudad, idbitacora);
            return result; 

        }

        public List<SyncData> ProcessSync_NewCustomers()
        {
            List<SyncData> sync_data = new List<SyncData>();
            List<Conexiones> ListaConexiones = new List<Conexiones>();
            Process.SyncCustomer proc = new SyncCustomer();
            List<Cliente_SAE> new_customers = new List<Cliente_SAE>();
            SyncData elementdata = new SyncData();
            List<Bitacora> affected_records = new List<Bitacora>();
            int numbitacora = 0;

            proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.Process", "ProcessSync_NewCustomers  ", "Inicio de Proceso");

            bool res = false;

            int i = 0;

            try
            {
                
                ListaConexiones = proc.GetConnectionList("-1");
            }
            catch(Exception ex)
            {
                proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.Process", "ProcessSync_NewCustomers  ", "Error al obtener las conexiones:" + ex.Message);
            }
            
            foreach (Conexiones conexion in ListaConexiones)
            {
                numbitacora = InsertaBitacora(conexion.CveCiudad, DateTime.Now, false, false);

                affected_records = new List<Bitacora>();
                conexion.connectionstring = "server=" + conexion.server + ";database=" + conexion.database + ";uid=" + conexion.user + ";pwd=" + conexion.password + ";";
                new_customers = new List<Cliente_SAE>();

                new_customers = proc.GetNewSAECustomers(conexion);

                foreach (Cliente_SAE cliente in new_customers)
                {
                    res = Inserta_CLIE(cliente, conexion.CveCiudad, numbitacora);  
                }

                elementdata.CveCiudad = conexion.CveCiudad;
                elementdata.conexion = conexion;
                elementdata.datosafectads = affected_records;
                elementdata.clientes = new_customers;

                sync_data.Add(elementdata);

                i++;
            }

            proc.EscribirBitacora("Sincronizacion SAE", "SaeSync.Process", "ProcessSync_NewCustomers  ", "Fin de Proceso");

            return sync_data;
        }

        public void EscribirBitacora(string Aplicacion, string Modulo, string Funcion, string Error)
        {
            DAO dac = new DAO();
            dac.EscribirBitacora( Aplicacion,  Modulo,  Funcion,  Error);
        }

        public List<SyncData> ProcessSync()
        {
            List<Bitacora> bitacoraactual = new List<Bitacora>();
            Process.SyncCustomer proc = new SyncCustomer();
            bitacoraactual = proc.GetLastSycCustomerList();
            List<SyncData> sync_data = new List<SyncData>();
            List<Bitacora> affected_records = new List<Bitacora>();
            List<Cliente_SAE> clientes_sae = new List<Cliente_SAE>();
            SyncData elementdata = new SyncData();
            Conexiones conection = new Conexiones();
            int numbitacora = 0;

            if (bitacoraactual.Count > 0)
            {
                foreach (Bitacora registro in bitacoraactual)
                {
                    //Registrar un nuevo registro para la bitacora de la actual.
                    numbitacora = InsertaBitacora(registro.CveCiudad, DateTime.Now, false, false);

                    //si la bitacora es mayor a cero es por que se logro insertar
                    if (numbitacora > 0)
                    { 
                        // Es necesario instalar 
                        elementdata = new SyncData();
                        conection = new Conexiones();
                        affected_records = new List<Bitacora>();
                        clientes_sae = new List<Cliente_SAE>();

                        conection = proc.GetConnectionList(registro.CveCiudad)[0];
                        conection.connectionstring = "server=" + conection.server + ";database=" + conection.database + ";uid=" + conection.user + ";pwd=" + conection.password + ";";
                        //Ya que se tienen los datos para la conexion , es necesario ir por los registros de clientes que dice la bitacora
                        affected_records = proc.GetLogSAE(conection, registro);

                        foreach (Bitacora _elem_bitacora in affected_records)
                        {
                            InsertaBitacora_Sae(_elem_bitacora.CveBitacora, 
                                                _elem_bitacora.CveCliente, 
                                                _elem_bitacora.CveCampania, 
                                                _elem_bitacora.CveActividad, 
                                                _elem_bitacora.FechaHora, 
                                                0, 
                                                _elem_bitacora.Observaciones, 
                                                _elem_bitacora.Estatus, 
                                                _elem_bitacora.NomUsuario, 
                                                registro.CveCiudad, 
                                                numbitacora);
                        }

                        
                        
                        clientes_sae = proc.GetSAECustomers(conection, registro);

                        foreach (Cliente_SAE cli in clientes_sae)
                        {
                            bool res = false;
                            res = Inserta_CLIE(cli, registro.CveCiudad, numbitacora);
                        }

                        elementdata.CveCiudad = registro.CveCiudad;
                        elementdata.conexion = conection;
                        elementdata.datosafectads = affected_records;
                        elementdata.clientes = clientes_sae;

                        sync_data.Add(elementdata);
                    }
                    

                }

            }

            return sync_data;
        }
    }
}
