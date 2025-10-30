using System;

namespace SaeSync.Entity
{
    public class Bitacora
    {
        public int IdBitacora { set; get; }
        public int CveBitacora { set; get; }
        public string CveCliente { set; get; }
        public string CveCampania { set; get; }
        public string CveActividad { set; get; }
        public DateTime FechaHora { set; get; }
        public int? CveUsuario { set; get; }
        public string Observaciones { set; get; }
        public string Estatus { set; get; }
        public string NomUsuario { set; get; }

        // Campos Sistema de Pedidos
        public int IdCliente { set; get; }
        public string CveCiudad { set; get; }

    }
}
