using System;
using Microsoft.Win32;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using System.Drawing.Printing;
using ServidorImpressoraPDV.Properties; // Garante acesso às configurações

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

            // 1. CARREGAR CONFIGURAÇÕES SALVAS
            txtPorta.Text = Settings.Default.PortaPadrao;
            cmbImpressoras.Text = Settings.Default.UltimaImpressora;

            // 2. VERIFICAR REGISTRO DO WINDOWS
            VerificarRegistroAutoStart();

            // 3. INICIAR SERVIDOR AUTOMATICAMENTE (Se foi configurado)
            // Usamos um pequeno atraso para garantir que a interface carregou
            this.Shown += (s, e) => {
                if (Settings.Default.ServidorAutoStart)
                {
                    StartServer();
                    // 4. INICIAR MINIMIZADO
                    this.Hide();
                }
            };
        }

        private void StartServer()
        {
            try
            {
                int porta = int.Parse(txtPorta.Text);
                string printer = cmbImpressoras.SelectedItem.ToString();

                _server = new TcpListener(IPAddress.Any, porta);
                _server.Start();
                _is_running = true;

                _serverThread = new Thread(() => ServidorLoop(printer)) { IsBackground = true };
                _serverThread.Start();

                // SALVAR ESTADO PARA A PRÓXIMA VEZ
                Settings.Default.UltimaImpressora = printer;
                Settings.Default.PortaPadrao = porta.ToString();
                Settings.Default.ServidorAutoStart = true;
                Settings.Default.Save();

                btnControle.Text = "Parar Servidor";
                btnControle.BackColor = System.Drawing.Color.Tomato;
                Log($"[*] Servidor ATIVO na porta {porta}");
            }
            catch (Exception ex) { MessageBox.Show("Erro ao iniciar: " + ex.Message); }
        }

        private void StopServer()
        {
            _is_running = false;
            _server?.Stop();
            Settings.Default.ServidorAutoStart = false; // Cliente parou manualmente
            Settings.Default.Save();

            btnControle.Text = "Iniciar Servidor";
            btnControle.BackColor = System.Drawing.Color.CornflowerBlue;
            Log("[!] Servidor Parado manualmente.");
        }

        // --- RESTANTE DO CÓDIGO (ServidorLoop, Log, etc - Mantenha os mesmos) ---

        private void ServidorLoop(string printerName)
        {
            while (_is_running)
            {
                try
                {
                    if (!_server.Pending()) { Thread.Sleep(100); continue; }
                    using (TcpClient client = _server.AcceptTcpClient())
                    using (NetworkStream stream = client.GetStream())
                    {
                        Log($"[+] Impressão de: {client.Client.RemoteEndPoint}");
                        byte[] buffer = new byte[16384];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0) RawPrinterHelper.SendBytesToPrinter(printerName, buffer, bytesRead);
                    }
                }
                catch { }
            }
        }

        private void ListarImpressoras()
        {
            cmbImpressoras.Items.Clear();
            foreach (string p in PrinterSettings.InstalledPrinters) cmbImpressoras.Items.Add(p);
            if (cmbImpressoras.Items.Count > 0 && cmbImpressoras.SelectedIndex == -1)
                cmbImpressoras.SelectedIndex = 0;
        }

        private void Log(string m)
        {
            if (lstLog.InvokeRequired) lstLog.Invoke(new Action(() => Log(m)));
            else { lstLog.Items.Add($"{DateTime.Now:HH:mm:ss} - {m}"); lstLog.TopIndex = lstLog.Items.Count - 1; }
        }

        private void btnControle_Click(object sender, EventArgs e) { if (!_is_running) StartServer(); else StopServer(); }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing) { e.Cancel = true; this.Hide(); }
        }

        private void niTray_MouseDoubleClick(object sender, MouseEventArgs e) { this.Show(); this.WindowState = FormWindowState.Normal; }
        private void sairToolStripMenuItem_Click(object sender, EventArgs e) { _is_running = false; Application.Exit(); }
        private void abrirToolStripMenuItem_Click(object sender, EventArgs e) { this.Show(); this.WindowState = FormWindowState.Normal; }

        private void VerificarRegistroAutoStart()
        {
            try
            {
                string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(path, false))
                {
                    chkAutoStart.Checked = key?.GetValue("ServidorImpressoraPDV") != null;
                }
            }
            catch { }
        }

        private void chkAutoStart_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                string path = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";
                RegistryKey key = Registry.CurrentUser.OpenSubKey(path, true);
                if (chkAutoStart.Checked) key.SetValue("ServidorImpressoraPDV", Application.ExecutablePath);
                else key.DeleteValue("ServidorImpressoraPDV", false);
            }
            catch (Exception ex) { MessageBox.Show("Erro Registro: " + ex.Message); }
        }
    }
}