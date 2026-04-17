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
    /// <summary>
    /// 服务器网络服务入口。
    /// 负责启动监听器、创建连接对象，并把收到的消息送入路由层。
    /// </summary>
    public class NetService
    {
        TcpSocketListener listener = null;

        /// <summary>
        /// 初始化网络服务并绑定监听端口。
        /// </summary>
        /// <param name="port">服务器监听端口。</param>
        public void Init(int port)
        {
            listener = new TcpSocketListener("0.0.0.0", port);
            listener.SocketConnected += OnClientConnected;
        }

        /// <summary>
        /// 启动底层 TCP 监听。
        /// </summary>
        public void Start()
        {
            listener.Start();
        }

        /// <summary>
        /// 当有客户端接入时创建一个对应的连接对象，并注册收包和断线回调。
        /// </summary>
        /// <param name="sender">事件发送者。</param>
        /// <param name="socket">新接入的客户端 Socket。</param>
        private static void OnClientConnected(object? sender, Socket socket)
        {
            var clientIp = socket.RemoteEndPoint as IPEndPoint;
            Console.WriteLine("客户端连接,ip为{0}", clientIp.Address);

            new NetConnection(socket,
                new NetConnection.DataReceivedCallback(OnDataReceived),
                new NetConnection.DisconnectedCallback(OnDisconnected));
        }

        /// <summary>
        /// 处理客户端断开连接时的通知。
        /// </summary>
        /// <param name="sender">发生断线的连接对象。</param>
        private static void OnDisconnected(NetConnection sender)
        {
            Console.WriteLine("断开连接");
        }

        /// <summary>
        /// 处理连接收到的完整消息体。
        /// 当前阶段固定按 <c>Proto.Vector3</c> 反序列化，并放入消息路由队列。
        /// </summary>
        /// <param name="sender">消息来源连接。</param>
        /// <param name="data">完整消息体字节数组。</param>
        private static void OnDataReceived(NetConnection sender, byte[] data)
        {
            ProtoVector3 message = ProtoVector3.Parser.ParseFrom(data);
            Console.WriteLine(message.ToString());
            MessageRouter.Instance.AddMessage(sender,message);
        }
    }
}
