namespace Sistema.Presentacion.Procesos
{
    partial class FrmCierreTurnos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.DgvPuntosVenta = new System.Windows.Forms.DataGridView();
            this.LblPuntoVenta = new System.Windows.Forms.Label();
            this.LblFechaTrabajo = new System.Windows.Forms.Label();
            this.LblEstadoTurno = new System.Windows.Forms.Label();
            this.LblTurno = new System.Windows.Forms.Label();
            this.BtnAbrirTurno = new System.Windows.Forms.Button();
            this.BtnCerrarTurno = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPuntosVenta)).BeginInit();
            this.SuspendLayout();
            // 
            // DgvPuntosVenta
            // 
            this.DgvPuntosVenta.AllowUserToAddRows = false;
            this.DgvPuntosVenta.AllowUserToDeleteRows = false;
            this.DgvPuntosVenta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvPuntosVenta.Location = new System.Drawing.Point(23, 24);
            this.DgvPuntosVenta.Name = "DgvPuntosVenta";
            this.DgvPuntosVenta.ReadOnly = true;
            this.DgvPuntosVenta.RowHeadersWidth = 51;
            this.DgvPuntosVenta.RowTemplate.Height = 24;
            this.DgvPuntosVenta.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DgvPuntosVenta.Size = new System.Drawing.Size(730, 250);
            this.DgvPuntosVenta.TabIndex = 0;
            this.DgvPuntosVenta.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvPuntosVenta_CellClick);
            // 
            // LblPuntoVenta
            // 
            this.LblPuntoVenta.AutoSize = true;
            this.LblPuntoVenta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblPuntoVenta.Location = new System.Drawing.Point(170, 303);
            this.LblPuntoVenta.Name = "LblPuntoVenta";
            this.LblPuntoVenta.Size = new System.Drawing.Size(25, 23);
            this.LblPuntoVenta.TabIndex = 1;
            this.LblPuntoVenta.Text = "...";       
            // 
            // LblFechaTrabajo
            // 
            this.LblFechaTrabajo.AutoSize = true;
            this.LblFechaTrabajo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblFechaTrabajo.Location = new System.Drawing.Point(170, 343);
            this.LblFechaTrabajo.Name = "LblFechaTrabajo";
            this.LblFechaTrabajo.Size = new System.Drawing.Size(25, 23);
            this.LblFechaTrabajo.TabIndex = 2;
            this.LblFechaTrabajo.Text = "...";  
            // 
            // LblEstadoTurno
            // 
            this.LblEstadoTurno.AutoSize = true;
            this.LblEstadoTurno.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblEstadoTurno.Location = new System.Drawing.Point(170, 383);
            this.LblEstadoTurno.Name = "LblEstadoTurno";
            this.LblEstadoTurno.Size = new System.Drawing.Size(25, 23);
            this.LblEstadoTurno.TabIndex = 3;
            this.LblEstadoTurno.Text = "...";
            // 
            // LblTurno
            // 
            this.LblTurno.AutoSize = true;
            this.LblTurno.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblTurno.Location = new System.Drawing.Point(170, 423);
            this.LblTurno.Name = "LblTurno";
            this.LblTurno.Size = new System.Drawing.Size(25, 23);
            this.LblTurno.TabIndex = 4;
            this.LblTurno.Text = "...";
            // 
            // BtnAbrirTurno
            // 
            this.BtnAbrirTurno.BackColor = System.Drawing.Color.Pink;
            this.BtnAbrirTurno.FlatAppearance.BorderSize = 0;
            this.BtnAbrirTurno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnAbrirTurno.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnAbrirTurno.ForeColor = System.Drawing.Color.White;
            this.BtnAbrirTurno.Location = new System.Drawing.Point(448, 321);
            this.BtnAbrirTurno.Name = "BtnAbrirTurno";
            this.BtnAbrirTurno.Size = new System.Drawing.Size(130, 50);
            this.BtnAbrirTurno.TabIndex = 5;
            this.BtnAbrirTurno.Text = "Abrir Turno";
            this.BtnAbrirTurno.UseVisualStyleBackColor = false;
            this.BtnAbrirTurno.Click += new System.EventHandler(this.BtnAbrirTurno_Click);
            // 
            // BtnCerrarTurno
            // 
            this.BtnCerrarTurno.BackColor = System.Drawing.Color.LightCoral;
            this.BtnCerrarTurno.FlatAppearance.BorderSize = 0;
            this.BtnCerrarTurno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCerrarTurno.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCerrarTurno.ForeColor = System.Drawing.Color.White;
            this.BtnCerrarTurno.Location = new System.Drawing.Point(604, 321);
            this.BtnCerrarTurno.Name = "BtnCerrarTurno";
            this.BtnCerrarTurno.Size = new System.Drawing.Size(130, 50);
            this.BtnCerrarTurno.TabIndex = 6;
            this.BtnCerrarTurno.Text = "Cerrar Turno";
            this.BtnCerrarTurno.UseVisualStyleBackColor = false;
            this.BtnCerrarTurno.Click += new System.EventHandler(this.BtnCerrarTurno_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 306);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 16);
            this.label1.TabIndex = 7;
            this.label1.Text = "Punto de Venta:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 346);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "Fecha Trabajo:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 386);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 16);
            this.label3.TabIndex = 9;
            this.label3.Text = "Estado Turno:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 426);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Turno:";
            // 
            // FrmCierreTurnos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LavenderBlush;
            this.ClientSize = new System.Drawing.Size(782, 473);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.BtnCerrarTurno);
            this.Controls.Add(this.BtnAbrirTurno);
            this.Controls.Add(this.LblTurno);
            this.Controls.Add(this.LblEstadoTurno);
            this.Controls.Add(this.LblFechaTrabajo);
            this.Controls.Add(this.LblPuntoVenta);
            this.Controls.Add(this.DgvPuntosVenta);
            this.Name = "FrmCierreTurnos";
            this.Text = "Cierre de Turnos";
            this.Load += new System.EventHandler(this.FrmCierreTurnos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvPuntosVenta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DgvPuntosVenta;
        private System.Windows.Forms.Label LblPuntoVenta;
        private System.Windows.Forms.Label LblFechaTrabajo;
        private System.Windows.Forms.Label LblEstadoTurno;
        private System.Windows.Forms.Label LblTurno;
        private System.Windows.Forms.Button BtnAbrirTurno;
        private System.Windows.Forms.Button BtnCerrarTurno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}