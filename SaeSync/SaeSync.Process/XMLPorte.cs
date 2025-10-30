using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SaeSync.Entity;
using SaeSync.DataAceess;

namespace SaeSync.Process
{
    public class XMLPorte
    {

        public List<XMLUbicacion> DATOS_CP_Ciudad_Planta(string CveCiudad, int IdPlanta)
        {
            DAOSYNC dataaccess = new DAOSYNC();
            List<XMLUbicacion> salida = new List<XMLUbicacion>();
            salida = dataaccess.DATOS_CP_Ciudad_Planta(CveCiudad, IdPlanta);
            return salida;
        }

        public List<XMLUbicacion> DATOS_CP()
        {
            DAOSYNC dataaccess = new DAOSYNC();
            List<XMLUbicacion> salida = new List<XMLUbicacion>();
            salida = dataaccess.DATOS_CP();
            return salida;
        }

        public string ObtenerNombreArchivo(string numremision,string ciudad)
        {
            string Archivo = string.Empty;

            string month = string.Empty;
            string year = DateTime.Now.Year.ToString();
            string day = DateTime.Now.Day.ToString();
            if (day.Length == 1)
            {
                day = "0" + day;
            }

            int mes = DateTime.Now.Month;

            switch (mes)
            {
                case 1:
                    month = "ENERO";
                    break;
                case 2:
                    month = "FEBRERO";
                    break;
                case 3:
                    month = "MARZO";
                    break;
                case 4:
                    month = "ABRIL";
                    break;
                case 5:
                    month = "MAYO";
                    break;
                case 6:
                    month = "JUNIO";
                    break;
                case 7:
                    month = "JULIO";
                    break;
                case 8:
                    month = "AGOSTO";
                    break;
                case 9:
                    month = "SEPTIEMBRE";
                    break;
                case 10:
                    month = "OCTUBRE";
                    break;
                case 11:
                    month = "NOVIEMBRE";
                    break;
                case 12:
                    month = "DICIEMBRE";
                    break;

            }


            Archivo = "C:\\Concretec\\CPorte\\" + ciudad + "\\" + year + "\\" + month + "\\" + day + "\\" + numremision + ".xml";
            return Archivo;
        }

        public void GeneraArchivo(StringBuilder Contenido, string numremision,string ciudad)
        {
            string nomarchivo = ObtenerNombreArchivo(numremision, ciudad);
            string strLogMessage = string.Empty;
            string strLogFile = nomarchivo;

            //Aqui hay que validar si existe el archivo
            //Solo en caso de que no exista se continua con el proceso
            if (!File.Exists(nomarchivo))
            {
                
                StreamWriter swLog;
                strLogMessage = Contenido.ToString();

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
            }

            

            
        }

