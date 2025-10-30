using SaeSync.Entity;
using System.Collections.Generic;

namespace SaeSync.Process
{
    public interface ISyncCustomer
    {
        List<customer> GetCustomersSyncCB3(string CveCiudad);
        List<Bitacora> GetLastSycCustomerList();
        List<Conexiones> GetConnectionList(string cveciudad);
        List<Bitacora> GetLogSAE(Conexiones connection, Bitacora lastupdate);
        List<Cliente_SAE> GetSAECustomers(Conexiones connection, Bitacora lastupdate);
        List<SyncData> ProcessSync();
        List<Cliente_SAE> GetNewSAECustomers(Conexiones connection);
        List<SyncData> ProcessSync_NewCustomers();
        void EscribirBitacora(string Aplicacion, string Modulo, string Funcion, string Error);
    }
}
