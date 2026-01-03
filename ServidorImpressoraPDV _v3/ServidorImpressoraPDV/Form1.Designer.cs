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
            cmsTray.SuspendLayout();
            SuspendLayout();
            // 
            // cmbImpressoras
            // 
            cmbImpressoras.FormattingEnabled = true;
            cmbImpressoras.Location = new Point(237, 31);
            cmbImpressoras.Name = "cmbImpressoras";
            cmbImpressoras.Size = new Size(121, 25);
            cmbImpressoras.TabIndex = 0;
            // 
            // txtPorta
            // 
            txtPorta.Location = new Point(425, 31);
            txtPorta.Name = "txtPorta";
            txtPorta.Size = new Size(100, 25);
            txtPorta.TabIndex = 1;
            txtPorta.Text = "9100";
            // 
            // btnControle
            // 
            btnControle.Location = new Point(259, 162);
            btnControle.Name = "btnControle";
            btnControle.Size = new Size(117, 36);
            btnControle.TabIndex = 2;
            btnControle.Text = "Iniciar Servidor";
            btnControle.UseVisualStyleBackColor = true;
            btnControle.Click += btnControle_Click;
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(9, 224);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(621, 276);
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
            label1.Location = new Point(87, 34);
            label1.Name = "label1";
            label1.Size = new Size(144, 17);
            label1.TabIndex = 4;
            label1.Text = "Selecione a Impressora";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(381, 34);
            label2.Name = "label2";
            label2.Size = new Size(42, 17);
            label2.TabIndex = 5;
            label2.Text = "Porta:";
            // 
            // chkAutoStart
            // 
            chkAutoStart.AutoSize = true;
            chkAutoStart.Location = new Point(133, 121);
            chkAutoStart.Name = "chkAutoStart";
            chkAutoStart.Size = new Size(159, 21);
            chkAutoStart.TabIndex = 6;
            chkAutoStart.Text = "Iniciar com o Windows";
            chkAutoStart.UseVisualStyleBackColor = true;
            chkAutoStart.CheckedChanged += chkAutoStart_CheckedChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(642, 510);
            Controls.Add(chkAutoStart);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lstLog);
            Controls.Add(btnControle);
            Controls.Add(txtPorta);
            Controls.Add(cmbImpressoras);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "ZayaServerPrint";
            FormClosing += Form1_FormClosing;
            cmsTray.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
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
    }
}
