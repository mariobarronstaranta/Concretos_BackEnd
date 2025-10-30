using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SaeSync.Entity
{
    public class Remisiones
    {
        int ClienteId { get; set; }
        string IDClienteSAE { get; set; }
        int IDPedido { get; set; }
        float CargaViaje { get; set; }
        int IDPlanta { get; set; }
        string NombrePlantaViaje { get; set; }
        int IDUnidad { get; set; }
        string NombreUnidad { get; set; }
        int IDOperador { get; set; }
        string NombreOperador { get; set; }
        int IDEstatusViaje { get; set; }
        string NombreEstatus { get; set; }
        string FechaInicio { get; set; }
        string HoraInicio { get; set; }
        string HoraFin { get; set; }
        string IDObra { get; set; }
        string NombreObra { get; set; }
        string NombreCliente { get; set; }
        string IDUso { get; set; }
        string NombreUso { get; set; }
        string IDProducto { get; set; }
        string NombreProducto { get; set; }
        string Remision { get; set; }
        string CveCiudad { get; set; }
        string NombreVendedor { get; set; }
    }
}
