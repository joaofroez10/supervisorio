namespace SupervisorioGDrives
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lblPorta = new System.Windows.Forms.Label();
            this.comboBoxPortas = new System.Windows.Forms.ComboBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.btnDesconectar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnResetZoom = new System.Windows.Forms.Button();
            this.lblTensao = new System.Windows.Forms.Label();
            this.txtTensaoAB = new System.Windows.Forms.TextBox();
            this.txtTensaoBC = new System.Windows.Forms.TextBox();
            this.txtTensaoCA = new System.Windows.Forms.TextBox();
            this.lblCorrente = new System.Windows.Forms.Label();
            this.txtCorrenteA = new System.Windows.Forms.TextBox();
            this.txtCorrenteB = new System.Windows.Forms.TextBox();
            this.txtCorrenteC = new System.Windows.Forms.TextBox();
            this.chartTensoes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartCorrentes = new System.Windows.Forms.DataVisualization.Charting.Chart();

            // 🛠️ CONTROLES INDEPENDENTES PARA TENSÃO
            this.lblTensaoX = new System.Windows.Forms.Label();
            this.numTensaoX = new System.Windows.Forms.NumericUpDown();
            this.lblTensaoY = new System.Windows.Forms.Label();
            this.numTensaoY = new System.Windows.Forms.NumericUpDown();

            // 🛠️ CONTROLES INDEPENDENTES PARA CORRENTE
            this.lblCorrenteX = new System.Windows.Forms.Label();
            this.numCorrenteX = new System.Windows.Forms.NumericUpDown();
            this.lblCorrenteY = new System.Windows.Forms.Label();
            this.numCorrenteY = new System.Windows.Forms.NumericUpDown();

            ((System.ComponentModel.ISupportInitialize)(this.chartTensoes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCorrentes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTensaoX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTensaoY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCorrenteX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCorrenteY)).BeginInit();
            this.SuspendLayout();

            // Configurações padrão dos elementos antigos
            this.lblPorta.AutoSize = true; this.lblPorta.Text = "Porta COM:";
            this.comboBoxPortas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.comboBoxPortas.Size = new System.Drawing.Size(121, 21);
            this.btnConectar.Text = "Conectar"; this.btnConectar.UseVisualStyleBackColor = true; this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            this.btnDesconectar.Text = "Desconectar"; this.btnDesconectar.UseVisualStyleBackColor = true; this.btnDesconectar.Click += new System.EventHandler(this.btnDesconectar_Click);
            this.btnExportar.Text = "Exportar Gráfico"; this.btnExportar.UseVisualStyleBackColor = true; this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            this.btnResetZoom.Text = "Resetar Zoom"; this.btnResetZoom.UseVisualStyleBackColor = true; this.btnResetZoom.Click += new System.EventHandler(this.btnResetZoom_Click);
            this.lblTensao.AutoSize = true; this.lblTensao.Text = "Tensões:";
            this.txtTensaoAB.ReadOnly = true; this.txtTensaoAB.Size = new System.Drawing.Size(80, 20);
            this.txtTensaoBC.ReadOnly = true; this.txtTensaoBC.Size = new System.Drawing.Size(80, 20);
            this.txtTensaoCA.ReadOnly = true; this.txtTensaoCA.Size = new System.Drawing.Size(80, 20);
            this.lblCorrente.AutoSize = true; this.lblCorrente.Text = "Correntes:";
            this.txtCorrenteA.ReadOnly = true; this.txtCorrenteA.Size = new System.Drawing.Size(80, 20);
            this.txtCorrenteB.ReadOnly = true; this.txtCorrenteB.Size = new System.Drawing.Size(80, 20);
            this.txtCorrenteC.ReadOnly = true; this.txtCorrenteC.Size = new System.Drawing.Size(80, 20);
            this.chartTensoes.Name = "chartTensoes";
            this.chartCorrentes.Name = "chartCorrentes";

            // ⚡ Eixos Tensão (Padrão: 60s, Máx 500V)
            this.lblTensaoX.AutoSize = true; this.lblTensaoX.Text = "GRÁFICO V (s):";
            this.numTensaoX.Minimum = 10; this.numTensaoX.Maximum = 3600; this.numTensaoX.Value = 60; this.numTensaoX.Size = new System.Drawing.Size(55, 20);
            this.lblTensaoY.AutoSize = true; this.lblTensaoY.Text = "Máx V:";
            this.numTensaoY.Minimum = 10; this.numTensaoY.Maximum = 1000; this.numTensaoY.Value = 500; this.numTensaoY.Size = new System.Drawing.Size(55, 20);

            // ⚡ Eixos Corrente (Padrão: 60s, Máx 250A)
            this.lblCorrenteX.AutoSize = true; this.lblCorrenteX.Text = "GRÁFICO A (s):";
            this.numCorrenteX.Minimum = 10; this.numCorrenteX.Maximum = 3600; this.numCorrenteX.Value = 60; this.numCorrenteX.Size = new System.Drawing.Size(55, 20);
            this.lblCorrenteY.AutoSize = true; this.lblCorrenteY.Text = "Máx A:";
            this.numCorrenteY.Minimum = 5; this.numCorrenteY.Maximum = 2000; this.numCorrenteY.Value = 250; this.numCorrenteY.Size = new System.Drawing.Size(55, 20);

            // Form1
            this.btnTema = new System.Windows.Forms.Button();
            // ...
            this.btnTema.Text = "Modo Claro ☀️";
            this.btnTema.UseVisualStyleBackColor = true;
            this.btnTema.Click += new System.EventHandler(this.btnTema_Click);
            // ...
            this.Controls.Add(this.btnTema);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 520);

            this.Controls.Add(this.lblTensaoX); this.Controls.Add(this.numTensaoX);
            this.Controls.Add(this.lblTensaoY); this.Controls.Add(this.numTensaoY);
            this.Controls.Add(this.lblCorrenteX); this.Controls.Add(this.numCorrenteX);
            this.Controls.Add(this.lblCorrenteY); this.Controls.Add(this.numCorrenteY);

            this.Controls.Add(this.chartCorrentes); this.Controls.Add(this.chartTensoes);
            this.Controls.Add(this.txtCorrenteC); this.Controls.Add(this.txtCorrenteB);
            this.Controls.Add(this.txtCorrenteA);
            this.Controls.Add(this.lblCorrente);
            this.Controls.Add(this.txtTensaoCA);
            this.Controls.Add(this.txtTensaoBC);
            this.Controls.Add(this.txtTensaoAB);
            this.Controls.Add(this.lblTensao);
            this.Controls.Add(this.btnResetZoom);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnDesconectar);
            this.Controls.Add(this.btnConectar);
            this.Controls.Add(this.comboBoxPortas);
            this.Controls.Add(this.lblPorta);
            this.Name = "Form1";
            this.Text = "Supervisório GDrives - PL-M2";
            ((System.ComponentModel.ISupportInitialize)(this.chartTensoes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCorrentes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTensaoX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTensaoY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCorrenteX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCorrenteY)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lblPorta;
        private System.Windows.Forms.ComboBox comboBoxPortas;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Button btnDesconectar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnResetZoom;
        private System.Windows.Forms.Label lblTensao;
        private System.Windows.Forms.TextBox txtTensaoAB;
        private System.Windows.Forms.TextBox txtTensaoBC;
        private System.Windows.Forms.TextBox txtTensaoCA;
        private System.Windows.Forms.Label lblCorrente;
        private System.Windows.Forms.TextBox txtCorrenteA;
        private System.Windows.Forms.TextBox txtCorrenteB;
        private System.Windows.Forms.TextBox txtCorrenteC;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTensoes;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCorrentes;

        // Declarações dos novos objetos separados
        private System.Windows.Forms.Label lblTensaoX;
        private System.Windows.Forms.NumericUpDown numTensaoX;
        private System.Windows.Forms.Label lblTensaoY;
        private System.Windows.Forms.NumericUpDown numTensaoY;
        private System.Windows.Forms.Label lblCorrenteX;
        private System.Windows.Forms.NumericUpDown numCorrenteX;
        private System.Windows.Forms.Label lblCorrenteY;
        private System.Windows.Forms.NumericUpDown numCorrenteY;
        private System.Windows.Forms.Button btnTema;
    }
}