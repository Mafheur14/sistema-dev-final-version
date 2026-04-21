using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion.Procesos
{
    public partial class FrmRegistroPedidos : Form
    {
        public FrmRegistroPedidos()
        {
            InitializeComponent();
        }
        public int CodigoMesa { get; set; }
        public string DescripcionMesa { get; set; }

        public Image EstadoMesa { get; set; }

        public int CodigoPuntoVenta { get; set; }
        public string DescripcionPuntoVenta {  set; get; }
        public int CodigoUsuario {  get; set; }
        public int CodigoTurno { get; set; }



        #region "Mis Metodos"

        //cargar los puntos de venta

        private void CargarPuntosVenta()
        {
            cmbPuntoVenta.DataSource = NPuntoVenta.Listar("%");
            cmbPuntoVenta.ValueMember = "codigo_pv";
            cmbPuntoVenta.DisplayMember = "descripcion_pv";
        }

        //metodo para mostrar el estado de un punto de venta ( su turno(
        private void EstadoTurnoPuntoVenta(int codigo)
        {
            DataTable tabla = NRegistroPedidos.EstadoTurnoPuntoVenta(codigo);
            if (tabla.Rows.Count > 0)
            {
                TxtFechaTrabajo.Text = Convert.ToString(tabla.Rows[0][0]);
                TxtEstado.Text = Convert.ToString(tabla.Rows[0][4]);
                TxtTurno.Text = Convert.ToString(tabla.Rows[0][2]);
                CodigoTurno = Convert.ToInt32(tabla.Rows [0][1]);


                if (TxtEstado.Text == "Cerrado")
                {
                    lblMensaje.Visible = true;

                }
                else
                {
                    lblMensaje.Visible = false;
                }

            }
            else
            {
                TxtFechaTrabajo.Text = "Ninguno";
                TxtEstado.Text = "Ninguno";
                TxtTurno.Text = "Ninguno";
                lblMensaje.Visible = false;
            }
        }


        private void LlenarPuntoVenta(FlowLayoutPanel contenedor)
        {
            if (TxtEstado.Text == "Abierto")
            {
                contenedor.Controls.Clear();
                byte[] imagen1 = new byte[0];
                imagen1 = NRegistroPedidos.ImagenEstadoMesa(1);
                MemoryStream ms1 = new MemoryStream(imagen1);


                byte[] imagen2 = new byte[0];
                imagen1 = NRegistroPedidos.ImagenEstadoMesa(0);
                MemoryStream ms2 = new MemoryStream(imagen2);


                DataTable tabla = new DataTable();
                tabla = NRegistroPedidos.MostrarMesas(Convert.ToInt32(cmbPuntoVenta.SelectedValue));

                //determinar si la mesa esta disponible

                for (int fila = 0; fila < tabla.Rows.Count; fila++)
                {
                    CodigoMesa = Convert.ToInt32(tabla.Rows[fila][0]);
                    DescripcionMesa = Convert.ToString(tabla.Rows[fila][1]);
                    if (Convert.ToInt32(tabla.Rows[fila][2]) == 1)
                    {//disponible 
                        EstadoMesa = Image.FromStream(ms1);
                    }
                    else
                    { //no disponible
                        EstadoMesa = Image.FromStream(ms2);
                    }
                    CodigoMesa = Convert.ToInt32(tabla.Rows[fila][3]);
                    DescripcionPuntoVenta = Convert.ToString(tabla.Rows[fila][4]);
                    CodigoUsuario = 1; //temporal

                    //Creamos la mesa

                    Controles.MiMesa miMesa = new Controles.MiMesa();
                    miMesa.Codigo = CodigoMesa;
                    miMesa.Descripcion = DescripcionMesa;
                    miMesa.Disponible = EstadoMesa;
                    miMesa.CodigoPV = CodigoPuntoVenta;
                    miMesa.DescripcionPV = DescripcionPuntoVenta;
                    miMesa.CodigoUsuario = CodigoUsuario;
                    miMesa.CodigoTurno = CodigoTurno;


                    //añadir la mesa al panel
                    contenedor.Controls.Add(miMesa);
                }
            }
            else
            {   //si el turno no esta abierto, limpia todas las mesas
                contenedor.Controls.Clear();
            }
        }
        #endregion


        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarPuntosVenta();
        }

        private void FrmRegistroPedidos_Load(object sender, EventArgs e)
        {
            lblMensaje.Text = "El punto de venta se encuentra cerrado. Contactar al Administrador";
        }

        private void cmbPuntoVenta_SelectionChangeCommitted(object sender, EventArgs e)
        {
            EstadoTurnoPuntoVenta(Convert.ToInt32(cmbPuntoVenta.SelectedValue));
            this.LlenarPuntoVenta(flowLayoutPanel1);
        
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbPuntoVenta.SelectedValue) > 0) {
                this.EstadoTurnoPuntoVenta(Convert.ToInt32(cmbPuntoVenta.SelectedValue));
            }
        }
    }
}
