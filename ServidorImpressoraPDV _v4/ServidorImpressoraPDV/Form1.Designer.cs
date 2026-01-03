namespace ServidorImpressoraPDV
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            cmbImpressoras = new ComboBox();
            txtPorta = new TextBox();
            btnControle = new Button();
            lstLog = new ListBox();
            niTray = new NotifyIcon(components);
            cmsTray = new ContextMenuStrip(components);
            abrirToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            label2 = new Label();
            chkAutoStart = new CheckBox();
            cmbImpressora2 = new ComboBox();
            label3 = new Label();
            btnResetSpooler = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            txtMascara = new TextBox();
            txtGateway = new TextBox();
            txtIPFixo = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnFixarIP = new Button();
            tabPage3 = new TabPage();
            cmsTray.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage3.SuspendLayout();
            SuspendLayout();
            // 
            // cmbImpressoras
            // 
            cmbImpressoras.FormattingEnabled = true;
            cmbImpressoras.Location = new Point(181, 25);
            cmbImpressoras.Name = "cmbImpressoras";
            cmbImpressoras.Size = new Size(121, 25);
            cmbImpressoras.TabIndex = 0;
            cmbImpressoras.SelectedIndexChanged += cmbImpressoras_SelectedIndexChanged;
            // 
            // txtPorta
            // 
            txtPorta.Location = new Point(409, 25);
            txtPorta.Name = "txtPorta";
            txtPorta.Size = new Size(100, 25);
            txtPorta.TabIndex = 1;
            txtPorta.Text = "9100";
            // 
            // btnControle
            // 
            btnControle.Location = new Point(390, 453);
            btnControle.Name = "btnControle";
            btnControle.Size = new Size(125, 36);
            btnControle.TabIndex = 2;
            btnControle.Text = "Iniciar Servidor";
            btnControle.UseVisualStyleBackColor = true;
            btnControle.Click += btnControle_Click;
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(6, 144);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(608, 259);
            lstLog.TabIndex = 3;
            // 
            // niTray
            // 
            niTray.Icon = (Icon)resources.GetObject("niTray.Icon");
            niTray.Text = "ZayaServerPrint";
            niTray.Visible = true;
            niTray.MouseDoubleClick += niTray_MouseDoubleClick;
            // 
            // cmsTray
            // 
            cmsTray.Items.AddRange(new ToolStripItem[] { abrirToolStripMenuItem, sairToolStripMenuItem });
            cmsTray.Name = "cmsTray";
            cmsTray.Size = new Size(101, 48);
            // 
            // abrirToolStripMenuItem
            // 
            abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            abrirToolStripMenuItem.Size = new Size(100, 22);
            abrirToolStripMenuItem.Text = "Abrir";
            abrirToolStripMenuItem.Click += abrirToolStripMenuItem_Click;
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(100, 22);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 25);
            label1.Name = "label1";
            label1.Size = new Size(144, 17);
            label1.TabIndex = 4;
            label1.Text = "Selecione a Impressora";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(339, 25);
            label2.Name = "label2";
            label2.Size = new Size(42, 17);
            label2.TabIndex = 5;
            label2.Text = "Porta:";
            label2.Click += label2_Click;
            // 
            // chkAutoStart
            // 
            chkAutoStart.AutoSize = true;
            chkAutoStart.Location = new Point(34, 31);
            chkAutoStart.Name = "chkAutoStart";
            chkAutoStart.Size = new Size(159, 21);
            chkAutoStart.TabIndex = 6;
            chkAutoStart.Text = "Iniciar com o Windows";
            chkAutoStart.UseVisualStyleBackColor = true;
            chkAutoStart.CheckedChanged += chkAutoStart_CheckedChanged;
            // 
            // cmbImpressora2
            // 
            cmbImpressora2.FormattingEnabled = true;
            cmbImpressora2.Location = new Point(181, 80);
            cmbImpressora2.Name = "cmbImpressora2";
            cmbImpressora2.Size = new Size(121, 25);
            cmbImpressora2.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 80);
            label3.Name = "label3";
            label3.Size = new Size(144, 17);
            label3.TabIndex = 8;
            label3.Text = "Selecione a Impressora";
            // 
            // btnResetSpooler
            // 
            btnResetSpooler.Location = new Point(110, 453);
            btnResetSpooler.Name = "btnResetSpooler";
            btnResetSpooler.Size = new Size(125, 36);
            btnResetSpooler.TabIndex = 10;
            btnResetSpooler.Text = "Reiniciar Spooler";
            btnResetSpooler.UseVisualStyleBackColor = true;
            btnResetSpooler.Click += btnResetSpooler_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(2, -1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(628, 439);
            tabControl1.TabIndex = 11;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(cmbImpressoras);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(cmbImpressora2);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(lstLog);
            tabPage1.Controls.Add(txtPorta);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(620, 409);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Impressão";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtMascara);
            tabPage2.Controls.Add(txtGateway);
            tabPage2.Controls.Add(txtIPFixo);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(btnFixarIP);
            tabPage2.Location = new Point(4, 26);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(620, 409);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Rede";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // txtMascara
            // 
            txtMascara.Location = new Point(226, 89);
            txtMascara.Name = "txtMascara";
            txtMascara.Size = new Size(157, 25);
            txtMascara.TabIndex = 6;
            // 
            // txtGateway
            // 
            txtGateway.Location = new Point(226, 147);
            txtGateway.Name = "txtGateway";
            txtGateway.Size = new Size(157, 25);
            txtGateway.TabIndex = 5;
            // 
            // txtIPFixo
            // 
            txtIPFixo.Location = new Point(226, 37);
            txtIPFixo.Name = "txtIPFixo";
            txtIPFixo.Size = new Size(157, 25);
            txtIPFixo.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(276, 127);
            label6.Name = "label6";
            label6.Size = new Size(57, 17);
            label6.TabIndex = 3;
            label6.Text = "Gateway";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(271, 69);
            label5.Name = "label5";
            label5.Size = new Size(62, 17);
            label5.TabIndex = 2;
            label5.Text = "Mascara ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(295, 17);
            label4.Name = "label4";
            label4.Size = new Size(18, 17);
            label4.TabIndex = 1;
            label4.Text = "IP";
            label4.Click += label4_Click_1;
            // 
            // btnFixarIP
            // 
            btnFixarIP.Location = new Point(248, 209);
            btnFixarIP.Name = "btnFixarIP";
            btnFixarIP.Size = new Size(100, 32);
            btnFixarIP.TabIndex = 0;
            btnFixarIP.Text = "Fixar IP";
            btnFixarIP.UseVisualStyleBackColor = true;
            btnFixarIP.Click += button2_Click;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(chkAutoStart);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(620, 411);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Configurações";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(631, 510);
            Controls.Add(tabControl1);
            Controls.Add(btnResetSpooler);
            Controls.Add(btnControle);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "ZayaServerPrint";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            cmsTray.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cmbImpressoras;
        private TextBox txtPorta;
        private Button btnControle;
        private ListBox lstLog;
        private NotifyIcon niTray;
        private ContextMenuStrip cmsTray;
        private ToolStripMenuItem abrirToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private Label label1;
        private Label label2;
        private CheckBox chkAutoStart;
        private ComboBox cmbImpressora2;
        private Label label3;
        private Button btnResetSpooler;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button btnFixarIP;
        private TextBox txtMascara;
        private TextBox txtGateway;
        private TextBox txtIPFixo;
    }
}