        public StringBuilder GeneraString(XMLUbicacion ubicaciones)
        {
            string salida = string.Empty;
            string fechahorasalidaorigen = string.Empty;
            string fechahorasalidasalida = string.Empty;
            StringBuilder sbXML = new StringBuilder();

            string month = DateTime.Now.Month.ToString();
            string year = DateTime.Now.Year.ToString();
            string day = DateTime.Now.Day.ToString();

            string hour = DateTime.Now.Hour.ToString();
            string minute = DateTime.Now.Minute.ToString();
            string second = DateTime.Now.Second.ToString();

            if (day.Length == 1)
            {
                day = "0" + day;
            }

            if (month.Length == 1)
            {
                month = "0" + month;
            }

            if (hour.Length == 1)
            {
                hour = "0" + hour;
            }

            if (minute.Length == 1)
            {
                minute = "0" + minute;
            }

            if (second.Length == 1)
            {
                second = "0" + second;
            }

            fechahorasalidasalida = year + "-" + month + "-" + day + "T" + "23:59:00";
            fechahorasalidaorigen = year + "-" + month + "-" + day;
            fechahorasalidaorigen = fechahorasalidaorigen + "T";
            fechahorasalidaorigen = fechahorasalidaorigen + hour + ":" + minute + ":" + second;

            //sbXML.Append("");
            sbXML.Append("<?xml version=" + '\u0022' + "1.0" + '\u0022' + "?>");
            sbXML.Append("<Complemento>");
            sbXML.Append("<cartaporte20:CartaPorte xmlns:cartaporte20=" + '\u0022' + "http://www.sat.gob.mx/CartaPorte20" + '\u0022' + " Version =" + '\u0022' + "2.0" + '\u0022' + " TranspInternac =" + '\u0022' + "No" + '\u0022' + " EntradaSalidaMerc=" + '\u0022' + '\u0022' +   " PaisOrigenDestino="+ '\u0022' + '\u0022' + " ViaEntradaSalida=" + '\u0022'  + '\u0022'  + " TotalDistRec=" + '\u0022' + ubicaciones.TotalDistRec + '\u0022' +">");

            //Nodo Ubicaciones
            sbXML.Append("<cartaporte20:Ubicaciones>");
                //Ubicacion Origen
                sbXML.Append("<cartaporte20:Ubicacion TipoUbicacion=" + '\u0022' + "Origen" + '\u0022' + " IDUbicacion =" + '\u0022' + "000001" + '\u0022' + " RFCRemitenteDestinatario=" + '\u0022'+  "CTM0108174U4" + '\u0022'  + " NombreRemitenteDestinatario=" + '\u0022'  + "CONCRETOS TECNICOS DE MEXICO, S.A.DE C.V" + '\u0022'  + " NumRegIdTrib=" + '\u0022' + '\u0022' + "   ResidenciaFiscal=" + '\u0022' + '\u0022' + "   NumEstacion=" + '\u0022' + '\u0022' + "   NombreEstacion=" + '\u0022' + '\u0022' + "   NavegacionTrafico=" + '\u0022' + '\u0022' + "   FechaHoraSalidaLlegada=" + '\u0022' + fechahorasalidaorigen + '\u0022' + " TipoEstacion=" + '\u0022' + '\u0022' + "   DistanciaRecorrida=" + '\u0022' + "" + '\u0022' + ">");
                    sbXML.Append("<cartaporte20:Domicilio Calle=" + '\u0022' + ubicaciones.CalleOrigen + '\u0022' +" NumeroExterior=" + '\u0022' + ubicaciones.NumeroExteriorOrigen + '\u0022' +" NumeroInterior=" + '\u0022' + '\u0022' + " Colonia=" + '\u0022' + '\u0022' + " Localidad=" + '\u0022' + ubicaciones.LocalidadOrigen + '\u0022' + " Referencia=" + '\u0022' + '\u0022' + " Municipio=" + '\u0022' + ubicaciones.MunicipioOrigen + '\u0022' + " Estado=" + '\u0022'+ ubicaciones.EstadoOrigen + '\u0022' + " Pais=" + '\u0022' + "MEX" + '\u0022' + " CodigoPostal=" + '\u0022' + ubicaciones.CodigoPostalOrigen + '\u0022' + "/>");
                sbXML.Append("</cartaporte20:Ubicacion>");
                // Ubicacion Destino
                sbXML.Append("<cartaporte20:Ubicacion TipoUbicacion=" + '\u0022' + "Destino" + '\u0022' +" IDUbicacion="+ '\u0022' + "000002" + '\u0022' + " RFCRemitenteDestinatario=" + '\u0022' + ubicaciones.RFCRemitenteDestinatario + '\u0022' + " NombreRemitenteDestinatario=" + '\u0022' + ubicaciones.NombreRemitenteDestinatario + '\u0022' + " NumRegIdTrib=" + '\u0022' + '\u0022' + " ResidenciaFiscal=" + '\u0022' + '\u0022' + " NumEstacion=" + '\u0022' + '\u0022' + " NombreEstacion="+ '\u0022'+ '\u0022'+ " NavegacionTrafico=" + '\u0022' + '\u0022' + " FechaHoraSalidaLlegada=" + '\u0022' + fechahorasalidasalida + '\u0022' + " TipoEstacion=" + '\u0022'+ '\u0022' + " DistanciaRecorrida=" + '\u0022' + ubicaciones.TotalDistRec + '\u0022' +">");
                sbXML.Append("<cartaporte20:Domicilio Calle=" + '\u0022' + '\u0022' + " NumeroExterior=" + '\u0022' + '\u0022' + " NumeroInterior=" + '\u0022' + '\u0022' + " Colonia=" + '\u0022' + '\u0022' + " Localidad=" + '\u0022' + '\u0022' + " Referencia="+ '\u0022' +  ubicaciones.ReferenciaDestino   +'\u0022' + " Municipio=" + '\u0022' +  '\u0022' + " Estado="+ '\u0022' + ubicaciones.EstadoDestino + '\u0022' +" Pais=" + '\u0022' + "MEX" + '\u0022' + " CodigoPostal=" + '\u0022' + ubicaciones.CodigoPostalDestino + '\u0022' +"/>");
                sbXML.Append("</cartaporte20:Ubicacion>");

            sbXML.Append("</cartaporte20:Ubicaciones>");

            //Nodo Mercancias
            sbXML.Append("<cartaporte20:Mercancias PesoBrutoTotal=" + '\u0022' + ubicaciones.PesoBrutoTotal + '\u0022' + " UnidadPeso=" + '\u0022' + "MTQ" + '\u0022' + " PesoNetoTotal="+ '\u0022' + '\u0022' + " NumTotalMercancias=" + '\u0022' + "1"+ '\u0022' + " CargoPorTasacion=" + '\u0022' + '\u0022' + ">");

                sbXML.Append("<cartaporte20:Mercancia BienesTransp=" + '\u0022' + "30111500" + '\u0022' + " ClaveSTCC=" + '\u0022' + '\u0022' + " Descripcion=" + '\u0022' + ubicaciones.Descripcion + '\u0022' + " Cantidad =" + '\u0022' + ubicaciones.Cantidad + '\u0022'  + " ClaveUnidad=" + '\u0022'  + "MTQ" + '\u0022' + " Unidad=" + '\u0022' + '\u0022' + "  Dimensiones=" + '\u0022' + '\u0022' + "  MaterialPeligroso=" + '\u0022' + '\u0022' + "  CveMaterialPeligroso=" + '\u0022' + '\u0022' + "  Embalaje=" + '\u0022' + '\u0022' + "  DescripEmbalaje=" + '\u0022' + '\u0022' + "  PesoEnKg=" + '\u0022' + ubicaciones.PesoEnKg + '\u0022' + " ValorMercancia=" + '\u0022' + '\u0022' + "  Moneda=" + '\u0022' + '\u0022' + "  FraccionArancelaria=" + '\u0022' + '\u0022' + "  UUIDComercioExt=" + '\u0022' + '\u0022' + " >");
                    sbXML.Append("<cartaporte20:DetalleMercancia UnidadPesoMerc=" + '\u0022' + '\u0022' + " PesoBruto=" + '\u0022' + '\u0022' + "  PesoNeto=" + '\u0022' + '\u0022' + "  PesoTara=" + '\u0022' + '\u0022' + "  NumPiezas=" + '\u0022' + '\u0022' + " />");
                sbXML.Append("</cartaporte20:Mercancia>");

                sbXML.Append("<cartaporte20:Autotransporte PermSCT=" + '\u0022' + '\u0022' + "  NumPermisoSCT=" + '\u0022' + '\u0022' + " >");
                    sbXML.Append("<cartaporte20:IdentificacionVehicular ConfigVehicular=" + '\u0022' + '\u0022' + "  PlacaVM=" + '\u0022' + '\u0022' + "  AnioModeloVM=" + '\u0022' + '\u0022' + " />");
                    sbXML.Append("<cartaporte20:Seguros AseguraRespCivil=" + '\u0022' + '\u0022' + "  PolizaRespCivil=" + '\u0022' + '\u0022' + "  AseguraMedAmbiente=" + '\u0022' + '\u0022' + "  PolizaMedAmbiente=" + '\u0022' + '\u0022' + "  AseguraCarga=" + '\u0022' + '\u0022' + "  PolizaCarga=" + '\u0022' + '\u0022' + "  PrimaSeguro=" + '\u0022' + '\u0022' + " />");
                    sbXML.Append("<cartaporte20:Remolques>");
                    sbXML.Append("</cartaporte20:Remolques>");
                sbXML.Append("</cartaporte20:Autotransporte>");

                sbXML.Append("<cartaporte20:TransporteMaritimo PermSCT=" + '\u0022' + '\u0022' + "  NumPermisoSCT=" + '\u0022' + '\u0022' + "  NombreAseg=" + '\u0022' + '\u0022' + "  NumPolizaSeguro=" + '\u0022' + '\u0022' + "  TipoEmbarcacion=" + '\u0022' + '\u0022' + "  Matricula=" + '\u0022' + '\u0022' + "  NumeroOMI=" + '\u0022' + '\u0022' + "  AnioEmbarcacion=" + '\u0022' + '\u0022' + "  NombreEmbarc=" + '\u0022' + '\u0022' + "  NacionalidadEmbarc=" + '\u0022' + '\u0022' + "  UnidadesDeArqBruto=" + '\u0022' + '\u0022' + "  TipoCarga=" + '\u0022' + '\u0022' + " NumCertITC=" + '\u0022' + '\u0022' + " Eslora=" + '\u0022' + '\u0022' + " Manga=" + '\u0022' + '\u0022' + " Calado=" + '\u0022' + '\u0022' + "  LineaNaviera=" + '\u0022' + '\u0022' + " NombreAgenteNaviero=" + '\u0022' + '\u0022' + "  NumAutorizacionNaviero=" + '\u0022' + '\u0022' + "  NumViaje=" + '\u0022' + '\u0022' + "  NumConocEmbarc=" + '\u0022' + '\u0022' + ">");
                sbXML.Append("</cartaporte20:TransporteMaritimo>");
                sbXML.Append("<cartaporte20:TransporteAereo PermSCT=" + '\u0022' + '\u0022' + " NumPermisoSCT=" + '\u0022' + '\u0022' + " MatriculaAeronave=" + '\u0022' + '\u0022' + " NombreAseg=" + '\u0022' + '\u0022' + " NumPolizaSeguro=" + '\u0022' + '\u0022' + " NumeroGuia=" + '\u0022' + '\u0022' + " LugarContrato=" + '\u0022' + '\u0022' + " CodigoTransportista=" + '\u0022' + '\u0022' + " RFCEmbarcador=" + '\u0022' + '\u0022' + " NumRegIdTribEmbarc=" + '\u0022' + '\u0022' + " ResidenciaFiscalEmbarc=" + '\u0022' + '\u0022' + " NombreEmbarcador=" + '\u0022' + '\u0022' + "/>");
                sbXML.Append("<cartaporte20:TransporteFerroviario TipoDeServicio=" + '\u0022' + '\u0022' + " TipoDeTrafico=" + '\u0022' + '\u0022' + " NombreAseg=" + '\u0022' + '\u0022' + " NumPolizaSeguro=" + '\u0022' + '\u0022' + ">");
                sbXML.Append("</cartaporte20:TransporteFerroviario>");
                
            sbXML.Append("</cartaporte20:Mercancias>");

            //Termina Nodo Mercancias

            //Nodo Figura Transporte
            sbXML.Append("<cartaporte20:FiguraTransporte>");
            sbXML.Append("<cartaporte20:TiposFigura TipoFigura=" + '\u0022' + '\u0022' + "  RFCFigura=" + '\u0022' + '\u0022' + "  NumLicencia=" + '\u0022' + '\u0022' + "  NombreFigura=" + '\u0022' + '\u0022' + "  NumRegIdTribFigura=" + '\u0022' + '\u0022' + "  ResidenciaFiscalFigura=" + '\u0022' + '\u0022' + " >");
            sbXML.Append("<cartaporte20:Domicilio Calle=" + '\u0022' + '\u0022' + "  NumeroExterior=" + '\u0022' + '\u0022' + "  NumeroInterior=" + '\u0022' + '\u0022' + "  Colonia=" + '\u0022' + '\u0022' + "  Localidad=" + '\u0022' + '\u0022' + "  Referencia=" + '\u0022' + '\u0022' + "  Municipio=" + '\u0022' + '\u0022' + "  Estado=" + '\u0022' + '\u0022' + "  Pais=" + '\u0022' + '\u0022' + "  CodigoPostal=" + '\u0022' + '\u0022' + " />");
            sbXML.Append("</cartaporte20:TiposFigura>");
            sbXML.Append("</cartaporte20:FiguraTransporte>");
            
            sbXML.Append("</cartaporte20:CartaPorte>");
            sbXML.Append("</Complemento>");
            salida = sbXML.ToString();
            return sbXML;
        }

