using System;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Media;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Modbus.Device;

namespace SupervisorioGDrives
{
    public partial class Form1 : Form
    {
        private SerialPort serialPort;
        private IModbusSerialMaster modbus;
        private bool conectado = false;
        private DateTime inicioLeitura;
        private const double LIMITE_CORRENTE = 250.0;
        private const double LIMITE_TENSAO = 850.0;

        // ☀️ CONTROLE DE TEMA (Iniciando por padrão no Modo Claro)
        private bool modoEscuro = false;

        // 🔲 PAINEL DO MENU SUPERIOR
        private Panel panelMenu;

        // 🔥 WEB & THREAD SAFETY
        private HttpListener listener;
        private readonly object webDataLock = new object();
        private double web_ua, web_ub, web_uc;
        private double web_ia, web_ib, web_ic;
        private bool rodandoWeb = false;

        public Form1()
        {
            InitializeComponent();
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;

            this.Load += Form1_Load;
            this.Resize += Form1_Resize;
            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBoxPortas.Items.AddRange(SerialPort.GetPortNames());
            if (comboBoxPortas.Items.Count > 0)
                comboBoxPortas.SelectedIndex = 0;

            InicializarGrafico(chartTensoes, "Tensões (V)", Color.Orange, Color.Purple, Color.Brown);
            InicializarGrafico(chartCorrentes, "Correntes (A)", Color.Red, Color.Green, Color.Blue);

            // 🏷️ Altera o texto dos labels dinamicamente conforme pedido
            lblTensaoX.Text = "Gráfico Tensão (s):";
            lblCorrenteX.Text = "Gráfico Corrente (s):";

            // 🌙 Configura o texto inicial do botão sugerindo a mudança para o oposto (Escuro)
            if (btnTema != null)
            {
                btnTema.Text = "Modo Escuro 🌙";
            }

            // 🔲 CRIAÇÃO DINÂMICA DO PAINEL DO MENU
            panelMenu = new Panel();
            this.Controls.Add(panelMenu);

            // Mover os controles que compõem o menu para dentro do painel
            Control[] controlesMenu = {
                lblPorta, comboBoxPortas, btnConectar, btnDesconectar, btnExportar, btnResetZoom, btnTema,
                lblTensaoX, numTensaoX, lblTensaoY, numTensaoY,
                lblCorrenteX, numCorrenteX, lblCorrenteY, numCorrenteY,
                lblTensao, txtTensaoAB, txtTensaoBC, txtTensaoCA,
                lblCorrente, txtCorrenteA, txtCorrenteB, txtCorrenteC
            };

            foreach (var ctrl in controlesMenu)
            {
                if (ctrl != null)
                {
                    this.Controls.Remove(ctrl);
                    panelMenu.Controls.Add(ctrl);
                }
            }

            // Garante que os gráficos nasçam estilizados com o tema claro correto
            EstilizarCoresGrafico(chartTensoes);
            EstilizarCoresGrafico(chartCorrentes);

            AjustarLayout();

            // 🔥 INICIA WEB
            IniciarWeb();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            AjustarLayout();
        }

