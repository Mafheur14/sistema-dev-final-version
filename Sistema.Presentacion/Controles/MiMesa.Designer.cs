namespace Sistema.Presentacion.Controles
{
    partial class MiMesa
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelMesa = new System.Windows.Forms.Panel();
            this.pictureBoxEstado = new System.Windows.Forms.PictureBox();
            this.pictureBoxImagenMesa = new System.Windows.Forms.PictureBox();
            this.lblDescripcionMesa = new System.Windows.Forms.Label();
            this.lblCodigoMesa = new System.Windows.Forms.Label();
            this.lblCodigoPuntoVenta = new System.Windows.Forms.Label();
            this.lblDescripcionPuntoVenta = new System.Windows.Forms.Label();
            this.lblCodigoUsuario = new System.Windows.Forms.Label();
            this.lblCodigoTurno = new System.Windows.Forms.Label();
            this.panelMesa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstado)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagenMesa)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMesa
            // 
            this.panelMesa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(240)))), ((int)(((byte)(238)))));
            this.panelMesa.Controls.Add(this.lblCodigoTurno);
            this.panelMesa.Controls.Add(this.lblCodigoUsuario);
            this.panelMesa.Controls.Add(this.lblDescripcionPuntoVenta);
            this.panelMesa.Controls.Add(this.lblCodigoPuntoVenta);
            this.panelMesa.Controls.Add(this.lblCodigoMesa);
            this.panelMesa.Controls.Add(this.lblDescripcionMesa);
            this.panelMesa.Controls.Add(this.pictureBoxEstado);
            this.panelMesa.Controls.Add(this.pictureBoxImagenMesa);
            this.panelMesa.Location = new System.Drawing.Point(0, 0);
            this.panelMesa.Name = "panelMesa";
            this.panelMesa.Size = new System.Drawing.Size(201, 191);
            this.panelMesa.TabIndex = 0;
            // 
            // pictureBoxEstado
            // 
            this.pictureBoxEstado.Image = global::Sistema.Presentacion.Properties.Resources.verde;
            this.pictureBoxEstado.Location = new System.Drawing.Point(64, 32);
            this.pictureBoxEstado.Name = "pictureBoxEstado";
            this.pictureBoxEstado.Size = new System.Drawing.Size(45, 37);
            this.pictureBoxEstado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxEstado.TabIndex = 1;
            this.pictureBoxEstado.TabStop = false;
            // 
            // pictureBoxImagenMesa
            // 
            this.pictureBoxImagenMesa.Image = global::Sistema.Presentacion.Properties.Resources.mesa;
            this.pictureBoxImagenMesa.Location = new System.Drawing.Point(33, 58);
            this.pictureBoxImagenMesa.Name = "pictureBoxImagenMesa";
            this.pictureBoxImagenMesa.Size = new System.Drawing.Size(100, 83);
            this.pictureBoxImagenMesa.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxImagenMesa.TabIndex = 0;
            this.pictureBoxImagenMesa.TabStop = false;
            // 
            // lblDescripcionMesa
            // 
            this.lblDescripcionMesa.AutoSize = true;
            this.lblDescripcionMesa.Location = new System.Drawing.Point(86, 159);
            this.lblDescripcionMesa.Name = "lblDescripcionMesa";
            this.lblDescripcionMesa.Size = new System.Drawing.Size(43, 13);
            this.lblDescripcionMesa.TabIndex = 2;
            this.lblDescripcionMesa.Text = "Mesa X";
            // 
            // lblCodigoMesa
            // 
            this.lblCodigoMesa.AutoSize = true;
            this.lblCodigoMesa.Location = new System.Drawing.Point(12, 14);
            this.lblCodigoMesa.Name = "lblCodigoMesa";
            this.lblCodigoMesa.Size = new System.Drawing.Size(23, 13);
            this.lblCodigoMesa.TabIndex = 3;
            this.lblCodigoMesa.Text = "CM";
            // 
            // lblCodigoPuntoVenta
            // 
            this.lblCodigoPuntoVenta.AutoSize = true;
            this.lblCodigoPuntoVenta.Location = new System.Drawing.Point(155, 14);
            this.lblCodigoPuntoVenta.Name = "lblCodigoPuntoVenta";
            this.lblCodigoPuntoVenta.Size = new System.Drawing.Size(21, 13);
            this.lblCodigoPuntoVenta.TabIndex = 4;
            this.lblCodigoPuntoVenta.Text = "PV";
            
            // 
            // lblDescripcionPuntoVenta
            // 
            this.lblDescripcionPuntoVenta.AutoSize = true;
            this.lblDescripcionPuntoVenta.Location = new System.Drawing.Point(155, 38);
            this.lblDescripcionPuntoVenta.Name = "lblDescripcionPuntoVenta";
            this.lblDescripcionPuntoVenta.Size = new System.Drawing.Size(29, 13);
            this.lblDescripcionPuntoVenta.TabIndex = 5;
            this.lblDescripcionPuntoVenta.Text = "DPV";
            // 
            // lblCodigoUsuario
            // 
            this.lblCodigoUsuario.AutoSize = true;
            this.lblCodigoUsuario.Location = new System.Drawing.Point(155, 84);
            this.lblCodigoUsuario.Name = "lblCodigoUsuario";
            this.lblCodigoUsuario.Size = new System.Drawing.Size(22, 13);
            this.lblCodigoUsuario.TabIndex = 6;
            this.lblCodigoUsuario.Text = "CU";
           
            // 
            // lblCodigoTurno
            // 
            this.lblCodigoTurno.AutoSize = true;
            this.lblCodigoTurno.Location = new System.Drawing.Point(154, 106);
            this.lblCodigoTurno.Name = "lblCodigoTurno";
            this.lblCodigoTurno.Size = new System.Drawing.Size(21, 13);
            this.lblCodigoTurno.TabIndex = 7;
            this.lblCodigoTurno.Text = "CT";
            // 
            // MiMesa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(232)))), ((int)(((byte)(230)))));
            this.Controls.Add(this.panelMesa);
            this.Name = "MiMesa";
            this.Size = new System.Drawing.Size(201, 191);
            this.panelMesa.ResumeLayout(false);
            this.panelMesa.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxEstado)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxImagenMesa)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMesa;
        private System.Windows.Forms.PictureBox pictureBoxEstado;
        private System.Windows.Forms.PictureBox pictureBoxImagenMesa;
        private System.Windows.Forms.Label lblCodigoTurno;
        private System.Windows.Forms.Label lblCodigoUsuario;
        private System.Windows.Forms.Label lblDescripcionPuntoVenta;
        private System.Windows.Forms.Label lblCodigoPuntoVenta;
        private System.Windows.Forms.Label lblCodigoMesa;
        private System.Windows.Forms.Label lblDescripcionMesa;
    }
}
