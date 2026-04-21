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
    public partial class FrmSubFamilia : Form
    {
        public FrmSubFamilia()
        {
            InitializeComponent();
        }

        #region "Mis variables"
        int codigo = 0; //aqui vamos a almacenar el codigo del Punto de Venta que estemos manipulando
        int opcionGuardar = 0; //aqui decidimos si vamos a insertar o actualizar un PV
        #endregion


        #region "Mis Metodos"


        private void CargarFamilias()
        {
           CmbFamilias.DataSource = NFamilia.Listar("%");
            CmbFamilias.DisplayMember = "descripcion_fa";
            CmbFamilias.ValueMember = "codigo_fa";
        }


        //Listar los puntos de venta
        private void Listar(string valor)
        {
            try
            {
                //vamos a llenar el DgvListado 
                DgvListado.DataSource = NSubFamilia.Listar(valor);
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
            MessageBox.Show(mensaje, "Modulo SubFamilias", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MensajeError(string mensaje)
        {
            MessageBox.Show(mensaje, "Modulo SubFamilias", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].HeaderText = "Nombre de la SubFamilia";
            DgvListado.Columns[1].Width = 400;
            DgvListado.Columns[2].HeaderText = "Nombre de Familia";
            DgvListado.Columns[2].Width = 350;
            DgvListado.Columns[3].Visible = false;

        }

        private void SeleccionarItem()
        {
            if (!string.IsNullOrEmpty(DgvListado.CurrentRow.Cells["codigo_sf"].Value.ToString()))
            {
                codigo = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_sf"].Value);
                //descripcion_pv o Descripcion
                TxtDescripcion.Text = DgvListado.CurrentRow.Cells["descripcion_sf"].Value.ToString();
                CmbFamilias.SelectedValue = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_fa"].Value);
            }
            else
            {
                MensajeError("Seleccione una SubFamilia");
            }
        }


        private void Guardar()
        {
            string respuesta = "";
            try
            {

                if (TxtDescripcion.Text == "" || CmbFamilias.Text == "")
                {
                    MensajeError("Complete los campos obligatorios");
                }
                else
                {
                    respuesta = NSubFamilia.Guardar(opcionGuardar, codigo, TxtDescripcion.Text.Trim(), Convert.ToInt32(CmbFamilias.SelectedValue));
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


        private void FrmSubFamilia_Load(object sender, EventArgs e)
        {
            this.Listar("%");
            CargarFamilias();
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
            if (!string.IsNullOrEmpty(DgvListado.CurrentRow.Cells["codigo_sf"].Value.ToString()))
            {

                if (MessageBox.Show("¿Realmente desea eliminar la Familia seleccionada?", "Eliminar SubFamilia", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int codigo_subfamilia = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_sf"].Value);
                    string respuesta = NSubFamilia.Eliminar(codigo_subfamilia);
                    if (respuesta == "OK")
                    {
                        MensajeOk("SubFamilia eliminada correctamente");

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

        private void FrmSubFamilia_Load_1(object sender, EventArgs e)
        {

        }

        private void BtnSalir_Click_1(object sender, EventArgs e)
        {

        }

        private void BtnReporte_Click(object sender, EventArgs e)
        {

        }

        private void BtnEliminar_Click_1(object sender, EventArgs e)
        {

        }

        private void BtnActualizar_Click_1(object sender, EventArgs e)
        {

        }

        private void BtnNuevo_Click_1(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}


