using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Network
{
    /// <summary>
    /// 负责监听TCP网络端口，异步接收Socket连接
    /// </summary>
    public class TcpSocketListener
    {
        private IPEndPoint endPoint;
        private Socket serverSocket;    //服务端监听对象

        public event EventHandler<Socket> SocketConnected; //客户端接入事件

        /// <summary>
        /// 创建一个 TCP 监听器，并指定监听地址与端口。
        /// </summary>
        /// <param name="host">监听地址。</param>
        /// <param name="port">监听端口。</param>
        public TcpSocketListener(string host, int port)
        {
            endPoint = new IPEndPoint(IPAddress.Parse(host), port);
        }

        /// <summary>
        /// 启动服务端监听，并开始异步接收客户端连接。
        /// </summary>
        public void Start()
        {
            if (!IsRunning)
            {
                serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                serverSocket.Bind(endPoint);
                serverSocket.Listen();
                Console.WriteLine("开始监听端口：" + endPoint.Port);

                SocketAsyncEventArgs args = new SocketAsyncEventArgs();
                args.Completed += OnAccept; //当有人连入的时候
                serverSocket.AcceptAsync(args);

            }
        }

        /// <summary>
        /// 处理客户端接入完成事件，并继续等待下一个客户端连接。
        /// </summary>
        /// <param name="sender">事件发送者。</param>
        /// <param name="e">异步接入参数。</param>
        private void OnAccept(object? sender, SocketAsyncEventArgs e)
        {
            //真的有人连进来
            if (e.SocketError == SocketError.Success)
            {
                Socket client = e.AcceptSocket; //连入的人
                if (client != null)
                {
                    SocketConnected?.Invoke(this, client);
                }

            }

            //继续接收下一位
            e.AcceptSocket = null;
            serverSocket.AcceptAsync(e);
        }

        public bool IsRunning
        {
            get { return serverSocket != null; }
        }

        /// <summary>
        /// 停止监听并关闭服务端 Socket。
        /// </summary>
        public void Stop()
        {
            if (serverSocket == null)
                return;
            serverSocket.Close();
            serverSocket = null;
        }
        


    }
}
