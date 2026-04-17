using Common.Network;
using GameServer.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using ProtoVector3 = Proto.Vector3;
using Proto;
using GameServer.NetWork;

namespace GameServer
{
    public class NetService
    {
        TcpSocketListener listener = null;

        public void Init(int port)
        {
            listener = new TcpSocketListener("0.0.0.0", port);
            listener.SocketConnected += OnClientConnected;
        }
        public void Start()
        {
            listener.Start();
        }

        private static void OnClientConnected(object? sender, Socket socket)
        {
            var clientIp = socket.RemoteEndPoint as IPEndPoint;
            Console.WriteLine("客户端连接,ip为{0}", clientIp.Address);

            new NetConnection(socket,
                new NetConnection.DataReceivedCallback(OnDataReceived),
                new NetConnection.DisconnectedCallback(OnDisconnected));
        }

        private static void OnDisconnected(NetConnection sender)
        {
            Console.WriteLine("断开连接");
        }

        private static void OnDataReceived(NetConnection sender, byte[] data)
        {
            ProtoVector3 message = ProtoVector3.Parser.ParseFrom(data);
            Console.WriteLine(message.ToString());
            MessageRouter.Instance.AddMessage(sender,message);
        }
    }
}
