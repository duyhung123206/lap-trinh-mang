using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Linq;

namespace TcpChatClient
{
    public partial class FormClient : Form
    {
        private TcpClient client;
        private NetworkStream stream;
        private Thread receiveThread;
        private string username = "";

        public FormClient()
        {
            InitializeComponent();
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                username = txtName.Text.Trim();
                string ip = txtIP.Text.Trim();
                int port = int.Parse(txtPort.Text);

                client = new TcpClient();
                client.Connect(ip, port);
                stream = client.GetStream();

                SendToServer("JOIN|" + username);

                receiveThread = new Thread(ReceiveMessage);
                receiveThread.IsBackground = true;
                receiveThread.Start();

                AppendChat("Da ket noi den server");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Loi ket noi: " + ex.Message);
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) return;

            string content = txtMessage.Text.Trim();
            SendToServer("MSG|" + username + "|" + content);
            txtMessage.Clear();
        }

        private void SendToServer(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            stream.Write(data, 0, data.Length);
        }

        private void ReceiveMessage()
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string[] parts = message.Split('|');

                    if (parts[0] == "SYSTEM")
                    {
                        AppendChat("[Thong bao] " + parts[1]);
                    }
                    else if (parts[0] == "CHAT")
                    {
                        AppendChat(parts[1] + ": " + parts[2]);
                    }
                }
            }
            catch
            {
                AppendChat("Mat ket noi den server");
            }
        }

        private void AppendChat(string msg)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(new Action(() =>
                {
                    rtbChat.AppendText(msg + Environment.NewLine);
                }));
            }
            else
            {
                rtbChat.AppendText(msg + Environment.NewLine);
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