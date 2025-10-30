using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SaeSync.Entity
{
    public class XMLUbicacion
    {
        public string TotalDistRec { set; get; }

        //Datos de control

        public int IDPedido { set; get; }
        public int IDViaje { set; get; }
        public int IDProducto { set; get; }
        public string RemisionSP { set; get; }
        public string RemisionNombre { set; get; }

        //Datos del Origen Del Viaje
        public string RFCRemitenteDestinatario { set; get; }
        public string NombreRemitenteDestinatario { set; get; }
        public string FechaHoraSalidaLlegada { set; get; }
        public string CalleOrigen { set; get; }
        public string NumeroExteriorOrigen { set; get; }
        public string NumeroInteriorOrigen { set; get; }
        public string ColoniaOrigen { set; get; }
        public string LocalidadOrigen { set; get; }
        public string ReferenciaOrigen { set; get; }
        public string MunicipioOrigen { set; get; }
        public string EstadoOrigen { set; get; }
        public string CodigoPostalOrigen { set; get; }

        //Daos de seccion mercancias
        public string PesoBrutoTotal { set; get; }
        public string UnidadPeso { set; get; }
        public string NumTotalMercancias { set; get; }
        public string Descripcion { set; get; }
        public string Cantidad { set; get; }
        public string ClaveUnidad { set; get; }
        public string PesoEnKg { set; get; }

        //Seccion Destino
        public string RFCRemitenteDestinatarioDesino { set; get; }
        public string NombreRemitenteDestinatarioDestino { set; get; }
        public string FechaHoraSalidaLlegadaDestino { set; get; }
        public string CalleDestino { set; get; }
        public string NumeroExteriorDesino { set; get; }
        public string NumeroInteriorDestino { set; get; }
        public string ColoniaDestino { set; get; }
        public string LocalidadDestino { set; get; }
        public string ReferenciaDestino{ set; get; }
        public string MunicipioDestino{ set; get; }
        public string EstadoDestino { set; get; }
        public string CodigoPostalDestino { set; get; }
        public string CveCliente { set; get; }

        //Elementos de Control
        public string Ciudad { set; get; }
    }
}
