namespace IAVANCE_FELIXLORENZOARAYAMARIN
{
    partial class Form1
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
            this.lblInventarios = new System.Windows.Forms.Label();
            this.lblclientes = new System.Windows.Forms.Label();
            this.lblVentas = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblgeneral = new System.Windows.Forms.Label();
            this.lblseguridad = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInventarios
            // 
            this.lblInventarios.AutoSize = true;
            this.lblInventarios.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInventarios.Location = new System.Drawing.Point(66, 210);
            this.lblInventarios.Name = "lblInventarios";
            this.lblInventarios.Size = new System.Drawing.Size(186, 29);
            this.lblInventarios.TabIndex = 1;
            this.lblInventarios.Text = "INVENTARIOS";
            this.lblInventarios.Click += new System.EventHandler(this.lblinventarios_Click);
            // 
            // lblclientes
            // 
            this.lblclientes.AutoSize = true;
            this.lblclientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblclientes.Location = new System.Drawing.Point(66, 153);
            this.lblclientes.Name = "lblclientes";
            this.lblclientes.Size = new System.Drawing.Size(139, 29);
            this.lblclientes.TabIndex = 2;
            this.lblclientes.Text = "CLIENTES";
            this.lblclientes.Click += new System.EventHandler(this.lblclientes_Click);
            // 
            // lblVentas
            // 
            this.lblVentas.AutoSize = true;
            this.lblVentas.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVentas.Location = new System.Drawing.Point(66, 261);
            this.lblVentas.Name = "lblVentas";
            this.lblVentas.Size = new System.Drawing.Size(115, 29);
            this.lblVentas.TabIndex = 3;
            this.lblVentas.Text = "VENTAS";
            this.lblVentas.Click += new System.EventHandler(this.lblventas_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.YellowGreen;
            this.pictureBox1.BackgroundImage = global::IAVANCE_FELIXLORENZOARAYAMARIN.Properties.Resources.LOGO_REDONDO;
            this.pictureBox1.Image = global::IAVANCE_FELIXLORENZOARAYAMARIN.Properties.Resources.LOGO_REDONDO;
            this.pictureBox1.Location = new System.Drawing.Point(537, -5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(656, 717);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // lblgeneral
            // 
            this.lblgeneral.AutoSize = true;
            this.lblgeneral.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgeneral.Location = new System.Drawing.Point(66, 385);
            this.lblgeneral.Name = "lblgeneral";
            this.lblgeneral.Size = new System.Drawing.Size(133, 29);
            this.lblgeneral.TabIndex = 5;
            this.lblgeneral.Text = "GENERAL";
            // 
            // lblseguridad
            // 
            this.lblseguridad.AutoSize = true;
            this.lblseguridad.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblseguridad.Location = new System.Drawing.Point(66, 439);
            this.lblseguridad.Name = "lblseguridad";
            this.lblseguridad.Size = new System.Drawing.Size(161, 29);
            this.lblseguridad.TabIndex = 6;
            this.lblseguridad.Text = "SEGURIDAD";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.BackgroundImage = global::IAVANCE_FELIXLORENZOARAYAMARIN.Properties.Resources.cafetal;
            this.ClientSize = new System.Drawing.Size(1189, 604);
            this.Controls.Add(this.lblseguridad);
            this.Controls.Add(this.lblgeneral);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblVentas);
            this.Controls.Add(this.lblclientes);
            this.Controls.Add(this.lblInventarios);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblInventarios;
        private System.Windows.Forms.Label lblclientes;
        private System.Windows.Forms.Label lblVentas;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblgeneral;
        private System.Windows.Forms.Label lblseguridad;
    }
}

