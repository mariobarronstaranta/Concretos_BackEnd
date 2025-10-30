//using SaeSync.Entity;
using SaeSync.Entity;
using System;
using System.Collections.Generic;

namespace SaeSync.DataAceess
{
   public interface IDAO
    {
       void InsertaBitacora(string Aplicacion, string Modulo, string Funcion, string Error);
       void EscribirBitacora(string Aplicacion, string Modulo, string Funcion, string Error);
       List<Conexiones> GetConnections(string CveCiudad);
       List<Bitacora> GetLastSycCustomerList();
       List<Bitacora> GetLogSAE(Conexiones connection, Bitacora lastupdate);
       List<Cliente_SAE> GetSAECustomers(Conexiones connection, Bitacora lastupdate);
       int InsertaBitacora(string CveCiudad, DateTime FechaSincronizacion, bool EstatusClientes, bool EstatusProductos);
       void InsertaBitacora_Sae(int CVE_BITA, string CVE_CLIE, string CVE_CAMPANIA, string CVE_ACTIVIDAD, DateTime FECHAHORA, int CVE_USUARIO, string OBSERVACIONES, string STATUS, string NOM_USUARIO, string CVECIUDAD, int IdBitacora);
       bool Inserta_CLIE(Cliente_SAE aspelclientes, string cveciudad, int idbitacora);
       List<Cliente_SAE> GetNewSAECustomers(Conexiones connection);
    }
}
