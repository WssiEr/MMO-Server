using Common.Network;
using GameServer.Network;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ProtoVector3 = Proto.Vector3;
using Proto;

namespace GameServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NetService netService = new NetService();
            netService.Init(23333);
            netService.Start();
            Console.ReadKey();
        }
    }
}
