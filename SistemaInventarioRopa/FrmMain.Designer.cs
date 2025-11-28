namespace SistemaInventarioRopa
{
    partial class FrmMain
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.fileSystemWatcher1 = new System.IO.FileSystemWatcher();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.Registar = new FontAwesome.Sharp.IconMenuItem();
            this.RegistarPrenda = new FontAwesome.Sharp.IconMenuItem();
            this.Consultar = new FontAwesome.Sharp.IconMenuItem();
            this.IcnConsultarPrenda = new FontAwesome.Sharp.IconMenuItem();
            this.ConsultarStock = new FontAwesome.Sharp.IconMenuItem();
            this.Ayuda = new FontAwesome.Sharp.IconMenuItem();
            this.Salir = new FontAwesome.Sharp.IconMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).BeginInit();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // fileSystemWatcher1
            // 
            this.fileSystemWatcher1.EnableRaisingEvents = true;
            this.fileSystemWatcher1.SynchronizingObject = this;
            // 
            // menuStrip2
            // 
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Registar,
            this.Consultar,
            this.Ayuda,
            this.Salir});
            this.menuStrip2.Location = new System.Drawing.Point(0, 109);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(968, 56);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // Registar
            // 
            this.Registar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.RegistarPrenda});
            this.Registar.IconChar = FontAwesome.Sharp.IconChar.Box;
            this.Registar.IconColor = System.Drawing.Color.Black;
            this.Registar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Registar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Registar.Name = "Registar";
            this.Registar.Size = new System.Drawing.Size(109, 52);
            this.Registar.Text = "Registar";
            // 
            // RegistarPrenda
            // 
            this.RegistarPrenda.IconChar = FontAwesome.Sharp.IconChar.Share;
            this.RegistarPrenda.IconColor = System.Drawing.Color.Black;
            this.RegistarPrenda.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.RegistarPrenda.Name = "RegistarPrenda";
            this.RegistarPrenda.Size = new System.Drawing.Size(157, 22);
            this.RegistarPrenda.Text = "RegistrarPrenda";
            this.RegistarPrenda.Click += new System.EventHandler(this.RegistarPrenda_Click);
            // 
            // Consultar
            // 
            this.Consultar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.IcnConsultarPrenda,
            this.ConsultarStock});
            this.Consultar.IconChar = FontAwesome.Sharp.IconChar.SearchMinus;
            this.Consultar.IconColor = System.Drawing.Color.Black;
            this.Consultar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Consultar.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Consultar.Name = "Consultar";
            this.Consultar.Size = new System.Drawing.Size(118, 52);
            this.Consultar.Text = "Consultar";
            // 
            // IcnConsultarPrenda
            // 
            this.IcnConsultarPrenda.IconChar = FontAwesome.Sharp.IconChar.SheetPlastic;
            this.IcnConsultarPrenda.IconColor = System.Drawing.Color.Black;
            this.IcnConsultarPrenda.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.IcnConsultarPrenda.Name = "IcnConsultarPrenda";
            this.IcnConsultarPrenda.Size = new System.Drawing.Size(180, 22);
            this.IcnConsultarPrenda.Text = "ConsultarPrenda";
            this.IcnConsultarPrenda.Click += new System.EventHandler(this.IcnConsultarPrenda_Click);
            // 
            // ConsultarStock
            // 
            this.ConsultarStock.IconChar = FontAwesome.Sharp.IconChar.Shopify;
            this.ConsultarStock.IconColor = System.Drawing.Color.Black;
            this.ConsultarStock.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.ConsultarStock.Name = "ConsultarStock";
            this.ConsultarStock.Size = new System.Drawing.Size(180, 22);
            this.ConsultarStock.Text = "ConsultarStock";
            this.ConsultarStock.Click += new System.EventHandler(this.ConsultarStock_Click);
            // 
            // Ayuda
            // 
            this.Ayuda.IconChar = FontAwesome.Sharp.IconChar.Question;
            this.Ayuda.IconColor = System.Drawing.Color.Black;
            this.Ayuda.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Ayuda.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Ayuda.Name = "Ayuda";
            this.Ayuda.Size = new System.Drawing.Size(101, 52);
            this.Ayuda.Text = "Ayuda";
            this.Ayuda.Click += new System.EventHandler(this.Ayuda_Click);
            // 
            // Salir
            // 
            this.Salir.IconChar = FontAwesome.Sharp.IconChar.Elementor;
            this.Salir.IconColor = System.Drawing.Color.Black;
            this.Salir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.Salir.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.Salir.Name = "Salir";
            this.Salir.Size = new System.Drawing.Size(89, 52);
            this.Salir.Text = "Salir";
            this.Salir.Click += new System.EventHandler(this.Salir_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menuStrip1.Size = new System.Drawing.Size(968, 109);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(339, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(269, 22);
            this.label1.TabIndex = 3;
            this.label1.Text = "Sistema Inventario EcoStyle";
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.ErrorImage")));
            this.pictureBox1.ImageLocation = "Ropa";
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(777, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(201, 106);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.ErrorImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.ErrorImage")));
            this.pictureBox2.ImageLocation = "Ropa";
            this.pictureBox2.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox2.InitialImage")));
            this.pictureBox2.Location = new System.Drawing.Point(0, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(201, 106);
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(968, 273);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip2);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fileSystemWatcher1)).EndInit();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.IO.FileSystemWatcher fileSystemWatcher1;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        protected internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private FontAwesome.Sharp.IconMenuItem Registar;
        private FontAwesome.Sharp.IconMenuItem RegistarPrenda;
        private FontAwesome.Sharp.IconMenuItem Consultar;
        private FontAwesome.Sharp.IconMenuItem IcnConsultarPrenda;
        private FontAwesome.Sharp.IconMenuItem Ayuda;
        private FontAwesome.Sharp.IconMenuItem Salir;
        private FontAwesome.Sharp.IconMenuItem ConsultarStock;
    }
}

