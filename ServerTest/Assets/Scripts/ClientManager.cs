using UnityEngine;
using UnityEngine.UI;
using System.Net.Sockets;
using System.Text;
using System.Threading;

public class ClientManager : MonoBehaviour
{
    public InputField inputField;
    public Text clientLog;

    private TcpClient client;
    private NetworkStream stream;
    private Thread receiveThread;

    public void Connect()
    {
        client = new TcpClient("127.0.0.1", 7777);
        stream = client.GetStream();
        clientLog.text += "서버에 연결되었습니다.\n";

        receiveThread = new Thread(ReceiveLoop);
        receiveThread.Start();
    }

    public void SendMessageToServer()
    {
        if (client == null || !client.Connected) return;

        string msg = inputField.text;
        byte[] data = Encoding.UTF8.GetBytes(msg);
        stream.Write(data, 0, data.Length);
        inputField.text = "";
    }

    void ReceiveLoop()
    {
        byte[] buffer = new byte[1024];
        try
        {
            while (true)
            {
                int bytes = stream.Read(buffer, 0, buffer.Length);
                if (bytes == 0) break;
                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                UnityMainThreadDispatcher.Enqueue(() =>
                {
                    clientLog.text += msg + "\n";
                });
            }
        }
        catch { }
    }
}
