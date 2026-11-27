using System;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelTop;
        private Label lblIp;
        private TextBox txtIp;
        private Label lblPort;
        private TextBox txtPort;
        private Button btnStartServer;
        private Button btnConnectClient;
        private Button btnDisconnect;
        private Button btnClear;
        private Button btnSave;
        private Label lblStatus;
        private RichTextBox rtbChat;
        private Panel panelBottom;
        private TextBox txtMessage;
        private Button btnSend;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new Panel();
            this.lblIp = new Label();
            this.txtIp = new TextBox();
            this.lblPort = new Label();
            this.txtPort = new TextBox();
            this.btnStartServer = new Button();
            this.btnConnectClient = new Button();
            this.btnDisconnect = new Button();
            this.btnClear = new Button();
            this.btnSave = new Button();
            this.lblStatus = new Label();
            this.rtbChat = new RichTextBox();
            this.panelBottom = new Panel();
            this.txtMessage = new TextBox();
            this.btnSend = new Button();

            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = Color.FromArgb(230, 224, 248);
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 95;
            this.panelTop.Padding = new Padding(12);

            // lblIp
            this.lblIp.Text = "IP:";
            this.lblIp.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblIp.ForeColor = Color.FromArgb(40, 44, 52);
            this.lblIp.Location = new Point(14, 16);
            this.lblIp.Size = new Size(30, 24);
            this.lblIp.TextAlign = ContentAlignment.MiddleLeft;

            // txtIp
            this.txtIp.Text = "127.0.0.1";
            this.txtIp.Font = new Font("Segoe UI", 9.5F);
            this.txtIp.Location = new Point(46, 16);
            this.txtIp.Size = new Size(125, 25);

            // lblPort
            this.lblPort.Text = "Port:";
            this.lblPort.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblPort.ForeColor = Color.FromArgb(40, 44, 52);
            this.lblPort.Location = new Point(182, 16);
            this.lblPort.Size = new Size(42, 24);
            this.lblPort.TextAlign = ContentAlignment.MiddleLeft;

            // txtPort
            this.txtPort.Text = "5000";
            this.txtPort.Font = new Font("Segoe UI", 9.5F);
            this.txtPort.Location = new Point(226, 16);
            this.txtPort.Size = new Size(70, 25);

            // btnStartServer
            this.btnStartServer.Text = "Sunucuyu Başlat";
            this.btnStartServer.BackColor = Color.FromArgb(37, 99, 235);
            this.btnStartServer.ForeColor = Color.White;
            this.btnStartServer.FlatStyle = FlatStyle.Flat;
            this.btnStartServer.FlatAppearance.BorderSize = 0;
            this.btnStartServer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnStartServer.Location = new Point(312, 14);
            this.btnStartServer.Size = new Size(135, 30);
            this.btnStartServer.Cursor = Cursors.Hand;

            // btnConnectClient
            this.btnConnectClient.Text = "Bağlan";
            this.btnConnectClient.BackColor = Color.FromArgb(22, 163, 74);
            this.btnConnectClient.ForeColor = Color.White;
            this.btnConnectClient.FlatStyle = FlatStyle.Flat;
            this.btnConnectClient.FlatAppearance.BorderSize = 0;
            this.btnConnectClient.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnConnectClient.Location = new Point(455, 14);
            this.btnConnectClient.Size = new Size(95, 30);
            this.btnConnectClient.Cursor = Cursors.Hand;

            // btnDisconnect
            this.btnDisconnect.Text = "Kapat";
            this.btnDisconnect.BackColor = Color.FromArgb(220, 38, 38);
            this.btnDisconnect.ForeColor = Color.White;
            this.btnDisconnect.FlatStyle = FlatStyle.Flat;
            this.btnDisconnect.FlatAppearance.BorderSize = 0;
            this.btnDisconnect.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnDisconnect.Location = new Point(558, 14);
            this.btnDisconnect.Size = new Size(85, 30);
            this.btnDisconnect.Cursor = Cursors.Hand;

            // btnSave
            this.btnSave.Text = "Kaydet";
            this.btnSave.BackColor = Color.FromArgb(13, 148, 136);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnSave.Location = new Point(455, 52);
            this.btnSave.Size = new Size(95, 28);
            this.btnSave.Cursor = Cursors.Hand;

            // btnClear
            this.btnClear.Text = "Temizle";
            this.btnClear.BackColor = Color.FromArgb(100, 116, 139);
            this.btnClear.ForeColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.btnClear.Location = new Point(558, 52);
            this.btnClear.Size = new Size(85, 28);
            this.btnClear.Cursor = Cursors.Hand;

            // lblStatus
            this.lblStatus.Text = "Durum: Bağlantı yok";
            this.lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(15, 118, 110);
            this.lblStatus.Location = new Point(14, 54);
            this.lblStatus.Size = new Size(430, 26);
            this.lblStatus.TextAlign = ContentAlignment.MiddleLeft;

            this.panelTop.Controls.Add(this.lblIp);
            this.panelTop.Controls.Add(this.txtIp);
            this.panelTop.Controls.Add(this.lblPort);
            this.panelTop.Controls.Add(this.txtPort);
            this.panelTop.Controls.Add(this.btnStartServer);
            this.panelTop.Controls.Add(this.btnConnectClient);
            this.panelTop.Controls.Add(this.btnDisconnect);
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.btnClear);
            this.panelTop.Controls.Add(this.lblStatus);

            // rtbChat
            this.rtbChat.Dock = DockStyle.Fill;
            this.rtbChat.ReadOnly = true;
            this.rtbChat.BackColor = Color.White;
            this.rtbChat.ForeColor = Color.FromArgb(30, 41, 59);
            this.rtbChat.Font = new Font("Segoe UI", 10F);
            this.rtbChat.BorderStyle = BorderStyle.FixedSingle;

            // panelBottom
            this.panelBottom.BackColor = Color.FromArgb(241, 245, 249);
            this.panelBottom.Dock = DockStyle.Bottom;
            this.panelBottom.Height = 56;
            this.panelBottom.Padding = new Padding(10);

            // txtMessage
            this.txtMessage.Font = new Font("Segoe UI", 10F);
            this.txtMessage.Location = new Point(12, 12);
            this.txtMessage.Size = new Size(515, 30);

            // btnSend
            this.btnSend.Text = "Gönder";
            this.btnSend.BackColor = Color.FromArgb(217, 119, 6);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.btnSend.Location = new Point(535, 12);
            this.btnSend.Size = new Size(108, 30);
            this.btnSend.Cursor = Cursors.Hand;

            this.panelBottom.Controls.Add(this.txtMessage);
            this.panelBottom.Controls.Add(this.btnSend);

            // Form1
            this.ClientSize = new Size(660, 460);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.panelBottom);
            this.Controls.Add(this.panelTop);
            this.Text = "YMH 219 - Sohbet Uygulaması";
            this.StartPosition = FormStartPosition.CenterScreen;

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}