using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class ServerManager : MonoBehaviour
{
    private Thread serverThread;
    private TcpListener listener;
    private bool running = false;
    private List<TcpClient> clients = new List<TcpClient>();

    public void StartServer()
    {
        if (running) return;

        running = true;
        serverThread = new Thread(ServerLoop);
        serverThread.Start();
        UIManager.Log("서버 시작됨 (포트 7777)");
    }

    void ServerLoop()
    {
        listener = new TcpListener(IPAddress.Any, 7777);
        listener.Start();

        while (running)
        {
            TcpClient client = listener.AcceptTcpClient();
            lock (clients) clients.Add(client);
            UIManager.Log($"클라이언트 접속 ({clients.Count}명)");

            Thread t = new Thread(() => HandleClient(client));
            t.Start();
        }
    }

    void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

        try
        {
            while (true)
            {
                int bytes = stream.Read(buffer, 0, buffer.Length);
                if (bytes == 0) break; // 연결 종료

                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                UIManager.Log($"[서버 수신] {msg}");
                Broadcast($"서버 중계: {msg}");
            }
        }
        catch { }
        finally
        {
            lock (clients) clients.Remove(client);
            UIManager.Log($"클라이언트 종료 ({clients.Count}명)");
            client.Close();
        }
    }

    void Broadcast(string message)
    {
        byte[] data = Encoding.UTF8.GetBytes(message);

        lock (clients)
        {
            foreach (var c in clients)
            {
                try
                {
                    NetworkStream s = c.GetStream();
                    s.Write(data, 0, data.Length);
                }
                catch { }
            }
        }
    }
}