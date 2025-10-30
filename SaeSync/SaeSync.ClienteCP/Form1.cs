using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SaeSync.Entity;
using SaeSync.Process;

namespace SaeSync.ClienteCP
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            SaeSync.Process.SycRemisiones BP = new SycRemisiones();
            List<Ciudad> ListaCiudad = new List<Ciudad>();
            Ciudad elemento_ciudad = new Ciudad();
            ListaCiudad = BP.Obtener_Ciudades();

            cboCiudad.DisplayMember     = "Descripcion";
            cboCiudad.ValueMember       = "CveCiudad";

            cboCiudad.DataSource = ListaCiudad;

            txtMensajes.Text = string.Empty;

            cboPlanta.Enabled = false;


        }

        private void cboCiudad_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboPlanta.Enabled = true;

            string cveciudad = cboCiudad.SelectedValue.ToString();
            SaeSync.Process.SycRemisiones BP = new SycRemisiones();
            List<Planta> ListaPlantas = new List<Planta>();

            ListaPlantas = BP.Obtener_Plantas_Ciudad(cveciudad);

            cboPlanta.DisplayMember = "Nombre";
            cboPlanta.ValueMember = "IDPlanta";

            cboPlanta.DataSource = ListaPlantas;
        }

        private void cmdProcesar_Click(object sender, EventArgs e)
        {
            bool validaciones = false;
            if (cboCiudad.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("Seleccione una ciudad");
                validaciones = false;
            }

            if(cboCiudad.SelectedValue.ToString() != "-1" && cboPlanta.SelectedValue.ToString() == "-1")
            {
                MessageBox.Show("Seleccione una planta");
                validaciones = false;
            }

            if (cboCiudad.SelectedValue.ToString() != "-1" && cboPlanta.SelectedValue.ToString() != "-1")
            {
                //"\r\n"
                List<XMLUbicacion> remisiones_descargadas = new List<XMLUbicacion>();
                string CveCiudad = string.Empty;
                int IdPlanta = -1;

                CveCiudad   = cboCiudad.SelectedValue.ToString();
                IdPlanta    = int.Parse(cboPlanta.SelectedValue.ToString());

                txtMensajes.Text = DateTime.Now.ToLongTimeString() + " Inicio de Proceso de Generacion de Archivo";
                Process.XMLPorte CP = new XMLPorte();
                remisiones_descargadas = CP.GeneraProcesoArchivoCPorte_Ciudad_Planta(CveCiudad, IdPlanta);
                txtMensajes.Text = txtMensajes.Text + "\r\n" + DateTime.Now.ToLongTimeString() + " Remisiones Descargadas : ";


                if (remisiones_descargadas != null && remisiones_descargadas.Count > 0)
                {

                    foreach (XMLUbicacion elemento in remisiones_descargadas)
                    {
                        txtMensajes.Text = txtMensajes.Text + "\r\n" + elemento.RemisionNombre;
                    }
                }
                else
                {
                    txtMensajes.Text = txtMensajes.Text + "\r\n" + "No existen remisiones activas";
                }


                txtMensajes.Text = txtMensajes.Text + "\r\n" + DateTime.Now.ToLongTimeString() + " FIN de Proceso de Generacion de Archivo";

                txtMensajes.Text = txtMensajes.Text + "\r\n" + DateTime.Now.ToLongTimeString() + " Inicio de Proceso de Sincronizacion De Datos";

                Process.SycRemisiones Proceso = new SycRemisiones();

                Proceso.SincronizaRemisiones_PlantaCiudad(CveCiudad, IdPlanta);

                txtMensajes.Text = txtMensajes.Text + "\r\n" + DateTime.Now.ToLongTimeString() + "Fin de Proceso de Sincronizacion";
            }

        }

        private void cmdSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
