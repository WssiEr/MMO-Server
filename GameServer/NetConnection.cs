using Common.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static GameServer.NetConnection;

namespace GameServer
{
    /// <summary>
    /// 表示一个已经建立的客户端连接。
    /// 负责绑定 Socket、启动拆包器，并把接收到的完整消息转交给上层处理。
    /// </summary>
    public class NetConnection
    {
        public Socket socket;

        /// <summary>
        /// 完整数据包接收完成后的回调。
        /// </summary>
        /// <param name="sender">当前连接对象。</param>
        /// <param name="data">已经拆包完成的消息体字节数组。</param>
        public delegate void DataReceivedCallback(NetConnection sender,byte[] data);

        /// <summary>
        /// 连接断开时的回调。
        /// </summary>
        /// <param name="sender">当前连接对象。</param>
        public delegate void DisconnectedCallback(NetConnection sender);

        private DataReceivedCallback dataReceivedCallback;
        private DisconnectedCallback disconnectedCallback;

        /// <summary>
        /// 创建一个新的网络连接对象，并立即启动长度头拆包器。
        /// </summary>
        /// <param name="socket">客户端连接使用的 Socket。</param>
        /// <param name="callback1">收到完整包后的回调。</param>
        /// <param name="callback2">连接断开后的回调。</param>
        public NetConnection(Socket socket,DataReceivedCallback callback1, DisconnectedCallback callback2) 
        {
            this.socket = socket;
            this.dataReceivedCallback = callback1;
            this.disconnectedCallback = callback2;

            var lfd = new LengthFieldDecoder(socket, 64 * 1024, 0, 4, 0, 4);
            lfd.dataReceivedHandler += OnDataReceived;
            lfd.disconnectedHandler += ()=> disconnectedCallback?.Invoke(this); //解码器回调转发过来
            lfd.Start();
        }


        /// <summary>
        /// 主动关闭当前连接，并通知上层执行断线后的清理逻辑。
        /// </summary>
        public void Close()
        {
            try
            {
                socket.Shutdown(SocketShutdown.Both);
            }
            catch (Exception)
            {
                throw;
            }
            socket.Close();
            socket = null;
            disconnectedCallback?.Invoke(this);
        }

        /// <summary>
        /// 接收拆包器回调的完整消息体，并继续转发给上层网络服务。
        /// </summary>
        /// <param name="sender">事件发送者。</param>
        /// <param name="buffer">完整消息体字节数组。</param>
        private void OnDataReceived(object? sender, byte[] buffer)
        {
            //ProtoVector3 message = ProtoVector3.Parser.ParseFrom(buffer);
            //Console.WriteLine(message.ToString());
            dataReceivedCallback?.Invoke(this, buffer);
        }
    }
}
