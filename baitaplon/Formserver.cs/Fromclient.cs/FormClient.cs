using System;
using System.Drawing;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace FormClient
{
    public partial class FormClient : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private string username = "";

        public FormClient(string tenDangNhap)
        {
            InitializeComponent();

            username = tenDangNhap;
            txtName.Text = username;
            txtName.ReadOnly = false;

            LamDepGiaoDien();
        }

        private void LamDepGiaoDien()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            rtbChat.BackColor = Color.White;
            rtbChat.BorderStyle = BorderStyle.FixedSingle;
            rtbChat.Font = new Font("Consolas", 10.5F);

            txtName.BackColor = Color.White;
            txtIP.BackColor = Color.White;
            txtPort.BackColor = Color.White;
            txtMessage.BackColor = Color.White;

            btnConnect.BackColor = Color.FromArgb(52, 152, 219);
            btnConnect.ForeColor = Color.White;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.FlatAppearance.BorderSize = 0;

            btnSend.BackColor = Color.FromArgb(46, 204, 113);
            btnSend.ForeColor = Color.White;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                username = txtName.Text.Trim();

                string ip = txtIP.Text.Trim();
                int port = int.Parse(txtPort.Text.Trim());

                if (username == "")
                {
                    MessageBox.Show("Vui lòng nhập tên.");
                    return;
                }

                client = new TcpClient();
                client.Connect(ip, port);
                stream = client.GetStream();

                SendToServer("JOIN|" + username);

                receiveThread = new Thread(ReceiveMessages);
                receiveThread.IsBackground = true;
                receiveThread.Start();

                AppendChat("[" + DateTime.Now.ToString("HH:mm") + "] Đã kết nối đến server.");
                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (client == null || !client.Connected)
            {
                MessageBox.Show("Chưa kết nối server.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            string content = txtMessage.Text.Trim();
            SendToServer("MSG|" + username + "|" + content);

            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void SendToServer(string message)
        {
            try
            {
                message += "\n";
                byte[] data = Encoding.UTF8.GetBytes(message);
                stream.Write(data, 0, data.Length);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi dữ liệu: " + ex.Message);
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[1024];
            StringBuilder sb = new StringBuilder();

            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    sb.Append(Encoding.UTF8.GetString(buffer, 0, bytesRead));

                    while (sb.ToString().Contains("\n"))
                    {
                        string allData = sb.ToString();
                        int index = allData.IndexOf('\n');

                        string message = allData.Substring(0, index).Trim();
                        sb.Remove(0, index + 1);

                        if (string.IsNullOrEmpty(message))
                            continue;

                        string[] parts = message.Split('|');

                        if (parts[0] == "SYSTEM")
                        {
                            AppendThongBao("[" + DateTime.Now.ToString("HH:mm") + "] [Thông báo] " + parts[1]);
                        }
                        else if (parts[0] == "CHAT")
                        {
                            if (parts.Length >= 3)
                            {
                                if (parts[1] == username)
                                    AppendTinNhanCuaToi("[" + DateTime.Now.ToString("HH:mm") + "] Tôi: " + parts[2]);
                                else
                                    AppendTinNhanNguoiKhac("[" + DateTime.Now.ToString("HH:mm") + "] " + parts[1] + ": " + parts[2]);
                            }
                        }
                    }
                }
            }
            catch
            {
                AppendThongBao("[" + DateTime.Now.ToString("HH:mm") + "] Mất kết nối đến server.");
            }
        }

        private void AppendChat(string message)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action(() =>
                {
                    rtbChat.SelectionColor = Color.Black;
                    rtbChat.AppendText(message + Environment.NewLine);
                    rtbChat.ScrollToCaret();
                }));
            }
            else
            {
                rtbChat.SelectionColor = Color.Black;
                rtbChat.AppendText(message + Environment.NewLine);
                rtbChat.ScrollToCaret();
            }
        }

        private void AppendThongBao(string message)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action(() =>
                {
                    rtbChat.SelectionColor = Color.DarkBlue;
                    rtbChat.AppendText(message + Environment.NewLine);
                    rtbChat.ScrollToCaret();
                }));
            }
            else
            {
                rtbChat.SelectionColor = Color.DarkBlue;
                rtbChat.AppendText(message + Environment.NewLine);
                rtbChat.ScrollToCaret();
            }
        }

        private void AppendTinNhanCuaToi(string message)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action(() =>
                {
                    rtbChat.SelectionColor = Color.ForestGreen;
                    rtbChat.AppendText(message + Environment.NewLine);
                    rtbChat.ScrollToCaret();
                }));
            }
            else
            {
                rtbChat.SelectionColor = Color.ForestGreen;
                rtbChat.AppendText(message + Environment.NewLine);
                rtbChat.ScrollToCaret();
            }
        }

        private void AppendTinNhanNguoiKhac(string message)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action(() =>
                {
                    rtbChat.SelectionColor = Color.Black;
                    rtbChat.AppendText(message + Environment.NewLine);
                    rtbChat.ScrollToCaret();
                }));
            }
            else
            {
                rtbChat.SelectionColor = Color.Black;
                rtbChat.AppendText(message + Environment.NewLine);
                rtbChat.ScrollToCaret();
            }
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSend.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void FormClient_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (client != null && client.Connected)
                {
                    SendToServer("LEAVE|" + username);
                    client.Close();
                }
            }
            catch { }
        }
    }
}