        private void AjustarLayout()
        {
            if (this.WindowState == FormWindowState.Minimized) return;
            if (this.ClientSize.Width < 300 || this.ClientSize.Height < 300) return;

            int margem = 10;

            // --- CONFIGURAÇÃO DO PAINEL DO MENU ---
            if (panelMenu != null)
            {
                panelMenu.Location = new Point(0, 0);
                panelMenu.Width = this.ClientSize.Width;
                panelMenu.Height = 85;

                // Mantém a cor do menu legível de forma independente
                panelMenu.BackColor = Color.FromArgb(200, 200, 200);
            }

            // Atualiza a cor de fundo do formulário de acordo com o tema selecionado (Claro por padrão)
            this.BackColor = modoEscuro ? Color.FromArgb(25, 25, 25) : SystemColors.Control;

            int topo = 12;

            // --- LINHA 1: CONTROLES PRINCIPAIS ---
            lblPorta.Location = new Point(margem, topo);
            comboBoxPortas.Location = new Point(lblPorta.Right + 5, topo - 3);
            btnConectar.Location = new Point(comboBoxPortas.Right + margem, topo - 5);
            btnDesconectar.Location = new Point(btnConectar.Right + 5, topo - 5);
            btnExportar.Location = new Point(btnDesconectar.Right + 5, topo - 5);
            btnResetZoom.Location = new Point(btnExportar.Right + 5, topo - 5);

            if (btnTema != null)
            {
                btnTema.Location = new Point(btnResetZoom.Right + 5, topo - 5);
                btnTema.Size = new Size(110, 23);
            }

            int referenciaX = btnTema != null ? btnTema.Right : btnResetZoom.Right;

            lblTensaoX.Location = new Point(referenciaX + (margem * 2), topo);
            numTensaoX.Location = new Point(lblTensaoX.Right + 3, topo - 3);
            lblTensaoY.Location = new Point(numTensaoX.Right + margem, topo);
            numTensaoY.Location = new Point(lblTensaoY.Right + 2, topo - 3);

            lblCorrenteX.Location = new Point(numTensaoY.Right + (margem * 2), topo);
            numCorrenteX.Location = new Point(lblCorrenteX.Right + 2, topo - 3);
            lblCorrenteY.Location = new Point(numCorrenteX.Right + margem, topo);
            numCorrenteY.Location = new Point(lblCorrenteY.Right + 2, topo - 3);

            // --- LINHA 2: CAIXAS DE MEDIÇÃO ---
            int linhaMedicaoY = comboBoxPortas.Bottom + 12;

            lblTensao.Location = new Point(margem, linhaMedicaoY + 3);
            txtTensaoAB.Location = new Point(lblTensao.Right + 5, linhaMedicaoY);
            txtTensaoBC.Location = new Point(txtTensaoAB.Right + 5, linhaMedicaoY);
            txtTensaoCA.Location = new Point(txtTensaoBC.Right + 5, linhaMedicaoY);

            lblCorrente.Location = new Point(txtTensaoCA.Right + (margem * 3), linhaMedicaoY + 3);
            txtCorrenteA.Location = new Point(lblCorrente.Right + 5, linhaMedicaoY);
            txtCorrenteB.Location = new Point(txtCorrenteA.Right + 5, linhaMedicaoY);
            txtCorrenteC.Location = new Point(txtCorrenteB.Right + 5, linhaMedicaoY);

            // --- LINHA 3: GRÁFICOS ---
            int recuoLateral = 15;
            int espacoEntreGraficos = 15;
            int chartTop = panelMenu != null ? panelMenu.Bottom + 15 : linhaMedicaoY + 40;

            int alturaDisponivel = this.ClientSize.Height - chartTop - (2 * recuoLateral) - espacoEntreGraficos;
            int alturaGrafico = alturaDisponivel / 2;
            alturaGrafico = Math.Max(120, alturaGrafico);

            int larguraGrafico = this.ClientSize.Width - (2 * recuoLateral);
            larguraGrafico = Math.Max(200, larguraGrafico);

            chartTensoes.Location = new Point(recuoLateral, chartTop);
            chartTensoes.Size = new Size(larguraGrafico, alturaGrafico);

            chartCorrentes.Location = new Point(recuoLateral, chartTensoes.Bottom + espacoEntreGraficos);
            chartCorrentes.Size = new Size(larguraGrafico, alturaGrafico);
        }

