using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace FormServer
{
    public partial class FormServer : Form
    {
        private TcpListener server;
        private Thread listenThread;
        private bool isRunning = false;
        private Dictionary<TcpClient, string> clients = new Dictionary<TcpClient, string>();

        public FormServer()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(txtPort.Text.Trim());

                server = new TcpListener(IPAddress.Any, port);
                server.Start();
                isRunning = true;

                listenThread = new Thread(ListenForClients);
                listenThread.IsBackground = true;
                listenThread.Start();

                AddLog("Server đang chạy tại cổng: " + port);
                btnStart.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi động server: " + ex.Message);
            }
        }

        private void ListenForClients()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();

                    Thread clientThread = new Thread(HandleClient);
                    clientThread.IsBackground = true;
                    clientThread.Start(client);
                }
                catch
                {
                    break;
                }
            }
        }

        private void HandleClient(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string[] parts = message.Split('|');

                    if (parts[0] == "JOIN")
                    {
                        string username = parts[1];

                        lock (clients)
                        {
                            if (!clients.ContainsKey(client))
                            {
                                clients.Add(client, username);
                            }
                        }

                        AddLog(username + " đã tham gia.");
                        Broadcast("SYSTEM|" + username + " đã vào phòng chat.");
                        UpdateUserList();
                    }
                    else if (parts[0] == "MSG")
                    {
                        string username = parts[1];
                        string content = parts[2];

                        AddLog(username + ": " + content);
                        Broadcast("CHAT|" + username + "|" + content);
                    }
                    else if (parts[0] == "LEAVE")
                    {
                        string username = parts[1];
                        RemoveClient(client, username);
                        break;
                    }
                }
            }
            catch
            {
                if (clients.ContainsKey(client))
                {
                    string username = clients[client];
                    RemoveClient(client, username);
                }
            }
        }

        private void Broadcast(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            List<TcpClient> disconnectedClients = new List<TcpClient>();

            lock (clients)
            {
                foreach (var client in clients.Keys)
                {
                    try
                    {
                        NetworkStream stream = client.GetStream();
                        stream.Write(data, 0, data.Length);
                    }
                    catch
                    {
                        disconnectedClients.Add(client);
                    }
                }

                foreach (TcpClient client in disconnectedClients)
                {
                    if (clients.ContainsKey(client))
                    {
                        string username = clients[client];
                        clients.Remove(client);
                        AddLog(username + " bị mất kết nối.");
                    }
                }
            }

            UpdateUserList();
        }

        private void RemoveClient(TcpClient client, string username)
        {
            lock (clients)
            {
                if (clients.ContainsKey(client))
                {
                    clients.Remove(client);
                }
            }

            AddLog(username + " đã rời phòng.");
            Broadcast("SYSTEM|" + username + " đã rời phòng chat.");
            UpdateUserList();

            try
            {
                client.Close();
            }
            catch
            {
            }
        }

        private void AddLog(string message)
        {
            if (lstLog.InvokeRequired)
            {
                lstLog.Invoke(new Action(() =>
                {
                    lstLog.Items.Add(message);
                    lstLog.TopIndex = lstLog.Items.Count - 1;
                }));
            }
            else
            {
                lstLog.Items.Add(message);
                lstLog.TopIndex = lstLog.Items.Count - 1;
            }
        }

        private void UpdateUserList()
        {
            if (lstUsers.InvokeRequired)
            {
                lstUsers.Invoke(new Action(UpdateUserList));
            }
            else
            {
                lstUsers.Items.Clear();

                lock (clients)
                {
                    foreach (string username in clients.Values)
                    {
                        lstUsers.Items.Add(username);
                    }
                }
            }
        }

        private void FormServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;

            try
            {
                if (server != null)
                {
                    server.Stop();
                }
            }
            catch
            {
            }

            lock (clients)
            {
                foreach (var client in clients.Keys)
                {
                    try
                    {
                        client.Close();
                    }
                    catch
                    {
                    }
                }
            }
        }
    }
}