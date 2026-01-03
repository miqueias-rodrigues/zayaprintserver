using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.Drawing.Printing;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using Microsoft.Win32;
using ServidorImpressoraPDV.Properties;

namespace ServidorImpressoraPDV
{
    public partial class Form1 : Form
    {
        private TcpListener _server;
        private Thread _serverThread;
        private bool _is_running = false;

        public Form1()
        {
            InitializeComponent();
            ListarImpressoras();
            CarregarConfiguracoes();

            // Lógica para iniciar minimizado e automático
            this.Shown += (s, e) => {
                if (Settings.Default.ServidorAutoStart)
                {
                    StartServer();
                    this.Hide();
                }
            };
        }

        // --- MOTOR DE IMPRESSÃO DUPLA ---
        private void StartServer()
        {
            try
            {
                int porta = int.Parse(txtPorta.Text);
                string p1 = cmbImpressoras.Text;
                string p2 = cmbImpressora2.Text;

                _server = new TcpListener(IPAddress.Any, porta);
                _server.Start();
                _is_running = true;

                _serverThread = new Thread(() => {
                    while (_is_running)
                    {
                        try
                        {
                            if (!_server.Pending()) { Thread.Sleep(100); continue; }
                            using (TcpClient client = _server.AcceptTcpClient())
                            using (NetworkStream stream = client.GetStream())
                            {
                                byte[] buffer = new byte[16384];
                                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                                if (bytesRead > 0)
                                {
                                    RawPrinterHelper.SendBytesToPrinter(p1, buffer, bytesRead);
                                    if (!string.IsNullOrEmpty(p2))
                                        RawPrinterHelper.SendBytesToPrinter(p2, buffer, bytesRead);
                                }
                            }
                        }
                        catch { }
                    }
                })
                { IsBackground = true };
                _serverThread.Start();

                SalvarConfiguracoes();
                btnControle.Text = "Parar Servidor";
                Log($"[*] Servidor ON na porta {porta}");
            }
            catch (Exception ex) { MessageBox.Show("Erro ao iniciar: " + ex.Message); }
        }

        // --- FUNÇÕES DE REDE E SISTEMA ---

        // Ação do Botão "Fixar IP" (No seu Designer é o button2)
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string cmd = $"interface ipv4 set address name=\"Ethernet\" static {txtIPFixo.Text} {txtMascara.Text} {txtGateway.Text}";
                Process.Start(new ProcessStartInfo("netsh", cmd) { Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden });
                Log($"[!] Solicitado IP Fixo: {txtIPFixo.Text}");
                SalvarConfiguracoes();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao fixar IP: " + ex.Message); }
        }

        private void btnResetSpooler_Click(object sender, EventArgs e)
        {
            try
            {
                Log("[*] Reiniciando Spooler...");
                string cmd = "/c net stop spooler & del /Q /F /S \"%systemroot%\\System32\\Spool\\Printers\\*.*\" & net start spooler";
                Process.Start(new ProcessStartInfo("cmd.exe", cmd) { Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden });
                Log("[+] Spooler limpo e reiniciado!");
            }
            catch { MessageBox.Show("Execute como Administrador!"); }
        }

        // --- AUXILIARES ---
        private void ListarImpressoras()
        {
            cmbImpressoras.Items.Clear();
            cmbImpressora2.Items.Clear();
            foreach (string p in PrinterSettings.InstalledPrinters)
            {
                cmbImpressoras.Items.Add(p);
                cmbImpressora2.Items.Add(p);
            }
        }

        private void CarregarConfiguracoes()
        {
            cmbImpressoras.Text = Settings.Default.UltimaImpressora;
            cmbImpressora2.Text = Settings.Default.UltimaImpressora2;
            txtPorta.Text = Settings.Default.PortaPadrao;
            txtIPFixo.Text = Settings.Default.IPFixo;
            txtMascara.Text = Settings.Default.Mascara;
            txtGateway.Text = Settings.Default.Gateway;
            chkAutoStart.Checked = Settings.Default.ServidorAutoStart;
        }

        private void SalvarConfiguracoes()
        {
            Settings.Default.UltimaImpressora = cmbImpressoras.Text;
            Settings.Default.UltimaImpressora2 = cmbImpressora2.Text;
            Settings.Default.PortaPadrao = txtPorta.Text;
            Settings.Default.IPFixo = txtIPFixo.Text;
            Settings.Default.Mascara = txtMascara.Text;
            Settings.Default.Gateway = txtGateway.Text;
            Settings.Default.ServidorAutoStart = chkAutoStart.Checked;
            Settings.Default.Save();
        }

        private void Log(string m)
        {
            if (lstLog.InvokeRequired) lstLog.Invoke(new Action(() => Log(m)));
            else { lstLog.Items.Add($"{DateTime.Now:HH:mm:ss} - {m}"); lstLog.TopIndex = lstLog.Items.Count - 1; }
        }

        // --- EVENTOS EXIGIDOS PELO DESIGNER (Para evitar erro CS0103) ---
        private void btnControle_Click(object sender, EventArgs e) { if (!_is_running) StartServer(); else StopServer(); }
        private void StopServer() { _is_running = false; _server?.Stop(); btnControle.Text = "Iniciar Servidor"; Log("[!] Servidor Parado."); }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e) { if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; this.Hide(); } }
        private void niTray_MouseDoubleClick(object sender, MouseEventArgs e) { this.Show(); this.WindowState = FormWindowState.Normal; }
        private void abrirToolStripMenuItem_Click(object sender, EventArgs e) { this.Show(); this.WindowState = FormWindowState.Normal; }
        private void sairToolStripMenuItem_Click(object sender, EventArgs e) { _is_running = false; Application.Exit(); }

        private void chkAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                RegistryKey key = Registry.CurrentUser.OpenSubKey(path, true);
                if (chkAutoStart.Checked) key.SetValue("ZayaServerPrint", Application.ExecutablePath);
                else key.DeleteValue("ZayaServerPrint", false);
                Settings.Default.ServidorAutoStart = chkAutoStart.Checked;
                Settings.Default.Save();
            }
            catch { }
        }

        // Métodos vazios para cliques acidentais no designer (evita erros de compilação)
        private void cmbImpressoras_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click_1(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}