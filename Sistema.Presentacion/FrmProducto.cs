using Sistema.Entidad;
using Sistema.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmProducto : Form
    {
        public FrmProducto()
        {
            InitializeComponent();
        }

        #region "Mis variables"
        int codigo = 0; //aqui vamos a almacenar el codigo del Punto de Venta que estemos manipulando
        int opcionGuardar = 0; //aqui decidimos si vamos a insertar o actualizar un PV
        DataTable detalle;

        #endregion


        #region "Mis Metodos"


        private void CargarComboBoxes()
        {
            CmbMarca.DataSource = NMarcas.Listar("%");
            CmbMarca.ValueMember = "codigo_ma";
            CmbMarca.DisplayMember = "descripcion_ma";

             CmbSubFamilia.DataSource = NSubFamilia.Listar("%");
            CmbSubFamilia.ValueMember = "codigo_sf";
            CmbSubFamilia.DisplayMember = "descripcion_sf";

            CmbAreaDespacho.DataSource = NDespacho.Listar("%");
            CmbAreaDespacho.ValueMember = "codigo_ad";
            CmbAreaDespacho.DisplayMember = "descripcion_ad";

            CmbUnidadesMedida.DataSource = NUnidadesMedida.Listar("%");
            CmbUnidadesMedida.DisplayMember = "descripcion_um";
            CmbUnidadesMedida.ValueMember = "codigo_um";

        }


        //Listar los puntos de venta
        private void Listar(string valor)
        {
            try
            {
                //vamos a llenar el DgvListado 
                DgvListado.DataSource = NProducto.Listar(valor);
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
            TxtPrecio.Text = "0.00";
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
            DgvListado.Columns[0].Width = 120;
            DgvListado.Columns[0].HeaderText = "Codigo Producto";
            DgvListado.Columns[1].Width = 250;
            DgvListado.Columns[1].HeaderText = "Producto";
            DgvListado.Columns[2].Width = 200;
            DgvListado.Columns[2].HeaderText = "Marca";
            DgvListado.Columns[3].Width = 200;
            DgvListado.Columns[3].HeaderText = "Sub Familia";
            DgvListado.Columns[4].Width = 200;
            DgvListado.Columns[4].HeaderText = "Precio Unitario";
            DgvListado.Columns[5].Width = 240;
            DgvListado.Columns[5].HeaderText = "Area Despacho";
            DgvListado.Columns[6].Width = 300;
            DgvListado.Columns[6].HeaderText = "Observacion";
            DgvListado.Columns[7].Visible = false;
            DgvListado.Columns[8].Visible = false;
            DgvListado.Columns[9].Visible = false;

        }

        private void SeleccionarItem()
        {
            if (!string.IsNullOrEmpty(DgvListado.CurrentRow.Cells["codigo_pr"].Value.ToString()))
            {
                codigo = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_pr"].Value);
                //descripcion_pv o Descripcion
                TxtDescripcion.Text = DgvListado.CurrentRow.Cells["descripcion_pr"].Value.ToString();
                CmbMarca.SelectedValue = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_ma"].Value);
                CmbUnidadesMedida.SelectedValue = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_um"].Value);
                CmbSubFamilia.SelectedValue = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_sf"].Value);
                CmbAreaDespacho.SelectedValue = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_ad"].Value);
                TxtPrecio.Text = DgvListado.CurrentRow.Cells["precio_unitario"].Value.ToString();
                TxtObservaciones.Text = DgvListado.CurrentRow.Cells["observacion"].Value.ToString();
                MostrarImagen(codigo);
                ListarPuntoVenta(opcionGuardar, codigo);

            }
            else
            {
                MensajeError("Seleccione una SubFamilia");
            }
        }

        //mostrar la imagen del producto
        private void MostrarImagen(int id)
        {
            var imagen = NProducto.MostrarImagen(id);
            MemoryStream memoryStream = new MemoryStream(imagen);
            pictureBoxImagenProducto.Image = System.Drawing.Bitmap.FromStream(memoryStream);

        }

        //Mostrar la imagen por defecto
        private void MostrarImagenDefecto()
        {
            var imagen = NProducto.MostrarImagenDefecto();
            MemoryStream memoryStream = new MemoryStream(imagen);
            pictureBoxImagenProducto.Image = System.Drawing.Bitmap.FromStream(memoryStream);
        }

        //metodo para crear la estructura de la tabla en memoria para los puntos de venta
        private void CrearTabla()
        {
            detalle = new DataTable("Detalle");

            detalle.Columns.Add("descripcion_pv", Type.GetType("System.String"));
            detalle.Columns.Add("ok", Type.GetType("System.Boolean"));
            detalle.Columns.Add("codigo_pv", Type.GetType("System.Int32"));

            dgvPuntoVenta.DataSource = detalle;

            dgvPuntoVenta.Columns[0].Width = 200;
            dgvPuntoVenta.Columns[0].HeaderText = "Punto de Venta";
            dgvPuntoVenta.Columns[1].Width = 100;
            dgvPuntoVenta.Columns[1].HeaderText = "Disponible";
            dgvPuntoVenta.Columns[1].ReadOnly = true;
            dgvPuntoVenta.Columns[2].Visible = false;


        }

        //metodo para llenar una fila en la tabla en memoria para los puntos de venta
        private void AgregarPuntoVenta(string descripcion, bool ok, int codigo)
        {
            DataRow fila = detalle.NewRow();
            fila["descripcion_pv"] = descripcion;
            fila["ok"] = ok;
            fila["codigo_pv"] = codigo;

            detalle.Rows.Add(fila);
        }

        //metodo para llenar el datagridview con la tabla en memoria de los puntos de venta

        private void ListarPuntoVenta(int opcion, int codigo)
        {
            try
            {
                DataTable tabla = new DataTable();
                tabla = NProducto.ListarPuntosVenta(opcion, codigo);
                detalle.Clear();
                for (int i = 0; i < tabla.Rows.Count; i++)
                {
                    AgregarPuntoVenta(Convert.ToString(tabla.Rows[i][0]), Convert.ToBoolean(tabla.Rows[i][1]), Convert.ToInt32(tabla.Rows[i][2]));

                }
                dgvPuntoVenta.DataSource = detalle;

                if (opcion >= 1)
                {
                    dgvPuntoVenta.Columns["ok"].ReadOnly = false;
                }
                else
                {
                    dgvPuntoVenta.Columns["ok"].ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Excepcion");
            }
        }

        private void Guardar()
        {
            string respuesta = "";
            try
            {

                if (TxtDescripcion.Text == "" ||
                    CmbSubFamilia.Text == "" ||
                    CmbMarca.Text == ""||
                    CmbUnidadesMedida.Text == "" ||
                    CmbAreaDespacho.Text == ""
                    )
                {
                    MensajeError("Complete los campos obligatorios");
                }
                else
                {

                    Producto producto = new Producto();
                    producto.CodigoProd = codigo;
                    producto.DescripcionProd = TxtDescripcion.Text;
                    producto.CodigoMarca = Convert.ToInt32(CmbMarca.SelectedValue);
                    producto.CodigoUnidadMedida = Convert.ToInt32(CmbUnidadesMedida.SelectedValue);
                    producto.CodigoSubFamilia = Convert.ToInt32(CmbSubFamilia.SelectedValue);
                    producto.CodigoAreaDespacho = Convert.ToInt32(CmbAreaDespacho.SelectedValue);
                    producto.PrecioUniatario = Convert.ToDecimal(TxtPrecio.Text.Trim());
                    producto.Observacion = TxtObservaciones.Text.Trim();

                    MemoryStream memoryStream = new MemoryStream();
                    pictureBoxImagenProducto.Image.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Jpeg);
                    producto.Imagen = memoryStream.GetBuffer();




                    respuesta = NProducto.Guardar(opcionGuardar, producto, detalle);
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


        private void FrmProducto_Load(object sender, EventArgs e)
        {
            this.Listar("%");
            CargarComboBoxes();
            this.CrearTabla();
            dgvPuntoVenta.ReadOnly = false;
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
            ListarPuntoVenta(opcionGuardar, codigo);
            MostrarImagenDefecto();
            TxtDescripcion.Focus();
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

            if (DgvListado.Rows.Count > 0)
            {
                this.SeleccionarItem();
                this.EstadoBotones(false);
                this.EstadoBotonesProcesos(false);
                this.EstadoTexto(true);
                TabPrincipal.SelectedIndex = 1;

            }
        }
        private void DgvListado_CellDobuleClick(object sender, DataGridViewCellEventArgs e)
        {
            SeleccionarItem();
            EstadoTexto(true);
            EstadoBotones(false);
            EstadoBotonesProcesos(true);
            TabPrincipal.SelectedIndex = 1;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(DgvListado.CurrentRow.Cells["codigo_pr"].Value.ToString()))
            {

                if (MessageBox.Show("¿Realmente desea eliminar la Familia seleccionada?", "Eliminar Producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int codigo_producto = Convert.ToInt32(DgvListado.CurrentRow.Cells["codigo_pr"].Value);
                    string respuesta = NProducto.Eliminar(codigo_producto);
                    if (respuesta == "OK")
                    {
                        MensajeOk("Producto eliminada correctamente");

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

        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog foto = new OpenFileDialog();
            foto.Filter = "Image files (*.jpg, *.jpeg, *.png) | *.jpg; *.jpeg; *.png";
            if (foto.ShowDialog() == DialogResult.OK)
            {
                pictureBoxImagenProducto.Image = Image.FromFile(foto.FileName);
            }

        }
    }
}


