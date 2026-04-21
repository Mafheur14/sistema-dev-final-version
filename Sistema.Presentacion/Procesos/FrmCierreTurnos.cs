using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sistema.Negocios;

namespace Sistema.Presentacion.Procesos
{
    public partial class FrmCierreTurnos : Form
    {
        public FrmCierreTurnos()
        {
            InitializeComponent();
        }

        #region 'Mis variables'
        int codigoTurno = 0;
        int codigoPV = 0;
        #endregion

        #region 'Mis Metodos'

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        //metodo para mostrar un mensaje de OK
        private void MensajeOK(string mensaje)
        {
            MessageBox.Show(mensaje, "Sistema de Punto de Venta", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        //Dar formato al dataGridView
        private void Formato()
        {
            DgvPuntosVenta.Columns[0].Width = 120;
            DgvPuntosVenta.Columns[0].HeaderText = "CÓDIGO PV";
            DgvPuntosVenta.Columns[1].Width = 530;
            DgvPuntosVenta.Columns[1].HeaderText = "PUNTO DE VENTA";
        }

        private void Listar(string valor)
        {
            try
            {
                DgvPuntosVenta.DataSource = NPuntoVenta.Listar(valor);
                this.Formato();
                //LblTotal.Text = "Total Registros: " + DgvListado.RowCount.ToString();
                //LblTotal.TextAlign = ContentAlignment.MiddleRight;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void SeleccionarItem()
        {
            if (!string.IsNullOrEmpty(Convert.ToString(DgvPuntosVenta.CurrentRow.Cells["codigo_pv"].Value)))
            {
                codigoPV = Convert.ToInt32(DgvPuntosVenta.CurrentRow.Cells["codigo_pv"].Value);
                LblPuntoVenta.Text = DgvPuntosVenta.CurrentRow.Cells["descripcion_pv"].Value.ToString();
            }
            else
            {
                MensajeError("Debe Seleccionar un registro");
            }
        }

        private void EstadoTurnoPuntosVenta(int codigo)
        {
            DataTable tabla = NRegistroPedidos.EstadoTurnoPuntoVenta(codigo);
            if (tabla.Rows.Count > 0)
            {

                LblFechaTrabajo.Text = tabla.Rows[0][0].ToString();
                LblEstadoTurno.Text = Convert.ToString(tabla.Rows[0][4]);
                LblTurno.Text = Convert.ToString(tabla.Rows[0][2]);
                codigoTurno = Convert.ToInt32(tabla.Rows[0][1]);

                if (LblEstadoTurno.Text == "Abierto")
                {
                    BtnAbrirTurno.Enabled = false;
                    BtnCerrarTurno.Enabled = true;
                }
                else if (LblEstadoTurno.Text == "Cerrado")
                {
                    BtnAbrirTurno.Enabled = true;
                    BtnCerrarTurno.Enabled = false;
                }

            }
            else
            {
                //LblPuntoVenta.Text = tabla.Rows[0][6].ToString();
                LblFechaTrabajo.Text = "";
                LblEstadoTurno.Text = "";
                LblTurno.Text = "";

                BtnAbrirTurno.Enabled = true;
                BtnCerrarTurno.Enabled = false;

                codigoTurno = 0;
                codigoPV = 0;
            }
        }


        #endregion

        private void FrmCierreTurnos_Load(object sender, EventArgs e)
        {
            this.Listar("%");
        }

        private void DgvPuntosVenta_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.SeleccionarItem();
            this.EstadoTurnoPuntosVenta(codigoPV);
        }

        private void BtnAbrirTurno_Click(object sender, EventArgs e)
        {
            codigoPV = Convert.ToInt32(DgvPuntosVenta.CurrentRow.Cells["codigo_pv"].Value);
            if (codigoPV > 0)
            {
                try
                {
                    if (MessageBox.Show("Desea Abrir el Turno Siguiente", "Aviso de Apertura de Turno", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        string respuesta = ""; // = NCierreTurnos.AbrirTurno(LblFechaTrabajo.Text, codigoPV, codigoTurno);
                        string fechaCierreTurno = LblFechaTrabajo.Text.Trim();
                        if (fechaCierreTurno == string.Empty)
                        {
                            fechaCierreTurno = DateTime.Now.ToString();//string.Format("{0:d}", DateTime.Now);
                            codigoTurno = 1;
                        }
                        else
                        {
                            if (codigoTurno == 1)
                            {
                                codigoTurno = 2;
                            }
                            else if (codigoTurno == 2)
                            {
                                DateTime nueva_fecha = Convert.ToDateTime(fechaCierreTurno);
                                nueva_fecha = nueva_fecha.AddDays(1);
                                fechaCierreTurno = nueva_fecha.ToString();//string.Format("{0:d}", fechaCierreTurno);
                                codigoTurno = 1;
                            }
                        }

                        respuesta = NCierreTurnos.AbrirTurno(fechaCierreTurno, codigoPV, codigoTurno);

                        if (respuesta == "OK")
                        {
                            this.EstadoTurnoPuntosVenta(codigoPV);
                            this.MensajeOK("Punto de Venta Abierto");
                        }
                        else
                        {
                            MensajeError(respuesta);
                        }
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message + ex.StackTrace);
                }
            }
            else
            {
                this.MensajeError("No se tiene información sobre este punto de venta");
            }

        }

        private void BtnCerrarTurno_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Desea Cerrar el Turno?", "Aviso de Cierre de Turno", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string respuesta;
                    string fechaCierreTurno = LblFechaTrabajo.Text;
                    respuesta = NCierreTurnos.CerrarTurno(fechaCierreTurno, codigoPV, codigoTurno);

                    if (respuesta == "OK")
                    {
                        this.EstadoTurnoPuntosVenta(codigoPV);
                        this.MensajeOK("Punto de Venta Cerrado");
                    }
                    else
                    {
                        MessageBox.Show(respuesta);
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }
       
    }
}
