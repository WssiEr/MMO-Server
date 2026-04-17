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
    /// <summary>
    /// 游戏服务器程序入口。
    /// 负责创建并启动网络服务。
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// 启动服务器并开始监听客户端连接。
        /// </summary>
        /// <param name="args">命令行参数。</param>
        static void Main(string[] args)
        {
            NetService netService = new NetService();
            netService.Init(23333);
            netService.Start();

            MessageRouter.Instance.Start(4);

            MessageRouter.Instance.On<UserLoginRequest>(OnUserLoginRequest);

            Console.ReadKey();
        }

        private static void OnUserLoginRequest(NetConnection sender, UserLoginRequest message)
        {
            Console.WriteLine("发现用户登录请求:{0},{1}",message.Username,message.Password);
        }


    }
}
