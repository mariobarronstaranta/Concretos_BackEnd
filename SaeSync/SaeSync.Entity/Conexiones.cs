using System;

namespace SaeSync.Entity
{
    public class Conexiones
    {
        public int IdConexion { set; get; }
        public string server { set; get; }
        public string database { set; get; }
        public string user { set; get; }
        public string password { set; get; }
        public string CveCiudad { set; get; }
        public string sufijo { set; get; }
        public DateTime FechaModificacion { set; get; }
        public string connectionstring { set; get; }
    }
}
