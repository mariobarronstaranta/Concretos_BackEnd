using System.Collections.Generic;


namespace SaeSync.Entity
{
    public class SyncData 
    {
        public string CveCiudad  { get;set;}
        public Bitacora bitacora { get; set; }
        public Conexiones conexion { get; set; }
        public List<Bitacora> datosafectads { get; set; }
        public List<Cliente_SAE> clientes { get; set; }
    }
}