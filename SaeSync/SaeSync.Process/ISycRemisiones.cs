using SaeSync.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SaeSync.Process
{
    public interface ISycRemisiones
    {
        void EscribirBitacora(string Aplicacion, string Modulo, string Funcion, string Error);
        List<Conexiones> GetConnectionList(string cveciudad);
        bool SincronizaRemisiones();
        bool INSERT_PARFACTC0X(string cveciduad, PARFACT0X elemento);
        bool INSERT_FACTC0X(string cveciduad, FACT0X elemento);
        List<FACT0X> BUSCA_REMISIONES_HEADER();
        List<PARFACT0X> BUSCA_REMISIONES_DETALLE();
        List<Ciudad> Obtener_Ciudades();
        List<Planta> Obtener_Plantas_Ciudad(string CveCiudad);
    }
}
