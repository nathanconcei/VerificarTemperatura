namespace VerificarTemperatura
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblGraus = new System.Windows.Forms.Label();
            this.txbGraus = new System.Windows.Forms.TextBox();
            this.btnVerificarClima = new System.Windows.Forms.Button();
            this.pibResultado = new System.Windows.Forms.PictureBox();
            this.lblDateTimeNow = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pibResultado)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("MS Reference Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitulo.Location = new System.Drawing.Point(20, 21);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(212, 34);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Verificar Clima";
            // 
            // lblGraus
            // 
            this.lblGraus.AutoSize = true;
            this.lblGraus.Font = new System.Drawing.Font("MS Reference Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGraus.ForeColor = System.Drawing.SystemColors.Control;
            this.lblGraus.Location = new System.Drawing.Point(22, 72);
            this.lblGraus.Name = "lblGraus";
            this.lblGraus.Size = new System.Drawing.Size(89, 20);
            this.lblGraus.TabIndex = 1;
            this.lblGraus.Text = "Graus C°:";
            // 
            // txbGraus
            // 
            this.txbGraus.Location = new System.Drawing.Point(117, 72);
            this.txbGraus.Name = "txbGraus";
            this.txbGraus.Size = new System.Drawing.Size(114, 20);
            this.txbGraus.TabIndex = 2;
            // 
            // btnVerificarClima
            // 
            this.btnVerificarClima.Location = new System.Drawing.Point(26, 107);
            this.btnVerificarClima.Name = "btnVerificarClima";
            this.btnVerificarClima.Size = new System.Drawing.Size(205, 23);
            this.btnVerificarClima.TabIndex = 3;
            this.btnVerificarClima.Text = "Verificar Clima";
            this.btnVerificarClima.UseVisualStyleBackColor = true;
            this.btnVerificarClima.Click += new System.EventHandler(this.btnVerificarClima_Click);
            // 
            // pibResultado
            // 
            this.pibResultado.Location = new System.Drawing.Point(26, 156);
            this.pibResultado.Name = "pibResultado";
            this.pibResultado.Size = new System.Drawing.Size(205, 106);
            this.pibResultado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibResultado.TabIndex = 4;
            this.pibResultado.TabStop = false;
            // 
            // lblDateTimeNow
            // 
            this.lblDateTimeNow.AutoSize = true;
            this.lblDateTimeNow.ForeColor = System.Drawing.SystemColors.Control;
            this.lblDateTimeNow.Location = new System.Drawing.Point(26, 289);
            this.lblDateTimeNow.Name = "lblDateTimeNow";
            this.lblDateTimeNow.Size = new System.Drawing.Size(0, 13);
            this.lblDateTimeNow.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(260, 326);
            this.Controls.Add(this.lblDateTimeNow);
            this.Controls.Add(this.pibResultado);
            this.Controls.Add(this.btnVerificarClima);
            this.Controls.Add(this.txbGraus);
            this.Controls.Add(this.lblGraus);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "ClimaShow";
            ((System.ComponentModel.ISupportInitialize)(this.pibResultado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblGraus;
        private System.Windows.Forms.TextBox txbGraus;
        private System.Windows.Forms.Button btnVerificarClima;
        private System.Windows.Forms.PictureBox pibResultado;
        private System.Windows.Forms.Label lblDateTimeNow;
    }
}

