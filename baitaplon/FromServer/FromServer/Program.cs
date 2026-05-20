using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace TcpChatServer
{
    public partial class FormServer : Form
    {
        private TcpListener server;
        private Thread listenThread;
        private Dictionary<TcpClient, string> clients = new Dictionary<TcpClient, string>();
        private bool isRunning = false;

        public FormServer()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int port = int.Parse(txtPort.Text);
            server = new TcpListener(IPAddress.Any, port);
            server.Start();
            isRunning = true;

            listenThread = new Thread(ListenForClients);
            listenThread.IsBackground = true;
            listenThread.Start();

            AddLog("Server da khoi dong tai cong " + port);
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
                            clients[client] = username;
                        }

                        AddLog(username + " da tham gia");
                        UpdateUserList();
                        Broadcast("SYSTEM|" + username + " da vao phong chat");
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

            lock (clients)
            {
                List<TcpClient> disconnectedClients = new List<TcpClient>();

                foreach (var c in clients.Keys)
                {
                    try
                    {
                        NetworkStream stream = c.GetStream();
                        stream.Write(data, 0, data.Length);
                    }
                    catch
                    {
                        disconnectedClients.Add(c);
                    }
                }

                foreach (var dc in disconnectedClients)
                {
                    if (clients.ContainsKey(dc))
                    {
                        string user = clients[dc];
                        clients.Remove(dc);
                        AddLog(user + " bi mat ket noi");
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

            AddLog(username + " da roi phong");
            Broadcast("SYSTEM|" + username + " da roi phong chat");
            UpdateUserList();
            client.Close();
        }

        private void AddLog(string msg)
        {
            if (lstLog.InvokeRequired)
            {
                lstLog.Invoke(new Action(() => lstLog.Items.Add(msg)));
            }
            else
            {
                lstLog.Items.Add(msg);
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
                    foreach (var user in clients.Values)
                    {
                        lstUsers.Items.Add(user);
                    }
                }
            }
        }

        private void FormServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            isRunning = false;
            try
            {
                server.Stop();
            }
            catch { }
        }
    }
}