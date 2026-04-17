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
    public class NetConnection
    {
        public Socket socket;
        public delegate void DataReceivedCallback(NetConnection sender,byte[] data);
        public delegate void DisconnectedCallback(NetConnection sender);

        private DataReceivedCallback dataReceivedCallback;
        private DisconnectedCallback disconnectedCallback;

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

        private void OnDataReceived(object? sender, byte[] buffer)
        {
            //ProtoVector3 message = ProtoVector3.Parser.ParseFrom(buffer);
            //Console.WriteLine(message.ToString());
            dataReceivedCallback?.Invoke(this, buffer);
        }
    }
}
