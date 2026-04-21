using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion
{
    public partial class FrmDashBoard : Form
    {
        public FrmDashBoard()
        {
            InitializeComponent();
            CustomizarDiseno();
        }

        #region "Mis variables"
        private Form formularActivo;
        #endregion

        #region "Mis metodos"
        //metodo para ocultar los paneles 
        private void CustomizarDiseno()
        {
            panelProcesos.Visible = false;
            panelReportes.Visible = false;
            panelDatosMaestros.Visible = false;
        }

        //metodo para ocultar los submenus
        private void OcultarSubMenu()
        {
            if (panelProcesos.Visible)
            {
                panelProcesos.Visible = false;
            }
            if (panelReportes.Visible)
            {
                panelReportes.Visible = false;
            }
            if (panelDatosMaestros.Visible)
            {
                panelDatosMaestros.Visible = false;
            }
        }
        //metodo para mostrar los submenus
        private void MostrarSubMenu(Panel panel)
        {
            if (!panel.Visible)
            {
                OcultarSubMenu();
                panel.Visible = true;

            }
            else
            {
                panel.Visible = false;
            }

        }

        //metodo para cargar un formulario 
        private void AbrirFormulario(Form form)
        {
            if (formularActivo != null)
            {
                formularActivo.Close();
            }
            formularActivo = form;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panelPrincipal.Controls.Add(form);
            panelPrincipal.Tag = form;
            form.StartPosition = FormStartPosition.CenterParent;
            form.BringToFront();
            form.Show();

        }


        #endregion

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = "Hora: " + DateTime.Now.ToLongTimeString();
            lblFecha.Text = "Fecha: " + DateTime.Now.ToLongDateString();

        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            lblModuloActual.Text = btnDashBoard.Text;
            CustomizarDiseno();
        }

        private void btnProcesos_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panelProcesos);
            lblModuloActual.Text = btnProcesos.Text;

        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panelReportes);
            lblModuloActual.Text = btnReportes.Text;
        }

        private void btnDatosMaestros_Click(object sender, EventArgs e)
        {
            MostrarSubMenu(panelDatosMaestros);
            lblModuloActual.Text = btnDatosMaestros.Text;
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProducto());
        }

        private void btnMarcas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMarcas());

        }

        private void btnUnidadesMedida_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmUnidadesMedida());
        }

        private void btnSubFamilia_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmSubFamilia());
        }

        private void btnFamilias_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmFamilia());
        }

        private void btnPuntoVenta_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPuntoVenta());
        }

        private void btnAreaDespacho_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmDespacho());
        }

        private void btnMesas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmMesas());
        }

        private void btnCerrarCesion_Click(object sender, EventArgs e)
        {
            //Cerrar el programa
            Application.Exit();
        }

        private void RegistrarPedidos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Procesos.FrmRegistroPedidos());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Procesos.FrmCierreTurnos());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new Procesos.FrmCierreTurnos());
        }
    }
}
