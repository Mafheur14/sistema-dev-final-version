using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmUnidadesMedida : Form
    {
        public FrmUnidadesMedida()
        {
            InitializeComponent();
        }

        #region "Mis variables"
        int codigo = 0; //aqui vamos a almacenar el codigo del Punto de Venta que estemos manipulando
        int opcionGuardar = 0; //aqui decidimos si vamos a insertar o actualizar un PV
        #endregion


        #region "Mis Metodos"
        //Listar los puntos de venta
        private void Listar(string valor)
        {
            try
            {
                //vamos a llenar el DgvListado 
                DgvListado.DataSource = NUnidadesMedida.Listar(valor);
                Formato();
                LimpiarTextos();
                EstadoBotones(true);
                EstadoBotonesProcesos(false);
                EstadoTexto(false);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error de Excepcion");
            }
        }

        private void MensajeOk(string mensaje)
        {
            MessageBox.Show(mensaje, "Modulo Unidades de medida", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Modulo Unidades de medida", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LimpiarTextos()
        {
            TxtDescripcion.Clear();
        }

        private void EstadoBotones(bool estado)
        {
            BtnNuevo.Enabled = estado;
            BtnActualizar.Enabled = estado;
            BtnEliminar.Enabled = estado;
            BtnReporte.Enabled = estado;
            // BtnRetornar.Enabled = estado;
        }

        private void EstadoBotonesProcesos(bool estado)
        {
            BtnGuardar.Visible = estado;
            BtnCancelar.Visible = estado;
            BtnRetornar.Visible = !estado;
        }

        private void EstadoTexto(bool estado)
        {
            TxtDescripcion.ReadOnly = !estado;
        }

        private void Formato()
        {
            DgvListado.Columns[0].Width = 250;
            DgvListado.Columns[0].HeaderText = "Codigo de la unidad de medida";
            DgvListado.Columns[1].Width = 400;
            DgvListado.Columns[1].HeaderText = "Nombre de la unidad de medida";

        }

        private void SeleccionarItem()
        {
            if (!string.IsNullOrEmpty(DgvListado.CurrentRow.Cells["codigo_um"].Value.ToString()))
            {
                codigo = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_um"].Value);
                //descripcion_pv o Descripcion
                TxtDescripcion.Text = DgvListado.CurrentRow.Cells["descripcion_um"].Value.ToString();
            }
            else
            {
                MensajeError("Seleccione una unidad de medida");
            }
        }


        private void Guardar()
        {
            string respuesta = "";
            try
            {

                if (TxtDescripcion.Text == "")
                {
                    MensajeError("Complete los campos obligatorios");
                }
                else
                {
                    respuesta = NUnidadesMedida.Guardar(opcionGuardar, codigo, TxtDescripcion.Text.Trim());
                    if (respuesta == "OK")
                    //if (respuesta.Equals("OK"))
                    {
                        MensajeOk("Operacion realizada correctamente");
                        Listar("%");
                        opcionGuardar = 0; //reiniciamos la variable a su valor inicial
                        TabPrincipal.SelectedIndex = 0; //cambiamos a la pestaña de Listado

                    }
                    else
                    {
                        MensajeError(respuesta);
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Excepcion" + ex.StackTrace);
                //throw;
            }
        }

        #endregion


        private void FrmUnidadesMedida_Load(object sender, EventArgs e)
        {
            this.Listar("%");
            //Listar("%");
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            this.opcionGuardar = 1; //le asignamos el valor 1 para indicar que se trata de una insercion
            this.EstadoBotones(false);
            this.EstadoBotonesProcesos(true);
            LimpiarTextos();
            EstadoTexto(true);
            TabPrincipal.SelectedIndex = 1; //cambiamos a la pestaña de Mantenimiento
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            opcionGuardar = 2; //le asignamos el valor 2 para indicar que se trata de una actualizacion
            EstadoBotones(false);
            EstadoBotonesProcesos(true);
            EstadoTexto(true);
            TabPrincipal.SelectedIndex = 1;
            SeleccionarItem();
        }

        private void DgvListado_CellDobuleClick(object sender, DataGridViewCellEventArgs e)
        {
            SeleccionarItem();
            EstadoTexto(false);
            EstadoBotones(false);
            EstadoBotonesProcesos(false);
            TabPrincipal.SelectedIndex = 1;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(DgvListado.CurrentRow.Cells["codigo_um"].Value.ToString()))
            {

                if (MessageBox.Show("¿Realmente desea eliminar la unidad de medida seleccionada?", "Eliminar Punto de Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int codigo_unidad_medida = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_um"].Value);
                    string respuesta = NUnidadesMedida.Eliminar(codigo_unidad_medida);
                    if (respuesta == "OK")
                    {
                        MensajeOk("Unidad de Medida eliminada correctamente");

                    }
                    else
                    {
                        MensajeError(respuesta);
                    }
                    Listar("%");
                }
            }
            else
            {
                MensajeError("Seleccione un registro");

            }

        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.opcionGuardar = 0; //reiniciamos la variable a su valor inicial
            this.EstadoBotones(true);
            this.EstadoBotonesProcesos(false);
            LimpiarTextos();
            EstadoTexto(false);
            TabPrincipal.SelectedIndex = 0; //cambiamos a la pestaña de Listado
        }
        private void BtnRetornar_Click(object sender, EventArgs e)
        {
            TabPrincipal.SelectedIndex = 0;
            EstadoBotones(true);
            EstadoBotonesProcesos(false);
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            Listar(TxtBuscar.Text);
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            Listar(TxtBuscar.Text);
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}


