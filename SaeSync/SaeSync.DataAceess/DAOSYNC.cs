using SaeSync.Entity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;

namespace SaeSync.DataAceess
{
    public class DAOSYNC
    {
        string Aplicacion = "Sincronizacion Carta Porte";
        string Servicio = "DAOSYNC.cs";
        string Metodo = string.Empty;

        private string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["cnAzureSync"].ConnectionString; }
        }

        private string cnPedidos
        {
            get { return ConfigurationManager.ConnectionStrings["cnPedidos"].ConnectionString; }
        }

        private string cnCB3
        {
            get { return ConfigurationManager.ConnectionStrings["cnCB3"].ConnectionString; }
        }

        private string cnAspelSQLMTY
        {
            get { return ConfigurationManager.ConnectionStrings["cnAspelSQLMTY"].ConnectionString; }
        }

        private string cnAspelSQLAGS
        {
            get { return ConfigurationManager.ConnectionStrings["cnAspelSQLAGS"].ConnectionString; }
        }

        private string cnAspelSQLGDL
        {
            get { return ConfigurationManager.ConnectionStrings["cnAspelSQLGDL"].ConnectionString; }
        }

        private string cnAspelSQLLEON
        {
            get { return ConfigurationManager.ConnectionStrings["cnAspelSQLLEON"].ConnectionString; }
        }

        private string cnAspelSQLPUEBLA
        {
            get { return ConfigurationManager.ConnectionStrings["cnAspelSQLPUEBLA"].ConnectionString; }
        }

        private string cnAspelSQLQRO
        {
            get { return ConfigurationManager.ConnectionStrings["cnAspelSQLQRO"].ConnectionString; }
        }


        public string ObtenerNombreArchivo()
        {
            string Archivo = string.Empty;
            Archivo = ConfigurationSettings.AppSettings["archivoCP"].ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + ".txt";
            return Archivo;
        }

        public string ObtenerNombreArchivo_cb3()
        {
            string Archivo = string.Empty;
            Archivo = "SYNC_CB3_" + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + ".txt";
            return Archivo;
        }

        public void InsertaBitacora_Sae(int CVE_BITA, string CVE_CLIE, string CVE_CAMPANIA, string CVE_ACTIVIDAD, DateTime FECHAHORA, int CVE_USUARIO, string OBSERVACIONES, string STATUS, string NOM_USUARIO, string CVECIUDAD, int IdBitacora)
        {
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("InsertaBitacora_Sae", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CVE_BITA", CVE_BITA);
            command.Parameters.AddWithValue("@CVE_CLIE", CVE_CLIE);
            command.Parameters.AddWithValue("@CVE_CAMPANIA", CVE_CAMPANIA);
            command.Parameters.AddWithValue("@CVE_ACTIVIDAD", CVE_ACTIVIDAD);
            command.Parameters.AddWithValue("@FECHAHORA", FECHAHORA);
            command.Parameters.AddWithValue("@CVE_USUARIO", CVE_USUARIO);
            command.Parameters.AddWithValue("@OBSERVACIONES", OBSERVACIONES);
            command.Parameters.AddWithValue("@STATUS", STATUS);
            command.Parameters.AddWithValue("@NOM_USUARIO", NOM_USUARIO);
            command.Parameters.AddWithValue("@CVECIUDAD", CVECIUDAD);
            command.Parameters.AddWithValue("@IdBitacora", IdBitacora);
            try
            {
                conexion.Open();
                command.ExecuteNonQuery();
                conexion.Dispose();
            }
            catch (Exception ex)
            {
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();

            }
        }


        public void InsertaBitacora(string Aplicacion, string Modulo, string Funcion, string Error)
        {

            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("InsertaPedidosErrorLog", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Fecha", DateTime.Now.ToString());
            command.Parameters.AddWithValue("@Aplicacion", Aplicacion);
            command.Parameters.AddWithValue("@Modulo", Modulo);
            command.Parameters.AddWithValue("@Funcion", Funcion);
            command.Parameters.AddWithValue("@Descripcion", Error);
            try
            {
                conexion.Open();
                command.ExecuteNonQuery();
                conexion.Dispose();
            }
            catch (Exception ex)
            {
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();

            }
        }

        public void EscribirBitacora_cb3(string Aplicacion, string Modulo, string Funcion, string Error)
        {
            string strLogMessage = string.Empty;
            string strLogFile = ObtenerNombreArchivo_cb3();
            StreamWriter swLog;

            strLogMessage = DateTime.Now.ToString() + "|" + Aplicacion + "|" + Modulo + "|" + Funcion + "|" + Error;//string.Format("{0}: {1}", DateTime.Now, MensajeError);

            if (!File.Exists(strLogFile))
            {
                swLog = new StreamWriter(strLogFile);
            }
            else
            {
                swLog = File.AppendText(strLogFile);
            }
            swLog.WriteLine(strLogMessage);
            swLog.Close();
            //InsertaBitacora(Aplicacion, Modulo, Funcion, Error);

        }


        public void EscribirBitacora(string Aplicacion, string Modulo, string Funcion, string Error)
        {
            string strLogMessage = string.Empty;
            string strLogFile = ObtenerNombreArchivo();
            StreamWriter swLog;

            strLogMessage = DateTime.Now.ToString() + "|" + Aplicacion + "|" + Modulo + "|" + Funcion + "|" + Error;//string.Format("{0}: {1}", DateTime.Now, MensajeError);

            if (!File.Exists(strLogFile))
            {
                swLog = new StreamWriter(strLogFile);
            }
            else
            {
                swLog = File.AppendText(strLogFile);
            }
            swLog.WriteLine(strLogMessage);
            swLog.Close();
            InsertaBitacora(Aplicacion, Modulo, Funcion, Error);

        }

        public int InsertaBitacora(string CveCiudad, DateTime FechaSincronizacion, bool EstatusClientes, bool EstatusProductos)
        {
            Metodo = "InsertaBitacora";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("RegitraBitacora", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);
            command.Parameters.AddWithValue("@FechaSincronizacion", FechaSincronizacion);
            command.Parameters.AddWithValue("@EstatusClientes", EstatusClientes);
            command.Parameters.AddWithValue("@EstatusProductos", EstatusProductos);

            int salida = 0;
            Conexiones elemento = new Conexiones();
            command.CommandTimeout = 120;

            try
            {
                conexion.Open();
                salida = int.Parse(command.ExecuteScalar().ToString());

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<Order> ReadOrdersSyncCB3(string CveCiudad)
        {
            Metodo = "ReadOrdersSyncCB3";
            Aplicacion = "Syncroniza CB3";

            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnCB3);
            SqlCommand command = new SqlCommand("Sp_Orders_GetToday", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            //command.Parameters.AddWithValue("@CveCiudad", CveCiudad);

            List<Order> salida = new List<Order>();
            Order elemento = new Order();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        elemento = new Order();
                        elemento.order_num          = dr.GetInt32(0);
                        elemento.status_id          = dr.GetInt32(1);
                        elemento.plant_code         = dr.GetString(2);
                        elemento.cust_code          = dr.GetString(3);
                        elemento.delivey_addrs      = dr.GetString(4);
                        elemento.wanted_date        = dr.GetDateTime(5);
                        elemento.wanted_time        = dr.GetString(6);
                        elemento.mix_code           = dr.GetString(7);
                        elemento.quantity           = 5;// dr.GetInt32(8);
                        elemento.load_size          = 7;// dr.GetSqlDouble(9);
                        elemento.num_loads          = dr.GetInt32(10);

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora_cb3(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }


            return salida;
        }

        public List<customer> GetCustomersSyncCB3(string CveCiudad)
        {
            Metodo = "GetCustomersSyncCB3";
            Aplicacion = "Syncroniza CB3";

            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnCB3);
            SqlCommand command = new SqlCommand("sp_Customers_GetAll", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);

            List<customer> salida = new List<customer>();
            customer elemento = new customer();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        elemento                    = new customer();
                        elemento.cust_id            = dr.GetInt32(0);
                        elemento.cust_code          = dr.GetInt32(1);
                        elemento.cust_name          = dr.GetString(2);
                        elemento.cust_first_name    = dr.GetString(2);
                        elemento.cust_phone         = dr.GetString(4);
                        elemento.cust_mobile        = dr.GetString(5);
                        elemento.cust_address       = dr.GetString(8);
                        elemento.cust_fax           = dr.GetString(6);
                        elemento.cust_email         = dr.GetString(7);
                        elemento.cust_udf1          = "1";
                        elemento.cust_udf2          = "3";

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora_cb3(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }


            return salida;
        }

        public List<Conexiones> GetConnections(string CveCiudad)
        {

            Metodo = "GetConnections";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("GetConnectionList", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);

            List<Conexiones> salida = new List<Conexiones>();
            Conexiones elemento = new Conexiones();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    //salida = dr.GetString(0);
                    while (dr.Read())
                    {
                        elemento = new Conexiones();
                        elemento.IdConexion = dr.GetInt32(0);
                        elemento.server = dr.GetString(1);
                        elemento.database = dr.GetString(2);
                        elemento.user = dr.GetString(3);
                        elemento.password = dr.GetString(4);
                        elemento.CveCiudad = dr.GetString(5);
                        elemento.sufijo = dr.GetString(6);
                        elemento.FechaModificacion = dr.GetDateTime(7);

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<PARFACT0X> BUSCA_REMISIONES_DETALLE_CIUDAD_PLANTA(string CveCiudad, int IdPlanta)
        {
            Metodo = "BUSCA_REMISIONES_DETALLE_CIUDAD_PLANTA";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("BUSCARDETALLEREMISIONES_CIUDAD_PLANTA", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);
            command.Parameters.AddWithValue("@IdPlanta", IdPlanta);

            List<PARFACT0X> salida = new List<PARFACT0X>();
            PARFACT0X elemento = new PARFACT0X();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;


            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new PARFACT0X();

                        elemento.CVE_DOC = dr["CVE_DOC"].ToString();     //CVE_DOC
                        elemento.CVE_PEDI = dr["CVE_PEDI"].ToString();    //CVE_PEDI
                        elemento.CVE_ART = dr["CVE_ART"].ToString();     //IMP_TOT4
                        elemento.CANT = dr["CANT"].ToString();        //RFC
                        elemento.PREC = dr["PREC"].ToString();        //CAN_TOT
                        elemento.REMISIONSP = dr["REMISIONSP"].ToString();  //CVE_VEND
                        elemento.CVECIUDAD = dr["CVECIUDAD"].ToString();
                        elemento.NUM_PAR = dr["NUM_PAR"].ToString();


                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<PARFACT0X> BUSCA_REMISIONES_DETALLE()
        {
            Metodo = "BUSCA_REMISIONES_DETALLE";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("BUSCARDETALLEREMISIONES", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;


            List<PARFACT0X> salida = new List<PARFACT0X>();
            PARFACT0X elemento = new PARFACT0X();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;


            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new PARFACT0X();

                        elemento.CVE_DOC    = dr["CVE_DOC"].ToString();     //CVE_DOC
                        elemento.CVE_PEDI   = dr["CVE_PEDI"].ToString();    //CVE_PEDI
                        elemento.CVE_ART    = dr["CVE_ART"].ToString();     //IMP_TOT4
                        elemento.CANT       = dr["CANT"].ToString();        //RFC
                        elemento.PREC       = dr["PREC"].ToString();        //CAN_TOT
                        elemento.REMISIONSP = dr["REMISIONSP"].ToString();  //CVE_VEND
                        elemento.CVECIUDAD  = dr["CVECIUDAD"].ToString();
                        elemento.NUM_PAR    = dr["NUM_PAR"].ToString();
                      

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<XMLUbicacion> DATOS_CP_Ciudad_Planta(string CveCiudad, int IdPlanta)
        {
            Metodo = "DATOS_CP_Ciudad_Planta";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnPedidos);
            SqlCommand command = new SqlCommand("DATOS_CP_CIUDAD_PLANTA", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);
            command.Parameters.AddWithValue("@IdPlanta", IdPlanta);

            List<XMLUbicacion> salida = new List<XMLUbicacion>();
            XMLUbicacion elemento = new XMLUbicacion();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new XMLUbicacion();

                        elemento.IDPedido = int.Parse(dr["IDPedido"].ToString());     //IDPedido
                        elemento.IDViaje = int.Parse(dr["IDViaje"].ToString());    //IDViaje
                        elemento.IDProducto = int.Parse(dr["IDProducto"].ToString());    //IDProducto
                        elemento.RemisionSP = dr["RemisionSP"].ToString();    //RemisionSP
                        elemento.RemisionNombre = dr["RemisionNombre"].ToString();         //RemisionNombre

                        elemento.CalleOrigen = dr["CalleOrigen"].ToString();     //CalleOrigen
                        elemento.NumeroExteriorOrigen = dr["NumeroExteriorOrigen"].ToString();    //NumeroExteriorOrigen
                        elemento.LocalidadOrigen = dr["LocalidadOrigen"].ToString();     //LocalidadOrigen
                        elemento.MunicipioOrigen = dr["MunicipioOrigen"].ToString();   //MunicipioOrigen
                        elemento.CodigoPostalOrigen = dr["CodigoPostalOrigen"].ToString();   //CodigoPostalOrigen
                        elemento.EstadoOrigen = dr["EstadoOrigen"].ToString();     //EstadoOrigen

                        elemento.RFCRemitenteDestinatario = dr["RFCRemitenteDestinatario"].ToString();     //RFCRemitenteDestinatario
                        elemento.NombreRemitenteDestinatario = dr["NombreRemitenteDestinatario"].ToString();    //NombreRemitenteDestinatario
                        elemento.ReferenciaDestino = dr["ReferenciaDestino"].ToString();     //ReferenciaDestino
                        elemento.EstadoDestino = dr["EstadoDestino"].ToString();   //EstadoDestino
                        elemento.CodigoPostalDestino = dr["CodigoPostalDestino"].ToString();   //CodigoPostalDestino

                        elemento.PesoBrutoTotal = dr["PesoBrutoTotal"].ToString();     //PesoBrutoTotal
                        elemento.Descripcion = dr["Descripcion"].ToString();    //Descripcion
                        elemento.PesoEnKg = dr["PesoEnKg"].ToString();     //PesoEnKg
                        elemento.Cantidad = dr["Cantidad"].ToString();   //Cantidad

                        elemento.Ciudad = dr["Ciudad"].ToString();
                        elemento.TotalDistRec = dr["TotalDistRec"].ToString();

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<XMLUbicacion> DATOS_CP()
        {
            
            Metodo = "DATOS_CP";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnPedidos);
            SqlCommand command = new SqlCommand("DATOS_CP", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;

            List<XMLUbicacion> salida = new List<XMLUbicacion>();
            XMLUbicacion elemento = new XMLUbicacion();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new XMLUbicacion();

                        elemento.IDPedido       = int.Parse(dr["IDPedido"].ToString());     //IDPedido
                        elemento.IDViaje        = int.Parse(dr["IDViaje"].ToString());    //IDViaje
                        elemento.IDProducto     = int.Parse(dr["IDProducto"].ToString());    //IDProducto
                        elemento.RemisionSP     = dr["RemisionSP"].ToString();    //RemisionSP
                        elemento.RemisionNombre = dr["RemisionNombre"].ToString();         //RemisionNombre

                        elemento.CalleOrigen            = dr["CalleOrigen"].ToString();     //CalleOrigen
                        elemento.NumeroExteriorOrigen   = dr["NumeroExteriorOrigen"].ToString();    //NumeroExteriorOrigen
                        elemento.LocalidadOrigen        = dr["LocalidadOrigen"].ToString();     //LocalidadOrigen
                        elemento.MunicipioOrigen        = dr["MunicipioOrigen"].ToString();   //MunicipioOrigen
                        elemento.CodigoPostalOrigen     = dr["CodigoPostalOrigen"].ToString();   //CodigoPostalOrigen
                        elemento.EstadoOrigen           = dr["EstadoOrigen"].ToString();     //EstadoOrigen

                        elemento.RFCRemitenteDestinatario       = dr["RFCRemitenteDestinatario"].ToString();     //RFCRemitenteDestinatario
                        elemento.NombreRemitenteDestinatario    = dr["NombreRemitenteDestinatario"].ToString();    //NombreRemitenteDestinatario
                        elemento.ReferenciaDestino              = dr["ReferenciaDestino"].ToString();     //ReferenciaDestino
                        elemento.EstadoDestino                  = dr["EstadoDestino"].ToString();   //EstadoDestino
                        elemento.CodigoPostalDestino            = dr["CodigoPostalDestino"].ToString();   //CodigoPostalDestino

                        elemento.PesoBrutoTotal     = dr["PesoBrutoTotal"].ToString();     //PesoBrutoTotal
                        elemento.Descripcion        = dr["Descripcion"].ToString();    //Descripcion
                        elemento.PesoEnKg           = dr["PesoEnKg"].ToString();     //PesoEnKg
                        elemento.Cantidad           = dr["Cantidad"].ToString();   //Cantidad

                        elemento.Ciudad         = dr["Ciudad"].ToString();
                        elemento.TotalDistRec   = dr["TotalDistRec"].ToString();

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<FACT0X> BUSCA_REMISIONES_HEADER_CIUDAD_PLANTA(string CveCiudad, int IdPlanta)
        {
            Metodo = "BUSCA_REMISIONES_HEADER_CIUDAD_PLANTA";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("BUSCA_REMISIONES_HEADER_CIUDAD_PLANTA", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);
            command.Parameters.AddWithValue("@IdPlanta", IdPlanta);

            List<FACT0X> salida = new List<FACT0X>();
            FACT0X elemento = new FACT0X();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;


            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new FACT0X();

                        elemento.CVE_DOC = dr["CVE_DOC"].ToString();     //CVE_DOC
                        elemento.CVE_CLPV = dr["CVE_CLPV"].ToString();    //CVE_CLPV
                        elemento.CVE_PEDI = dr["CVE_PEDI"].ToString();    //CVE_PEDI
                        elemento.IMP_TOT4 = dr["IMP_TOT4"].ToString();    //IMP_TOT4
                        elemento.RFC = dr["RFC"].ToString();         //RFC
                        elemento.CAN_TOT = dr["CAN_TOT"].ToString();     //CAN_TOT
                        elemento.CVE_VEND = dr["CVE_VEND"].ToString();    //CVE_VEND
                        elemento.DES_TOT = dr["DES_TOT"].ToString();     //DES_TOT
                        elemento.CONDICION = dr["CONDICION"].ToString();   //CONDICION
                        elemento.DAT_ENVIO = dr["DAT_ENVIO"].ToString();   //DAT_ENVIO
                        elemento.CONTADO = dr["CONTADO"].ToString();     //CONTADO
                        elemento.DES_TOT_PORC = dr["DES_TOT_PORC"].ToString();//DES_TOT_PORC
                        elemento.IMPORTE = dr["IMPORTE"].ToString();   //MUNICIPIO
                        elemento.CVECIDUAD = dr["CVECIUDAD"].ToString();   //CVECIUDAD

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<FACT0X> BUSCA_REMISIONES_HEADER()
        {
            Metodo = "BUSCA_REMISIONES_HEADER";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("BUSCA_REMISIONES_HEADER", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            

            List<FACT0X> salida     = new List<FACT0X>();
            FACT0X elemento         = new FACT0X();
            SqlDataReader dr        = null;
            command.CommandTimeout = 120;


            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new FACT0X();

                        elemento.CVE_DOC    = dr["CVE_DOC"].ToString();     //CVE_DOC
                        elemento.CVE_CLPV   = dr["CVE_CLPV"].ToString();    //CVE_CLPV
                        elemento.CVE_PEDI   = dr["CVE_PEDI"].ToString();    //CVE_PEDI
                        elemento.IMP_TOT4   = dr["IMP_TOT4"].ToString();    //IMP_TOT4
                        elemento.RFC        = dr["RFC"].ToString();         //RFC
                        elemento.CAN_TOT    = dr["CAN_TOT"].ToString();     //CAN_TOT
                        elemento.CVE_VEND   = dr["CVE_VEND"].ToString();    //CVE_VEND
                        elemento.DES_TOT    = dr["DES_TOT"].ToString();     //DES_TOT
                        elemento.CONDICION  = dr["CONDICION"].ToString();   //CONDICION
                        elemento.DAT_ENVIO  = dr["DAT_ENVIO"].ToString();   //DAT_ENVIO
                        elemento.CONTADO    = dr["CONTADO"].ToString();     //CONTADO
                        elemento.DES_TOT_PORC = dr["DES_TOT_PORC"].ToString();//DES_TOT_PORC
                        elemento.IMPORTE    = dr["IMPORTE"].ToString();   //MUNICIPIO
                        elemento.CVECIDUAD  = dr["CVECIUDAD"].ToString();   //CVECIUDAD

                        salida.Add(elemento);

                    }
                }

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }


        public bool INSERT_PARFACTC0X(string cveciduad, PARFACT0X elemento)
        {
            Metodo = "INSERT_PARFACTC0X";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLMTY);

            switch (cveciduad)
            {
                case "MTY":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLMTY);
                    break;

                case "AGS":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLAGS);
                    break;

                case "GDL":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLGDL);
                    break;

                case "LEON":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLLEON);
                    break;

                case "PUE":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLPUEBLA);
                    break;

                case "QRO":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLQRO);
                    break;


                default:
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLMTY);
                    break;
            }


            SqlCommand command = new SqlCommand("INSERT_PARFACTC0X", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@CVE_DOC", elemento.CVE_DOC);
            command.Parameters.AddWithValue("@CVE_PEDI", elemento.CVE_PEDI);
            command.Parameters.AddWithValue("@NUM_PAR", elemento.NUM_PAR);
            command.Parameters.AddWithValue("@CVE_ART", elemento.CVE_ART);
            command.Parameters.AddWithValue("@CANT", elemento.CANT);
            command.Parameters.AddWithValue("@PREC", elemento.PREC);
            command.Parameters.AddWithValue("@REMISIONSP", elemento.REMISIONSP);


            bool salida = false;

            try
            {

                conexion.Open();
                int result = command.ExecuteNonQuery();
                salida = true;
                command.Dispose();
                conexion.Close();
                conexion.Dispose();

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
                if (conexion != null) { conexion.Dispose(); }
            }
            finally
            {
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public bool INSERT_FACTC0X(string cveciduad, FACT0X elemento)
        {
            Metodo = "INSERT_FACTC0X";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLMTY);

            switch (cveciduad)
            {
                case "MTY":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLMTY);
                    break;

                case "AGS":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLAGS);
                    break;

                case "GDL":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLGDL);
                    break;

                case "LEON":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLLEON);
                    break;

                case "PUE":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLPUEBLA);
                    break;

                case "QRO":
                    //cnAspelSQLMTY
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLQRO);
                    break;


                default:
                    conexion = new System.Data.SqlClient.SqlConnection(this.cnAspelSQLMTY);
                    break;
            }

            
            SqlCommand command = new SqlCommand("INSERT_FACTC0X", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@CVEDOC", elemento.CVE_DOC);
            command.Parameters.AddWithValue("@CVE_CLPV", elemento.CVE_CLPV);
            command.Parameters.AddWithValue("@CVE_PEDI", elemento.CVE_PEDI);
            command.Parameters.AddWithValue("@IMP_TOT4", elemento.IMP_TOT4);
            command.Parameters.AddWithValue("@RFC", elemento.RFC);
            command.Parameters.AddWithValue("@CAN_TOT", elemento.CAN_TOT);
            command.Parameters.AddWithValue("@CVE_VEND", elemento.CVE_VEND);
            command.Parameters.AddWithValue("@DES_TOT", elemento.DES_TOT);
            command.Parameters.AddWithValue("@CONDICION", elemento.CONDICION);
            command.Parameters.AddWithValue("@DAT_ENVIO", elemento.DAT_ENVIO);
            command.Parameters.AddWithValue("@CONTADO", elemento.CONTADO);
            command.Parameters.AddWithValue("@DES_TOT_PORC", elemento.DES_TOT_PORC);
            command.Parameters.AddWithValue("@IMPORTE", elemento.IMPORTE);

            bool salida = false;

            try
            {

                conexion.Open();
                int result = command.ExecuteNonQuery();
                salida = true;
                command.Dispose();
                conexion.Close();
                conexion.Dispose();

            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
                if (conexion != null) { conexion.Dispose(); }
            }
            finally
            {
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

        public List<Planta> ObtenerPlantasCiudad(string CveCiudad)
        {
            Metodo = "ObtenerPlantasCiudad";
            SqlConnection conexion;
            SqlDataReader dr = null;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnPedidos);
            SqlCommand command = new SqlCommand("LeerPlantas_Por_Ciudad", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CveCiudad", CveCiudad);
            Planta elemento = new Planta();

            List<Planta> salida = new List<Planta>();

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new Planta();

                        elemento.IDPlanta = int.Parse(dr["IDPlanta"].ToString());     //CVE_DOC
                        elemento.CveDosificadora = dr["CveDosificadora"].ToString();    //CVE_CLPV
                        elemento.Nombre = dr["Nombre"].ToString();    //CVE_PEDI
                        elemento.Telefono = dr["Telefono"].ToString();         //RFC
                        elemento.Telefono2 = dr["Telefono2"].ToString();     //CAN_TOT
                        elemento.Ciudad = dr["Ciudad"].ToString();    //CVE_VEND
                        elemento.Calle = dr["Calle"].ToString();     //DES_TOT
                        elemento.NumInt = dr["NumInt"].ToString();   //CONDICION
                        elemento.NumExt = dr["NumExt"].ToString();   //DAT_ENVIO
                        elemento.JefePlanta = dr["JefePlanta"].ToString();   //MUNICIPIO

                        salida.Add(elemento);

                    }
                }
            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
                if (conexion != null) { conexion.Dispose(); }
            }
            finally
            {
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }
            }

            return salida;

        }

        public List<Ciudad> ObtenerCiudades()
        {
            Metodo = "ObtenerCiudades";
            SqlConnection conexion;
            SqlDataReader dr = null;
            conexion = new System.Data.SqlClient.SqlConnection(this.cnPedidos);
            SqlCommand command = new SqlCommand("Leer_Ciudades", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            Ciudad elemento = new Ciudad();

            List<Ciudad> salida = new List<Ciudad>();

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        elemento = new Ciudad();

                        elemento.IDCiudad = int.Parse(dr["IDCiudad"].ToString());  
                        elemento.Descripcion = dr["Descripcion"].ToString(); 
                        elemento.CveCiudad = dr["CveCiudad"].ToString(); 

                        salida.Add(elemento);

                    }
                }
            }
            catch (Exception ex)
            {
                if (conexion.State == ConnectionState.Open) conexion.Close();
                EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
                if (conexion != null) { conexion.Dispose(); }
            }
            finally
            {
                if (command != null) { command.Dispose(); }
                if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }
            }

            return salida;

        }


    }
}
