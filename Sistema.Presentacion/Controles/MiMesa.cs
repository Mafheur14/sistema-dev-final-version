using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentacion.Controles
{
    public partial class MiMesa : UserControl
    {
        public MiMesa()
        {
            InitializeComponent();
        }
        //Propiedades o atributos

        public int Codigo
        {
            get
            {
                return Convert.ToInt32(lblCodigoMesa.Text);
            }
            set
            {
                lblCodigoMesa.Text = Convert.ToString(value);
            }
        }

        public string Descripcion
        {
            get
            {
                return lblDescripcionMesa.Text;
            }
            set
            {
                lblDescripcionMesa.Text = value;
            }
        }

        public int CodigoPV
        {
            get
            {
                return Convert.ToInt32(lblCodigoPuntoVenta.Text);
            }
            set
            {
                lblCodigoPuntoVenta.Text = Convert.ToString(value);
            }
        }

        public string DescripcionPV
        {
            get
            {
                return lblDescripcionPuntoVenta.Text;

            }
            set {
                lblDescripcionPuntoVenta.Text = value;
            }

           
        }

        public int CodigoUsuario
        {
            get
            {
                return Convert.ToInt32(lblCodigoUsuario.Text);

            }
            set
            {
                lblCodigoUsuario.Text = Convert.ToString(value);
            }

        }
            public int CodigoTurno
        {
            get
            {
                return Convert.ToInt32(lblCodigoTurno.Text);

            }
            set
            {
                lblCodigoTurno.Text = Convert.ToString(value);
            }
        }
        public Image Disponible
        {
            get
            {
                return pictureBoxEstado.Image;
            }
            set
            {
                pictureBoxEstado.Image = value;
            }
        }

    }
}
