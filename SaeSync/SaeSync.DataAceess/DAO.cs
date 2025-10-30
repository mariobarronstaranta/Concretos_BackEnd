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
    public class DAO:IDAO
    {
        string Aplicacion = "Sincronizacion SAE";
        string Servicio = "DAO.cs";
        string Metodo = string.Empty;
        BitacoraErrores BitError = new BitacoraErrores();

        private string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["cnSyncRemoto"].ConnectionString; }
        }

        public string ObtenerNombreArchivo()
        {
            string Archivo = string.Empty;
            Archivo = ConfigurationSettings.AppSettings["archivo"].ToString() + DateTime.Now.Year.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Day.ToString() + ".txt";
            return Archivo;
        }

        public void InsertaBitacora_Sae(int CVE_BITA, string CVE_CLIE,string CVE_CAMPANIA,string CVE_ACTIVIDAD,DateTime FECHAHORA,int CVE_USUARIO,string OBSERVACIONES,string STATUS,string NOM_USUARIO,string CVECIUDAD,int IdBitacora)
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

        public List<Bitacora> GetLastSycCustomerList()
        {
            Metodo              = "GetLastSycCustomerList";
            SqlConnection conexion;
            conexion            = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command  = new SqlCommand("GetLastSycCustomerList", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;

            List<Bitacora> salida = new List<Bitacora>();
            Bitacora elemento   = new Bitacora();
            SqlDataReader dr    = null;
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
                        elemento = new Bitacora();
                        elemento.IdBitacora = dr.GetInt32(0);
                        elemento.CveCiudad = dr.GetString(1);
                        elemento.Estatus = dr.GetBoolean(2).ToString();
                        elemento.FechaHora = dr.GetDateTime(3);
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
                        elemento.IdConexion         = dr.GetInt32(0);
                        elemento.server             = dr.GetString(1);
                        elemento.database           = dr.GetString(2);
                        elemento.user               = dr.GetString(3);
                        elemento.password           = dr.GetString(4);
                        elemento.CveCiudad          = dr.GetString(5);
                        elemento.sufijo             = dr.GetString(6);
                        elemento.FechaModificacion  = dr.GetDateTime(7);
                        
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

        public List<Bitacora> GetLogSAE(Conexiones connection,Bitacora lastupdate)
        {
            Metodo = "GetLogSAE";
            SqlConnection conexion;
            StringBuilder sb_query = new StringBuilder();
            sb_query.Append("select CVE_BITA CveBitacora, CVE_CLIE CveCliente, CVE_CAMPANIA CveCampania, CVE_ACTIVIDAD CveActividad, FECHAHORA FechaHora, CVE_USUARIO CveUsuario, OBSERVACIONES Observaciones, STATUS Estatus, NOM_USUARIO NomUsuario ");
            sb_query.Append("FROM BITA" + connection.sufijo.ToString());
            sb_query.Append(" WHERE CVE_ACTIVIDAD = 1 and FECHAHORA >= convert(datetime, '" + lastupdate.FechaHora.Month.ToString() + "/" + lastupdate.FechaHora.Day.ToString() + "/" + lastupdate.FechaHora.Year.ToString() + "', 101)");
            conexion = new System.Data.SqlClient.SqlConnection(connection.connectionstring);
            SqlCommand command = new SqlCommand(sb_query.ToString(), conexion);
            command.CommandType = System.Data.CommandType.Text;

            List<Bitacora> salida = new List<Bitacora>();
            Bitacora elemento = new Bitacora();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            // Escribimos la consulta que realizo la aplicacion
            EscribirBitacora(Aplicacion, Servicio, Metodo, sb_query.ToString());

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    //salida = dr.GetString(0);
                    while (dr.Read())
                    {
                        elemento = new Bitacora();
                        elemento.CveBitacora    = dr.GetInt32(0);
                        elemento.CveCliente     = dr.GetString(1);
                        elemento.CveCampania    = dr.GetString(2);
                        elemento.CveActividad   = dr.GetString(3);
                        elemento.FechaHora      = dr.GetDateTime(4);
                        //elemento.CveUsuario     = dr.GetInt32(5);
                        elemento.Observaciones  = dr.GetString(6);
                        elemento.Estatus        = dr.GetString(7);
                        elemento.NomUsuario     = dr.GetString(8);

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

        public List<Cliente_SAE> GetNewSAECustomers(Conexiones connection)
        {
            Metodo = "GetNewSAECustomers";
            SqlConnection conexion;
            StringBuilder sb_query = new StringBuilder();
            sb_query.Append("select DISTINCT CLAVE, CLI.STATUS, NOMBRE, RFC, CALLE, NUMINT, NUMEXT, CRUZAMIENTOS, CRUZAMIENTOS2, COLONIA, CODIGO, LOCALIDAD, MUNICIPIO, ESTADO, PAIS, NACIONALIDAD, REFERDIR, TELEFONO, CLASIFIC, FAX, PAG_WEB, CURP, CVE_ZONA, IMPRIR, MAIL, NIVELSEC, ENVIOSILEN, EMAILPRED, DIAREV, DIAPAGO, CON_CREDITO, DIASCRED, LIMCRED, SALDO, LISTA_PREC, CLI.CVE_BITA, ULT_PAGOD, ULT_PAGOM, ULT_PAGOF, DESCUENTO, ULT_VENTAD, ULT_COMPM, FCH_ULTCOM, VENTAS, CVE_VEND, CVE_OBS, TIPO_EMPRESA, MATRIZ, PROSPECTO, CALLE_ENVIO, NUMINT_ENVIO, NUMEXT_ENVIO, CRUZAMIENTOS_ENVIO, CRUZAMIENTOS_ENVIO2, COLONIA_ENVIO, LOCALIDAD_ENVIO, MUNICIPIO_ENVIO, ESTADO_ENVIO, PAIS_ENVIO, CODIGO_ENVIO, CVE_ZONA_ENVIO, REFERENCIA_ENVIO, CUENTA_CONTABLE, ADDENDAF, ADDENDAD, NAMESPACE, METODODEPAGO, NUMCTAPAGO ");
            sb_query.Append(" , CAMPLIB1, CAMPLIB2, CAMPLIB3, CAMPLIB4, CAMPLIB5, CAMPLIB6, CAMPLIB7, CAMPLIB8");
            sb_query.Append(" FROM CLIE" + connection.sufijo.ToString() + " CLI ");
            sb_query.Append(" INNER JOIN CLIE_CLIB" + connection.sufijo.ToString() + " CLIB ON CLIB.CVE_CLIE = CLI.CLAVE ");
            sb_query.Append(" WHERE CLI.STATUS='A' AND CLI.CLAVE NOT IN (SELECT CVE_CLIE FROM BITA" + connection.sufijo.ToString() + " WHERE FECHAHORA < '2014-01-01')");
            conexion = new System.Data.SqlClient.SqlConnection(connection.connectionstring);
            SqlCommand command = new SqlCommand(sb_query.ToString(), conexion);
            command.CommandType = System.Data.CommandType.Text;

            List<Cliente_SAE> salida = new List<Cliente_SAE>();
            Cliente_SAE elemento = new Cliente_SAE();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            EscribirBitacora(Aplicacion, Servicio, Metodo, sb_query.ToString());

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    //salida = dr.GetString(0);
                    while (dr.Read())
                    {

                        elemento = new Cliente_SAE();

                        elemento.clave = dr["CLAVE"].ToString();//CLAVE
                        elemento.status = dr["STATUS"].ToString();//CLI.STATUS
                        elemento.nombre = dr["NOMBRE"].ToString();//NOMBRE
                        elemento.rfc = dr["RFC"].ToString();//RFC
                        elemento.calle = dr["CALLE"].ToString();//CALLE
                        elemento.numint = dr["NUMINT"].ToString();//NUMINT
                        elemento.numext = dr["NUMEXT"].ToString();//NUMEXT
                        elemento.cruzamientos = dr["CRUZAMIENTOS"].ToString();//CRUZAMIENTOS
                        elemento.cruzamientos2 = dr["CRUZAMIENTOS2"].ToString();//CRUZAMIENTOS2
                        elemento.colonia = dr["COLONIA"].ToString();//COLONIA
                        elemento.codigo = dr["CODIGO"].ToString();//CODIGO
                        elemento.localidad = dr["LOCALIDAD"].ToString();//LOCALIDAD
                        elemento.municipio = dr["MUNICIPIO"].ToString();//MUNICIPIO
                        elemento.estado = dr["ESTADO"].ToString();//ESTADO
                        elemento.pais = dr["PAIS"].ToString();//PAIS
                        elemento.nacionalidad = dr["NACIONALIDAD"].ToString();//NACIONALIDAD
                        elemento.referdir = dr["REFERDIR"].ToString();//REFERDIR
                        elemento.telefono = dr["TELEFONO"].ToString();//TELEFONO
                        elemento.clasific = dr["CLASIFIC"].ToString();//CLASIFIC
                        elemento.fax = dr["FAX"].ToString();//FAX
                        elemento.pag_web = dr["PAG_WEB"].ToString();//PAG_WEB
                        elemento.curp = dr["CURP"].ToString();//CURP
                        elemento.cve_zona = dr["CVE_ZONA"].ToString();//CVE_ZONA
                        elemento.imprir = dr["IMPRIR"].ToString();//IMPRIR
                        elemento.mail = dr["MAIL"].ToString();//MAIL
                        elemento.nivelsec = dr["NIVELSEC"].ToString();//NIVELSEC
                        elemento.enviosilen = dr["ENVIOSILEN"].ToString();//ENVIOSILEN
                        elemento.emailpred = dr["EMAILPRED"].ToString();//EMAILPRED
                        elemento.diarev = dr["DIAREV"].ToString();//DIAREV
                        elemento.diapago = dr["DIAPAGO"].ToString();//DIAPAGO
                        elemento.con_credito = dr["CON_CREDITO"].ToString();//CON_CREDITO
                        elemento.dias_cre = dr["DIASCRED"].ToString();//DIASCRED
                        elemento.lim_cred = float.Parse(dr["LIMCRED"].ToString());//LIMCRED
                        elemento.saldo = float.Parse(dr["SALDO"].ToString());//SALDO
                        elemento.lista_prec = 0;//LISTA_PREC
                        elemento.cve_bita = 0;//CLI.CVE_BITA

                        elemento.ult_pagod = dr["ULT_PAGOD"].ToString();//ULT_PAGOD
                        elemento.ult_pagom = dr["ULT_PAGOM"].ToString();//ULT_PAGOM
                        elemento.ult_pagof = dr["ULT_PAGOF"].ToString();//ULT_PAGOF
                        elemento.descuento = dr["DESCUENTO"].ToString();//DESCUENTO
                        elemento.ult_ventad = dr["ULT_VENTAD"].ToString();//ULT_VENTAD
                        elemento.ult_compm = dr["ULT_VENTAD"].ToString();//ULT_COMPM

                        if (dr["FCH_ULTCOM"].ToString().Length > 10)
                        {
                            elemento.fch_ultcom = "";// DateTime.Parse(dr["FCH_ULTCOM"].ToString());//FCH_ULTCOM
                        }


                        elemento.ventas = float.Parse(dr["VENTAS"].ToString());//VENTAS
                        elemento.cve_vend = dr["CVE_VEND"].ToString();//CVE_VEND
                        elemento.cve_obs = int.Parse(dr["CVE_OBS"].ToString());//CVE_OBS
                        elemento.tipo_empresa = dr["TIPO_EMPRESA"].ToString();//TIPO_EMPRESA
                        elemento.matriz = dr["MATRIZ"].ToString();//MATRIZ
                        elemento.prospecto = dr["PROSPECTO"].ToString();//PROSPECTO
                        elemento.calle_envio = dr["CALLE_ENVIO"].ToString();//CALLE_ENVIO
                        elemento.numint_envio = dr["NUMINT_ENVIO"].ToString();//NUMINT_ENVIO
                        elemento.numext_envio = dr["NUMEXT_ENVIO"].ToString();//NUMEXT_ENVIO
                        elemento.cruzamientos_envio = dr["CRUZAMIENTOS_ENVIO"].ToString();//CRUZAMIENTOS_ENVIO
                        elemento.cruzamientos_envio2 = dr["CRUZAMIENTOS_ENVIO2"].ToString();//CRUZAMIENTOS_ENVIO2
                        elemento.colonia_envio = dr["COLONIA_ENVIO"].ToString();//COLONIA_ENVIO
                        elemento.localidad_envio = dr["LOCALIDAD_ENVIO"].ToString();//LOCALIDAD_ENVIO
                        elemento.municipio_envio = dr["MUNICIPIO_ENVIO"].ToString();//MUNICIPIO_ENVIO
                        elemento.estado_envio = dr["ESTADO_ENVIO"].ToString();//ESTADO_ENVIO
                        elemento.pais_envio = dr["PAIS_ENVIO"].ToString();//PAIS_ENVIO
                        elemento.codigo_envio = dr["CODIGO_ENVIO"].ToString();//CODIGO_ENVIO
                        elemento.cve_zona_envio = dr["CVE_ZONA_ENVIO"].ToString();//CVE_ZONA_ENVIO
                        elemento.referencia_envio = dr["REFERENCIA_ENVIO"].ToString();//REFERENCIA_ENVIO
                        elemento.cuenta_contable = dr["CUENTA_CONTABLE"].ToString();//CUENTA_CONTABLE
                        elemento.addendaf = dr["ADDENDAF"].ToString();//ADDENDAF
                        elemento.addendad = dr["ADDENDAD"].ToString();//ADDENDAD
                        elemento.name_space = dr["NAMESPACE"].ToString();//NAMESPACE

                        elemento.camlibre1 = dr["CAMPLIB1"].ToString();
                        elemento.camlibre2 = dr["CAMPLIB2"].ToString();
                        elemento.camlibre3 = dr["CAMPLIB3"].ToString();
                        elemento.camlibre4 = dr["CAMPLIB4"].ToString();
                        elemento.camlibre5 = dr["CAMPLIB5"].ToString();
                        elemento.camlibre6 = dr["CAMPLIB6"].ToString();
                        elemento.camlibre7 = dr["CAMPLIB7"].ToString();
                        elemento.camlibre8 = dr["CAMPLIB8"].ToString();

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

        public List<Cliente_SAE> GetSAECustomers(Conexiones connection, Bitacora lastupdate)
        {
            Metodo = "GetSAECustomers";
            SqlConnection conexion;
            StringBuilder sb_query = new StringBuilder();
            sb_query.Append("select DISTINCT CLAVE, CLI.STATUS, NOMBRE, RFC, CALLE, NUMINT, NUMEXT, CRUZAMIENTOS, CRUZAMIENTOS2, COLONIA, CODIGO, LOCALIDAD, MUNICIPIO, ESTADO, PAIS, NACIONALIDAD, REFERDIR, TELEFONO, CLASIFIC, FAX, PAG_WEB, CURP, CVE_ZONA, IMPRIR, MAIL, NIVELSEC, ENVIOSILEN, EMAILPRED, DIAREV, DIAPAGO, CON_CREDITO, DIASCRED, LIMCRED, SALDO, LISTA_PREC, CLI.CVE_BITA, ULT_PAGOD, ULT_PAGOM, ULT_PAGOF, DESCUENTO, ULT_VENTAD, ULT_COMPM, FCH_ULTCOM, VENTAS, CVE_VEND, CVE_OBS, TIPO_EMPRESA, MATRIZ, PROSPECTO, CALLE_ENVIO, NUMINT_ENVIO, NUMEXT_ENVIO, CRUZAMIENTOS_ENVIO, CRUZAMIENTOS_ENVIO2, COLONIA_ENVIO, LOCALIDAD_ENVIO, MUNICIPIO_ENVIO, ESTADO_ENVIO, PAIS_ENVIO, CODIGO_ENVIO, CVE_ZONA_ENVIO, REFERENCIA_ENVIO, CUENTA_CONTABLE, ADDENDAF, ADDENDAD, NAMESPACE, METODODEPAGO, NUMCTAPAGO ");
            sb_query.Append(" , CAMPLIB1, CAMPLIB2, CAMPLIB3, CAMPLIB4, CAMPLIB5, CAMPLIB6, CAMPLIB7, CAMPLIB8");
            sb_query.Append(" FROM BITA" + connection.sufijo.ToString() + " BITA INNER JOIN CLIE"+ connection.sufijo.ToString() + " CLI ON CLI.CLAVE = BITA.CVE_CLIE ");
            sb_query.Append(" INNER JOIN CLIE_CLIB" + connection.sufijo.ToString() + " CLIB ON CLIB.CVE_CLIE = CLI.CLAVE ");
            sb_query.Append(" WHERE CVE_ACTIVIDAD IN (1,8,12,18) and FECHAHORA >= convert(datetime, '" + lastupdate.FechaHora.Month.ToString() + "/" + lastupdate.FechaHora.Day.ToString() + "/" + lastupdate.FechaHora.Year.ToString() + "', 101)");
            conexion = new System.Data.SqlClient.SqlConnection(connection.connectionstring);
            SqlCommand command = new SqlCommand(sb_query.ToString(), conexion);
            command.CommandType = System.Data.CommandType.Text;

            List<Cliente_SAE> salida = new List<Cliente_SAE>();
            Cliente_SAE elemento = new Cliente_SAE();
            SqlDataReader dr = null;
            command.CommandTimeout = 120;

            EscribirBitacora(Aplicacion, Servicio, Metodo, sb_query.ToString());

            try
            {
                conexion.Open();
                dr = command.ExecuteReader();

                if (dr.HasRows)
                {
                    //salida = dr.GetString(0);
                    while (dr.Read())
                    {

                        elemento = new Cliente_SAE();

                        elemento.clave          = dr["CLAVE"].ToString();//CLAVE
                        elemento.status         = dr["STATUS"].ToString();//CLI.STATUS
                        elemento.nombre         = dr["NOMBRE"].ToString();//NOMBRE
                        elemento.rfc            = dr["RFC"].ToString();//RFC
                        elemento.calle          = dr["CALLE"].ToString();//CALLE
                        elemento.numint         = dr["NUMINT"].ToString();//NUMINT
                        elemento.numext         = dr["NUMEXT"].ToString();//NUMEXT
                        elemento.cruzamientos   = dr["CRUZAMIENTOS"].ToString();//CRUZAMIENTOS
                        elemento.cruzamientos2  = dr["CRUZAMIENTOS2"].ToString();//CRUZAMIENTOS2
                        elemento.colonia        = dr["COLONIA"].ToString();//COLONIA
                        elemento.codigo         = dr["CODIGO"].ToString();//CODIGO
                        elemento.localidad      = dr["LOCALIDAD"].ToString();//LOCALIDAD
                        elemento.municipio      = dr["MUNICIPIO"].ToString();//MUNICIPIO
                        elemento.estado         = dr["ESTADO"].ToString();//ESTADO
                        elemento.pais           = dr["PAIS"].ToString();//PAIS
                        elemento.nacionalidad   = dr["NACIONALIDAD"].ToString();//NACIONALIDAD
                        elemento.referdir       = dr["REFERDIR"].ToString();//REFERDIR
                        elemento.telefono       = dr["TELEFONO"].ToString();//TELEFONO
                        elemento.clasific       = dr["CLASIFIC"].ToString();//CLASIFIC
                        elemento.fax            = dr["FAX"].ToString();//FAX
                        elemento.pag_web        = dr["PAG_WEB"].ToString();//PAG_WEB
                        elemento.curp           = dr["CURP"].ToString();//CURP
                        elemento.cve_zona       = dr["CVE_ZONA"].ToString();//CVE_ZONA
                        elemento.imprir         = dr["IMPRIR"].ToString();//IMPRIR
                        elemento.mail           = dr["MAIL"].ToString();//MAIL
                        elemento.nivelsec       = dr["NIVELSEC"].ToString();//NIVELSEC
                        elemento.enviosilen     = dr["ENVIOSILEN"].ToString();//ENVIOSILEN
                        elemento.emailpred      = dr["EMAILPRED"].ToString();//EMAILPRED
                        elemento.diarev         = dr["DIAREV"].ToString();//DIAREV
                        elemento.diapago        = dr["DIAPAGO"].ToString();//DIAPAGO
                        elemento.con_credito    = dr["CON_CREDITO"].ToString();//CON_CREDITO
                        elemento.dias_cre       = dr["DIASCRED"].ToString();//DIASCRED
                        elemento.lim_cred       = float.Parse(dr["LIMCRED"].ToString());//LIMCRED
                        elemento.saldo          = float.Parse(dr["SALDO"].ToString());//SALDO
                        elemento.lista_prec     = 0;//LISTA_PREC
                        elemento.cve_bita       = 0;//CLI.CVE_BITA

                        elemento.ult_pagod      = dr["ULT_PAGOD"].ToString();//ULT_PAGOD
                        elemento.ult_pagom      = dr["ULT_PAGOM"].ToString();//ULT_PAGOM
                        elemento.ult_pagof      = dr["ULT_PAGOF"].ToString();//ULT_PAGOF
                        elemento.descuento      = dr["DESCUENTO"].ToString();//DESCUENTO
                        elemento.ult_ventad     = dr["ULT_VENTAD"].ToString();//ULT_VENTAD
                        elemento.ult_compm      = dr["ULT_VENTAD"].ToString();//ULT_COMPM

                        if (dr["FCH_ULTCOM"].ToString().Length > 10)
                        {
                            elemento.fch_ultcom = ""; 
                            //elemento.fch_ultcom = DateTime.Parse(dr["FCH_ULTCOM"].ToString());//FCH_ULTCOM
                        }

                        
                        elemento.ventas         = float.Parse(dr["VENTAS"].ToString());//VENTAS
                        elemento.cve_vend       = dr["CVE_VEND"].ToString();//CVE_VEND
                        elemento.cve_obs        = int.Parse(dr["CVE_OBS"].ToString());//CVE_OBS
                        elemento.tipo_empresa   = dr["TIPO_EMPRESA"].ToString();//TIPO_EMPRESA
                        elemento.matriz         = dr["MATRIZ"].ToString();//MATRIZ
                        elemento.prospecto      = dr["PROSPECTO"].ToString();//PROSPECTO
                        elemento.calle_envio    = dr["CALLE_ENVIO"].ToString();//CALLE_ENVIO
                        elemento.numint_envio   = dr["NUMINT_ENVIO"].ToString();//NUMINT_ENVIO
                        elemento.numext_envio   = dr["NUMEXT_ENVIO"].ToString();//NUMEXT_ENVIO
                        elemento.cruzamientos_envio = dr["CRUZAMIENTOS_ENVIO"].ToString();//CRUZAMIENTOS_ENVIO
                        elemento.cruzamientos_envio2 = dr["CRUZAMIENTOS_ENVIO2"].ToString();//CRUZAMIENTOS_ENVIO2
                        elemento.colonia_envio  = dr["COLONIA_ENVIO"].ToString();//COLONIA_ENVIO
                        elemento.localidad_envio = dr["LOCALIDAD_ENVIO"].ToString();//LOCALIDAD_ENVIO
                        elemento.municipio_envio = dr["MUNICIPIO_ENVIO"].ToString();//MUNICIPIO_ENVIO
                        elemento.estado_envio   = dr["ESTADO_ENVIO"].ToString();//ESTADO_ENVIO
                        elemento.pais_envio     = dr["PAIS_ENVIO"].ToString();//PAIS_ENVIO
                        elemento.codigo_envio   = dr["CODIGO_ENVIO"].ToString();//CODIGO_ENVIO
                        elemento.cve_zona_envio = dr["CVE_ZONA_ENVIO"].ToString();//CVE_ZONA_ENVIO
                        elemento.referencia_envio = dr["REFERENCIA_ENVIO"].ToString();//REFERENCIA_ENVIO
                        elemento.cuenta_contable = dr["CUENTA_CONTABLE"].ToString();//CUENTA_CONTABLE
                        elemento.addendaf       = dr["ADDENDAF"].ToString();//ADDENDAF
                        elemento.addendad       = dr["ADDENDAD"].ToString();//ADDENDAD
                        elemento.name_space     = dr["NAMESPACE"].ToString();//NAMESPACE

                        elemento.camlibre1      = dr["CAMPLIB1"].ToString();
                        elemento.camlibre2      = dr["CAMPLIB2"].ToString();
                        elemento.camlibre3      = dr["CAMPLIB3"].ToString();
                        elemento.camlibre4      = dr["CAMPLIB4"].ToString();
                        elemento.camlibre5      = dr["CAMPLIB5"].ToString();
                        elemento.camlibre6      = dr["CAMPLIB6"].ToString();
                        elemento.camlibre7      = dr["CAMPLIB7"].ToString();
                        elemento.camlibre8      = dr["CAMPLIB8"].ToString();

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


        public bool Inserta_CLIE(Cliente_SAE aspelclientes,string cveciudad,int idbitacora)
        {
            Metodo = "Inserta_CLIE";
            SqlConnection conexion;
            

            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("INSERTA_CLIE", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@CLAVE", aspelclientes.clave.Trim());
            command.Parameters.AddWithValue("@STATUS", aspelclientes.status);
            command.Parameters.AddWithValue("@NOMBRE", aspelclientes.nombre);
            command.Parameters.AddWithValue("@RFC", aspelclientes.rfc);
            command.Parameters.AddWithValue("@CALLE", aspelclientes.calle);
            command.Parameters.AddWithValue("@NUMINT", aspelclientes.numint);
            command.Parameters.AddWithValue("@NUMEXT", aspelclientes.numext);
            command.Parameters.AddWithValue("@CRUZAMIENTOS", aspelclientes.cruzamientos);
            command.Parameters.AddWithValue("@CRUZAMIENTOS2", aspelclientes.cruzamientos2);
            command.Parameters.AddWithValue("@COLONIA", aspelclientes.colonia);
            command.Parameters.AddWithValue("@CODIGO", aspelclientes.codigo);
            command.Parameters.AddWithValue("@LOCALIDAD", aspelclientes.localidad);
            command.Parameters.AddWithValue("@MUNICIPIO", aspelclientes.municipio);
            command.Parameters.AddWithValue("@ESTADO", aspelclientes.estado);
            command.Parameters.AddWithValue("@PAIS", aspelclientes.pais);
            command.Parameters.AddWithValue("@NACIONALIDAD", aspelclientes.nacionalidad);
            command.Parameters.AddWithValue("@REFERDIR", aspelclientes.referdir);
            command.Parameters.AddWithValue("@TELEFONO", aspelclientes.telefono);
            command.Parameters.AddWithValue("@CLASIFIC", aspelclientes.clasific);
            command.Parameters.AddWithValue("@FAX", aspelclientes.fax);
            command.Parameters.AddWithValue("@PAG_WEB", aspelclientes.pag_web);
            command.Parameters.AddWithValue("@CURP", aspelclientes.curp);
            command.Parameters.AddWithValue("@CVE_ZONA", aspelclientes.cve_zona);
            command.Parameters.AddWithValue("@IMPRIR", aspelclientes.imprir);
            command.Parameters.AddWithValue("@MAIL", aspelclientes.mail);
            command.Parameters.AddWithValue("@NIVELSEC", aspelclientes.nivelsec);
            command.Parameters.AddWithValue("@ENVIOSILEN", aspelclientes.enviosilen);
            command.Parameters.AddWithValue("@EMAILPRED", aspelclientes.emailpred);
            command.Parameters.AddWithValue("@DIAREV", aspelclientes.diarev);
            command.Parameters.AddWithValue("@DIAPAGO", aspelclientes.diapago);
            command.Parameters.AddWithValue("@CON_CREDITO", aspelclientes.con_credito);
            command.Parameters.AddWithValue("@DIASCRED", aspelclientes.dias_cred);
            command.Parameters.AddWithValue("@LIMCRED", aspelclientes.lim_cred);
            command.Parameters.AddWithValue("@SALDO", aspelclientes.saldo);
            command.Parameters.AddWithValue("@LISTA_PREC", aspelclientes.lista_prec);
            command.Parameters.AddWithValue("@CVE_BITA", aspelclientes.cve_bita);
            command.Parameters.AddWithValue("@ULT_PAGOD", aspelclientes.ult_pagod);
            command.Parameters.AddWithValue("@ULT_PAGOM", aspelclientes.ult_pagom);
            command.Parameters.AddWithValue("@ULT_PAGOF", "");
            command.Parameters.AddWithValue("@DESCUENTO", aspelclientes.descuento);
            command.Parameters.AddWithValue("@ULT_VENTAD", aspelclientes.ult_ventad);
            //command.Parameters.AddWithValue("@ULT_COMPM", aspelclientes.ult_compm);

            command.Parameters.AddWithValue("@ULT_COMPM", 0);
            command.Parameters.AddWithValue("@FCH_ULTCOM", "");

            command.Parameters.AddWithValue("@VENTAS", aspelclientes.ventas);
            command.Parameters.AddWithValue("@CVE_VEND", aspelclientes.cve_vend);
            command.Parameters.AddWithValue("@CVE_OBS", aspelclientes.cve_obs);
            command.Parameters.AddWithValue("@TIPO_EMPRESA", aspelclientes.tipo_empresa);
            command.Parameters.AddWithValue("@MATRIZ", aspelclientes.matriz);
            command.Parameters.AddWithValue("@PROSPECTO", aspelclientes.prospecto);
            command.Parameters.AddWithValue("@CALLE_ENVIO", aspelclientes.calle_envio);
            command.Parameters.AddWithValue("@NUMINT_ENVIO", aspelclientes.numint_envio);
            command.Parameters.AddWithValue("@NUMEXT_ENVIO", aspelclientes.numext_envio);
            command.Parameters.AddWithValue("@CRUZAMIENTOS_ENVIO", aspelclientes.cruzamientos_envio);
            command.Parameters.AddWithValue("@CRUZAMIENTOS_ENVIO2", aspelclientes.cruzamientos_envio2);
            command.Parameters.AddWithValue("@COLONIA_ENVIO", aspelclientes.colonia_envio);
            command.Parameters.AddWithValue("@LOCALIDAD_ENVIO", aspelclientes.localidad_envio);
            command.Parameters.AddWithValue("@MUNICIPIO_ENVIO", aspelclientes.municipio_envio);
            command.Parameters.AddWithValue("@ESTADO_ENVIO", aspelclientes.estado_envio);
            command.Parameters.AddWithValue("@PAIS_ENVIO", aspelclientes.pais_envio);
            command.Parameters.AddWithValue("@CODIGO_ENVIO", aspelclientes.codigo_envio);
            command.Parameters.AddWithValue("@CVE_ZONA_ENVIO", aspelclientes.cve_zona_envio);
            command.Parameters.AddWithValue("@REFERENCIA_ENVIO", aspelclientes.referencia_envio);
            command.Parameters.AddWithValue("@CUENTA_CONTABLE", aspelclientes.cuenta_contable);

            command.Parameters.AddWithValue("@CveCiudad", cveciudad);
            command.Parameters.AddWithValue("@IdBitacora", idbitacora);


            bool salida = false;

            try
            {
                conexion.Open();
                command.ExecuteNonQuery();
                salida = true;
            }
            catch (Exception ex)
            {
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

        public List<PedidoViaje> BuscaRemision(string Remision)
        {
            Metodo = "BuscaRemisiones";
            SqlConnection conexion;
            conexion = new System.Data.SqlClient.SqlConnection(this.ConnectionString);
            SqlCommand command = new SqlCommand("BuscaRemision", conexion);
            command.CommandType = System.Data.CommandType.StoredProcedure;
            command.Parameters.AddWithValue("@Remision", Remision);

            List<PedidoViaje> salida = new List<PedidoViaje>();
            PedidoViaje elemento = new PedidoViaje();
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
                        elemento = new PedidoViaje();
                        elemento.IDViaje = int.Parse(dr["IdViaje"].ToString());
                        elemento.IDPedido = int.Parse(dr["IdPedido"].ToString());
                        elemento.Remision = dr["Remision"].ToString();
                        elemento.factura = dr["Factura"].ToString();
                        elemento.FechaInicio = DateTime.Parse(dr["FechaPedido"].ToString());
                        elemento.NombreCliente = dr["Cliente"].ToString();
                        elemento.NombreObra = dr["Obra"].ToString();
                        elemento.Producto = dr["Producto"].ToString();
                        elemento.Volumen = dr["Volumen"].ToString();

                        salida.Add(elemento);
                    }
                }

            }
            catch (Exception ex)
            {
                //if (conexion.State == ConnectionState.Open) conexion.Close();
                BitError = new BitacoraErrores();
                BitError.EscribirBitacora(Aplicacion, Servicio, Metodo, ex.Message.ToString());
            }
            finally
            {
                if ((dr != null) && (!dr.IsClosed)) { dr.Close(); }
                if (command != null) { command.Dispose(); }
                //if (conexion.State == System.Data.ConnectionState.Open) conexion.Close();
                if (conexion != null) { conexion.Dispose(); }

            }

            return salida;
        }

    }
}