        public void Genera_Proceso_Archivo_CPorte_Ciudad_Planta(string CveCiudad, int IdPlanta)
        {
            List<XMLUbicacion> lista = new List<XMLUbicacion>();
            lista = DATOS_CP();
            StringBuilder sb = new StringBuilder();

            foreach (XMLUbicacion elemento in lista)
            {
                sb = new StringBuilder();
                sb = GeneraString(elemento);
                GeneraArchivo(sb, elemento.RemisionNombre, elemento.Ciudad);
            }
        }

        public List<XMLUbicacion> GeneraProcesoArchivoCPorte_Ciudad_Planta(string CveCiudad, int IdPlanta)
        {

            List<XMLUbicacion> lista = new List<XMLUbicacion>();
            lista = DATOS_CP_Ciudad_Planta(CveCiudad, IdPlanta);
            StringBuilder sb = new StringBuilder();

            foreach (XMLUbicacion elemento in lista)
            {
                sb = new StringBuilder();
                sb = GeneraString(elemento);
                GeneraArchivo(sb, elemento.RemisionNombre, elemento.Ciudad);
            }

            return lista;

        }

        public void GeneraProcesoArchivoCPorte()
        {

            List<XMLUbicacion> lista = new List<XMLUbicacion>();
            lista = DATOS_CP();
            StringBuilder sb = new StringBuilder();

            foreach (XMLUbicacion elemento in lista)
            {
                sb = new StringBuilder();
                sb = GeneraString(elemento);
                GeneraArchivo(sb, elemento.RemisionNombre, elemento.Ciudad);
            }
            
        }
    }
}
