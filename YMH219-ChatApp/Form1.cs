using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        private TcpListener _listener;
        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _cts;
        private bool _isServer;

        public Form1()
        {
            InitializeComponent();

            btnStartServer.Click += btnStartServer_Click;
            btnConnectClient.Click += btnConnectClient_Click;
            btnDisconnect.Click += btnDisconnect_Click;
            btnClear.Click += btnClear_Click;
            btnSave.Click += btnSave_Click;
            btnSend.Click += btnSend_Click;
            txtMessage.KeyDown += txtMessage_KeyDown;
            FormClosing += Form1_FormClosing;

            SetConnectionUiState(connected: false);
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Lütfen 1-65535 arasında geçerli bir port numarası girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CleanupConnection();
                _isServer = true;
                _cts = new CancellationTokenSource();

                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();

                SetConnectionUiState(connected: false, listening: true);
                SetStatus($"Durum: Sunucu {port} portunda dinliyor...");
                AppendChat($"[Sistem] Sunucu başlatıldı (Port: {port}). İstemci bekleniyor...");

                _client = await _listener.AcceptTcpClientAsync();
                _stream = _client.GetStream();

                SetConnectionUiState(connected: true);
                SetStatus("Durum: İstemci bağlandı");
                AppendChat("[Sistem] Bağlantı kuruldu. Mesajlaşmaya başlayabilirsiniz.");

                _ = ReceiveLoopAsync(_cts.Token);
            }
            catch (ObjectDisposedException)
            {
                // Sunucu kapatıldığında beklenen durum
            }
            catch (SocketException)
            {
                // Dinleme durdurulduğunda beklenen durum
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Sunucu başlatılırken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupConnection();
                SetConnectionUiState(connected: false);
                SetStatus("Durum: Bağlantı yok");
            }
        }

        private async void btnConnectClient_Click(object sender, EventArgs e)
        {
            string ipText = txtIp.Text.Trim();
            if (!IPAddress.TryParse(ipText, out IPAddress ipAddress))
            {
                MessageBox.Show("Lütfen geçerli bir IP adresi girin (örnek: 127.0.0.1).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                MessageBox.Show("Lütfen 1-65535 arasında geçerli bir port numarası girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                CleanupConnection();
                _isServer = false;
                _cts = new CancellationTokenSource();

                SetStatus($"Durum: {ipAddress}:{port} adresine bağlanılıyor...");
                _client = new TcpClient();
                await _client.ConnectAsync(ipAddress, port);
                _stream = _client.GetStream();

                SetConnectionUiState(connected: true);
                SetStatus($"Durum: Bağlandı ({ipAddress}:{port})");
                AppendChat("[Sistem] Sunucuya bağlanıldı.");

                _ = ReceiveLoopAsync(_cts.Token);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Bağlantı kurulamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupConnection();
                SetConnectionUiState(connected: false);
                SetStatus("Durum: Bağlantı yok");
            }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            CleanupConnection();
            SetConnectionUiState(connected: false);
            SetStatus("Durum: Bağlantı kapatıldı");
            AppendChat("[Sistem] Bağlantı sonlandırıldı.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            rtbChat.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbChat.Text))
            {
                MessageBox.Show("Kaydedilecek sohbet geçmişi bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.Title = "Sohbet Geçmişini Kaydet";
                sfd.FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.txt";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(sfd.FileName, rtbChat.Text, Encoding.UTF8);
                        MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Dosya kaydedilirken hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendCurrentMessageAsync();
        }

        private async void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendCurrentMessageAsync();
            }
        }

        private async Task SendCurrentMessageAsync()
        {
            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message))
                return;

            if (_stream == null || _client == null || !_client.Connected)
            {
                MessageBox.Show("Mesaj göndermek için önce sunucuyu başlatın veya bir sunucuya bağlanın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                byte[] data = Encoding.UTF8.GetBytes(message + "\n");
                await _stream.WriteAsync(data, 0, data.Length);
                await _stream.FlushAsync();

                string roleLabel = _isServer ? "Sunucu (Sen)" : "İstemci (Sen)";
                AppendChat($"{roleLabel}: {message}");
                txtMessage.Clear();
                txtMessage.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Mesaj gönderilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupConnection();
                SetConnectionUiState(connected: false);
                SetStatus("Durum: Bağlantı koptu");
            }
        }

        private async Task ReceiveLoopAsync(CancellationToken token)
        {
            byte[] buffer = new byte[1024];
            StringBuilder sb = new StringBuilder();

            try
            {
                while (!token.IsCancellationRequested && _stream != null && _client != null && _client.Connected)
                {
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, token);
                    if (bytesRead == 0)
                    {
                        break;
                    }

                    string chunk = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    sb.Append(chunk);

                    string current = sb.ToString();
                    int newlineIndex;
                    while ((newlineIndex = current.IndexOf('\n')) >= 0)
                    {
                        string line = current.Substring(0, newlineIndex).TrimEnd('\r');
                        current = current.Substring(newlineIndex + 1);

                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string senderLabel = _isServer ? "İstemci" : "Sunucu";
                            AppendChat($"{senderLabel}: {line}");
                        }
                    }

                    sb.Clear();
                    sb.Append(current);
                }
            }
            catch (OperationCanceledException)
            {
                // Kapatma sırasında normal
            }
            catch (IOException)
            {
                // Karşı taraf bağlantıyı kapattığında oluşabilir
            }
            catch (ObjectDisposedException)
            {
                // Akış kapatıldığında oluşabilir
            }
            finally
            {
                if (!token.IsCancellationRequested && !IsDisposed)
                {
                    CleanupConnection();
                    SafeInvoke(() =>
                    {
                        SetConnectionUiState(connected: false);
                        SetStatus("Durum: Bağlantı sonlandı");
                        AppendChat("[Sistem] Karşı tarafla bağlantı kesildi.");
                    });
                }
            }
        }

        private void CleanupConnection()
        {
            try { _cts?.Cancel(); } catch { }
            try { _cts?.Dispose(); } catch { }
            _cts = null;

            try { _stream?.Close(); } catch { }
            _stream = null;

            try { _client?.Close(); } catch { }
            _client = null;

            try { _listener?.Stop(); } catch { }
            _listener = null;
        }

        private void SetConnectionUiState(bool connected, bool listening = false)
        {
            SafeInvoke(() =>
            {
                btnStartServer.Enabled = !connected && !listening;
                btnConnectClient.Enabled = !connected && !listening;
                txtIp.Enabled = !connected && !listening;
                txtPort.Enabled = !connected && !listening;

                btnDisconnect.Enabled = connected || listening;
                btnSend.Enabled = connected;
                txtMessage.Enabled = connected;
            });
        }

        private void SetStatus(string text)
        {
            SafeInvoke(() => lblStatus.Text = text);
        }

        private void AppendChat(string line)
        {
            SafeInvoke(() =>
            {
                string timeStamp = DateTime.Now.ToString("HH:mm:ss");
                if (rtbChat.TextLength > 0)
                    rtbChat.AppendText(Environment.NewLine);

                rtbChat.AppendText($"[{timeStamp}] {line}");
                rtbChat.ScrollToCaret();
            });
        }

        private void SafeInvoke(Action action)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            CleanupConnection();
        }
    }
}