        private void AtualizarGraficoIndependente(Chart chart, double valA, double valB, double valC, NumericUpDown numX, NumericUpDown numY)
        {
            double tempo = (DateTime.Now - inicioLeitura).TotalSeconds;

            AddPoint(chart, "FaseA", tempo, valA);
            AddPoint(chart, "FaseB", tempo, valB);
            AddPoint(chart, "FaseC", tempo, valC);

            var area = chart.ChartAreas[0];

            double janelaTempo = (double)numX.Value;
            area.AxisX.Maximum = tempo;
            area.AxisX.Minimum = (tempo > janelaTempo) ? (tempo - janelaTempo) : 0;

            if (!area.AxisY.ScaleView.IsZoomed)
            {
                area.AxisY.Minimum = 0;
                area.AxisY.Maximum = (double)numY.Value;
            }
        }

        private void AtualizarGrafico(Chart chart, double valA, double valB, double valC)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AtualizarGrafico(chart, valA, valB, valC)));
                return;
            }

            if (chart == chartTensoes)
            {
                AtualizarGraficoIndependente(chart, valA, valB, valC, numTensaoX, numTensaoY);
            }
            else if (chart == chartCorrentes)
            {
                AtualizarGraficoIndependente(chart, valA, valB, valC, numCorrenteX, numCorrenteY);
            }
        }

        private void InicializarGrafico(Chart chart, string titulo, Color corA, Color corB, Color corC)
        {
            chart.Series.Clear();
            chart.ChartAreas.Clear();
            chart.Titles.Clear();

            chart.Titles.Add(titulo);
            chart.Titles[0].Font = new Font("Arial", 12, FontStyle.Bold);

            var area = chart.ChartAreas.Add("Default");

            EstilizarCoresGrafico(chart);

            area.AxisX.ScrollBar.Enabled = true;
            area.AxisX.ScaleView.SmallScrollSize = 10;

            area.AxisX.Title = "Tempo (s)";
            area.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);

            if (titulo.Contains("(V)"))
            {
                area.AxisY.Title = "Tensão (V)";
            }
            else if (titulo.Contains("(A)"))
            {
                area.AxisY.Title = "Corrente (A)";
            }
            area.AxisY.TitleFont = new Font("Arial", 10, FontStyle.Bold);

            // Marca d'água
            chart.PostPaint += (sender, e) =>
            {
                string caminhoImagem = "logo_gdrives.png";

                if (!System.IO.File.Exists(caminhoImagem) && System.IO.File.Exists("../" + caminhoImagem))
                {
                    caminhoImagem = "../" + caminhoImagem;
                }

                if (System.IO.File.Exists(caminhoImagem))
                {
                    using (Bitmap originalBmp = new Bitmap(caminhoImagem))
                    {
                        using (Bitmap processadoBmp = new Bitmap(originalBmp.Width, originalBmp.Height))
                        {
                            int alphaFixo = 35;

                            for (int xPixel = 0; xPixel < originalBmp.Width; xPixel++)
                            {
                                for (int yPixel = 0; yPixel < originalBmp.Height; yPixel++)
                                {
                                    Color pixelOriginal = originalBmp.GetPixel(xPixel, yPixel);

                                    if (pixelOriginal.R < 30 && pixelOriginal.G < 30 && pixelOriginal.B < 30)
                                    {
                                        processadoBmp.SetPixel(xPixel, yPixel, Color.Transparent);
                                    }
                                    else
                                    {
                                        if (!modoEscuro)
                                        {
                                            if (pixelOriginal.R > 200 && pixelOriginal.G > 200 && pixelOriginal.B > 200)
                                            {
                                                processadoBmp.SetPixel(xPixel, yPixel, Color.FromArgb(alphaFixo, 0, 0, 0));
                                            }
                                            else if (pixelOriginal.R > 150 && pixelOriginal.G < 100 && pixelOriginal.B < 100)
                                            {
                                                processadoBmp.SetPixel(xPixel, yPixel, Color.FromArgb(alphaFixo, pixelOriginal.R, pixelOriginal.G, pixelOriginal.B));
                                            }
                                            else
                                            {
                                                processadoBmp.SetPixel(xPixel, yPixel, Color.FromArgb(alphaFixo, 0, 0, 0));
                                            }
                                        }
                                        else
                                        {
                                            processadoBmp.SetPixel(xPixel, yPixel, Color.FromArgb(alphaFixo, pixelOriginal.R, pixelOriginal.G, pixelOriginal.B));
                                        }
                                    }
                                }
                            }

                            int larguraDesejada = 160;
                            int alturaDesejada = (processadoBmp.Height * larguraDesejada) / processadoBmp.Width;

                            int recuoBordaX = 62;
                            int recuoBordaY = 60;

                            float xPos = chart.Width - larguraDesejada - recuoBordaX;
                            float yPos = chart.Height - alturaDesejada - recuoBordaY;

                            e.ChartGraphics.Graphics.DrawImage(
                                processadoBmp,
                                new Rectangle((int)xPos, (int)yPos, larguraDesejada, alturaDesejada)
                            );
                        }
                    }
                }
            };

            AddSerie(chart, "FaseA", corA);
            AddSerie(chart, "FaseB", corB);
            AddSerie(chart, "FaseC", corC);
        }

        private void EstilizarCoresGrafico(Chart chart)
        {
            var area = chart.ChartAreas[0];

            chart.BorderlineDashStyle = ChartDashStyle.Solid;
            chart.BorderlineWidth = 1;

            if (modoEscuro)
            {
                chart.BorderlineColor = Color.FromArgb(90, 90, 90);
                chart.BackColor = Color.FromArgb(30, 30, 30);
                area.BackColor = Color.FromArgb(20, 20, 20);
                chart.Titles[0].ForeColor = Color.White;

                // Eixo X (Modo Escuro)
                area.AxisX.LineColor = Color.DarkGray;
                area.AxisX.MajorGrid.LineColor = Color.FromArgb(50, 50, 50);
                area.AxisX.LabelStyle.ForeColor = Color.White;
                area.AxisX.TitleForeColor = Color.White; // 👈 Unidades em branco

                // Eixo Y (Modo Escuro)
                area.AxisY.LineColor = Color.Gray;
                area.AxisY.MajorGrid.LineColor = Color.FromArgb(50, 50, 50);
                area.AxisY.LabelStyle.ForeColor = Color.White;
                area.AxisY.TitleForeColor = Color.White; // 👈 Unidades em branco
            }
            else
            {
                chart.BorderlineColor = Color.FromArgb(140, 140, 140);
                chart.BackColor = Color.White;
                area.BackColor = Color.FromArgb(245, 245, 245);
                chart.Titles[0].ForeColor = Color.Black;

                // Eixo X (Modo Claro)
                area.AxisX.LineColor = Color.DarkGray;
                area.AxisX.MajorGrid.LineColor = Color.FromArgb(210, 210, 210);
                area.AxisX.LabelStyle.ForeColor = Color.Black;
                area.AxisX.TitleForeColor = Color.Black; // 👈 Unidades em preto

                // Eixo Y (Modo Claro)
                area.AxisY.LineColor = Color.DarkGray;
                area.AxisY.MajorGrid.LineColor = Color.FromArgb(210, 210, 210);
                area.AxisY.LabelStyle.ForeColor = Color.Black;
                area.AxisY.TitleForeColor = Color.Black; // 👈 Unidades em preto
            }
        }

        private void btnTema_Click(object sender, EventArgs e)
        {
            modoEscuro = !modoEscuro;
            btnTema.Text = modoEscuro ? "Modo Claro ☀️" : "Modo Escuro 🌙";

            EstilizarCoresGrafico(chartTensoes);
            EstilizarCoresGrafico(chartCorrentes);

            AjustarLayout();
        }

        private void AddSerie(Chart chart, string nome, Color cor)
        {
            var serie = chart.Series.Add(nome);
            serie.ChartType = SeriesChartType.Line;
            serie.ChartArea = "Default";
            serie.Color = cor;
            serie.BorderWidth = 2;
        }

        private async void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxPortas.SelectedItem == null)
                {
                    MessageBox.Show("Selecione uma porta COM antes de conectar.");
                    return;
                }

                if (conectado)
                {
                    MessageBox.Show("Já está conectado!");
                    return;
                }

                string porta = comboBoxPortas.SelectedItem.ToString();

                await Task.Run(() =>
                {
                    serialPort = new SerialPort(porta, 9600, Parity.None, 8, StopBits.One);
                    serialPort.Open();

                    modbus = ModbusSerialMaster.CreateRtu(serialPort);
                    modbus.Transport.ReadTimeout = 1500;
                });

                conectado = true;
                inicioLeitura = DateTime.Now;
                timer1.Start();

                MessageBox.Show("Conectado ao PL-M2 com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar (Porta incorreta ou em uso):\n" + ex.Message, "Falha de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);

                if (serialPort != null)
                {
                    try { if (serialPort.IsOpen) serialPort.Close(); } catch { }
                    serialPort.Dispose();
                    serialPort = null;
                }
                conectado = false;
            }
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            conectado = false;
            if (serialPort != null && serialPort.IsOpen)
                serialPort.Close();
        }

        private async void Timer1_Tick(object sender, EventArgs e)
        {
            if (!conectado) return;

            timer1.Stop();

            try
            {
                byte slaveId = 1;

                ushort[] dados = await Task.Run(() =>
                    modbus.ReadHoldingRegisters(
                        slaveId,
                        (ushort)(0x0024 - 1),
                        12));

                ushort escala = dados[0];
                int DPT = (sbyte)((escala >> 8) & 0xFF);
                int DCT = (sbyte)(escala & 0xFF);

                ushort uabRaw = dados[5];
                ushort ubcRaw = dados[6];
                ushort ucaRaw = dados[7];

                double ua = (uabRaw / 10000.0) * Math.Pow(10, DPT);
                double ub = (ubcRaw / 10000.0) * Math.Pow(10, DPT);
                double uc = (ucaRaw / 10000.0) * Math.Pow(10, DPT);

                short iaRaw = (short)dados[8];
                short ibRaw = (short)dados[9];
                short icRaw = (short)dados[10];

                double ia = (iaRaw / 10000.0) * Math.Pow(10, DCT);
                double ib = (ibRaw / 10000.0) * Math.Pow(10, DCT);
                double ic = (icRaw / 10000.0) * Math.Pow(10, DCT);

                AtualizarInterface(ua, ub, uc, ia, ib, ic);
                AtualizarGrafico(chartTensoes, ua, ub, uc);
                AtualizarGrafico(chartCorrentes, ia, ib, ic);
                VerificarAlarmes(ua, ub, uc, ia, ib, ic);

                lock (webDataLock)
                {
                    web_ua = ua; web_ub = ub; web_uc = uc;
                    web_ia = ia; web_ib = ib; web_ic = ic;
                }
            }
            catch (Exception ex)
            {
                conectado = false;
                timer1.Stop();

                if (serialPort != null)
                {
                    try { if (serialPort.IsOpen) serialPort.Close(); } catch { }
                    serialPort.Dispose();
                    serialPort = null;
                }

                MessageBox.Show("Perda de comunicação ou dispositivo incorreto:\n" + ex.Message, "Erro de Leitura", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (conectado) timer1.Start();
            }
        }

        private void AtualizarInterface(double ua, double ub, double uc, double ia, double ib, double ic)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AtualizarInterface(ua, ub, uc, ia, ib, ic)));
                return;
            }

            txtTensaoAB.Text = ua.ToString("0.0") + " V";
            txtTensaoBC.Text = ub.ToString("0.0") + " V";
            txtTensaoCA.Text = uc.ToString("0.0") + " V";
            txtCorrenteA.Text = ia.ToString("0.0") + " A";
            txtCorrenteB.Text = ib.ToString("0.0") + " A";
            txtCorrenteC.Text = ic.ToString("0.0") + " A";
        }

        private void AddPoint(Chart chart, string serie, double x, double y)
        {
            var s = chart.Series[serie];
            s.Points.AddXY(x, y);

            if (s.Points.Count > 3600)
                s.Points.RemoveAt(0);

            chart.ChartAreas[0].AxisX.LabelStyle.Format = "0";
            chart.ChartAreas[0].AxisX.Interval = 10;
        }

        private void VerificarAlarmes(double ua, double ub, double uc, double ia, double ib, double ic)
        {
            bool alarmeCorrente = ia > LIMITE_CORRENTE || ib > LIMITE_CORRENTE || ic > LIMITE_CORRENTE;
            bool alarmeTensao = ua > LIMITE_TENSAO || ub > LIMITE_TENSAO || uc > LIMITE_TENSAO;

            if (InvokeRequired)
            {
                Invoke(new Action(() => VerificarAlarmes(ua, ub, uc, ia, ib, ic)));
                return;
            }

            if (alarmeCorrente || alarmeTensao)
            {
                this.BackColor = Color.FromArgb(255, 80, 80);
                SystemSounds.Beep.Play();
            }
            else
            {
                // Agora retorna corretamente para o SystemColors.Control (fundo claro padrão)
                this.BackColor = modoEscuro ? Color.FromArgb(25, 25, 25) : SystemColors.Control;
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png";
                sfd.FileName = "Supervisorio_PL-M2_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    int width = Math.Max(chartTensoes.Width, chartCorrentes.Width);
                    int height = chartTensoes.Height + chartCorrentes.Height;

                    using (Bitmap bmp = new Bitmap(width, height))
                    {
                        using (Graphics g = Graphics.FromImage(bmp))
                        {
                            g.Clear(modoEscuro ? Color.Black : Color.White);
                            chartTensoes.DrawToBitmap(bmp, new Rectangle(0, 0, chartTensoes.Width, chartTensoes.Height));
                            chartCorrentes.DrawToBitmap(bmp, new Rectangle(0, chartTensoes.Height, chartCorrentes.Width, chartCorrentes.Height));
                            bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }

                    MessageBox.Show("Imagem exportada com sucesso!");
                }
            }
        }

        private void btnResetZoom_Click(object sender, EventArgs e)
        {
            chartTensoes.ChartAreas[0].AxisX.ScaleView.ZoomReset();
            chartTensoes.ChartAreas[0].AxisY.ScaleView.ZoomReset();
            chartCorrentes.ChartAreas[0].AxisX.ScaleView.ZoomReset();
            chartCorrentes.ChartAreas[0].AxisY.ScaleView.ZoomReset();
        }

        private void IniciarWeb()
        {
            rodandoWeb = true;
            Task.Run(async () =>
            {
                try
                {
                    listener = new HttpListener();
                    listener.Prefixes.Add("http://+:8080/");
                    listener.Start();

                    while (rodandoWeb)
                    {
                        HttpListenerContext ctx;
                        try
                        {
                            ctx = await listener.GetContextAsync();
                        }
                        catch (HttpListenerException) when (!rodandoWeb)
                        {
                            break;
                        }

                        using (var res = ctx.Response)
                        {
                            if (ctx.Request.Url.AbsolutePath == "/dados")
                            {
                                double ia, ib, ic;
                                lock (webDataLock)
                                {
                                    ia = web_ia; ib = web_ib; ic = web_ic;
                                }

                                string json = string.Format(CultureInfo.InvariantCulture,
                                    "{{\"ia\":{0:0.00},\"ib\":{1:0.00},\"ic\":{2:0.00},\"tempo\":\"{3}\"}}",
                                    ia, ib, ic, DateTime.Now.ToString("HH:mm:ss"));

                                byte[] buffer = Encoding.UTF8.GetBytes(json);
                                res.ContentType = "application/json";
                                res.OutputStream.Write(buffer, 0, buffer.Length);
                            }
                            else
                            {
                                string html = @"<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
<script src='https://cdn.jsdelivr.net/npm/chart.js'></script>
<style>
body { margin: 0; background: #111; color: white; font-family: Arial; text-align: center; }
h2 { padding: 20px; margin: 0; color: #00ff88; }
.cards { display: flex; justify-content: center; gap: 20px; margin: 20px; flex-wrap: wrap; }
.card { background: #222; width: 250px; padding: 20px; border-radius: 15px; box-shadow: 0 0 10px #000; }
.card h3 { margin-top: 0; color: #ccc; }
.valor { font-size: 48px; font-weight: bold; margin: 20px 0; }
.a { color: #00ff00; }
.b { color: #ffff00; }
.c { color: #00aaff; }
#box { width: 95%; height: 350px; margin: auto; background: #222; border-radius: 15px; padding: 10px; }
canvas { width: 100% !important; height: 100% !important; }
</style>
</head>
<body>
<h2>SUPERVISÓRIO GDRIVES</h2>
<div class='cards'>
    <div class='card'>
        <h3>FASE U</h3>
        <div id='iaTxt' class='valor a'>0.0</div>
        <div>A</div>
    </div>
    <div class='card'>
        <h3>FASE V</h3>
        <div id='ibTxt' class='valor b'>0.0</div>
        <div>A</div>
    </div>
    <div class='card'>
        <h3>FASE W</h3>
        <div id='icTxt' class='valor c'>0.0</div>
        <div>A</div>
    </div>
</div>
<div id='box'>
    <canvas id='g'></canvas>
</div>
<script>
const ctx = document.getElementById('g').getContext('2d');
const chart = new Chart(ctx, {
    type: 'line',
    data: {
        labels: [],
        datasets: [
            { label: 'Fase A', data: [], borderColor: '#00ff00', tension: 0.3 },
            { label: 'Fase B', data: [], borderColor: '#ffff00', tension: 0.3 },
            { label: 'Fase C', data: [], borderColor: '#00aaff', tension: 0.3 }
        ]
    },
    options: {
        responsive: true,
        animation: false,
        plugins: { legend: { labels: { color: 'white' } } },
        scales: {
            x: { ticks: { color: 'white', maxRotation: 0, callback: function(val, idx) { return idx % 10 === 0 ? this.getLabelForValue(val) : ''; } } },
            y: { ticks: { color: 'white' }, beginAtZero: false }
        }
    }
});
setInterval(async () => {
    try {
        let r = await fetch('/dados');
        let d = await r.json();
        let ia = parseFloat(d.ia);
        let ib = parseFloat(d.ib);
        let ic = parseFloat(d.ic);
        document.getElementById('iaTxt').innerText = ia.toFixed(1);
        document.getElementById('ibTxt').innerText = ib.toFixed(1);
        document.getElementById('icTxt').innerText = ic.toFixed(1);
        chart.data.labels.push(d.tempo);
        chart.data.datasets[0].data.push(ia);
        chart.data.datasets[1].data.push(ib);
        chart.data.datasets[2].data.push(ic);
        if (chart.data.labels.length > 200) {
            chart.data.labels.shift();
            chart.data.datasets.forEach(x => x.data.shift());
        }
        let valores = [...chart.data.datasets[0].data, ...chart.data.datasets[1].data, ...chart.data.datasets[2].data];
        let min = Math.min(...valores);
        let max = Math.max(...valores);
        chart.options.scales.y.min = min - 3;
        chart.options.scales.y.max = max + 3;
        chart.update();
    } catch(e) { console.log(e); }
}, 1000);
</script>
</body>
</html>";

                                byte[] buffer = Encoding.UTF8.GetBytes(html);
                                res.ContentType = "text/html";
                                res.OutputStream.Write(buffer, 0, buffer.Length);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (rodandoWeb)
                        MessageBox.Show("Erro Web: " + ex.Message);
                }
            });
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
            conectado = false;
            rodandoWeb = false;

            if (serialPort != null && serialPort.IsOpen)
                serialPort.Close();

            if (listener != null)
            {
                try
                {
                    listener.Abort();
                }
                catch { }
            }
        }
    }
}