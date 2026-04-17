using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using ProtoVector3 = Proto.Vector3;
namespace Client
{
    /// <summary>
    /// 测试客户端入口，用于连接服务器并发送一个最小的 proto 消息。
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// 启动客户端，连接本地服务器并发送一个 <c>Proto.Vector3</c> 测试包。
        /// </summary>
        /// <param name="args">命令行参数。</param>
        static async Task Main(string[] args)
        {
            var host = "127.0.0.1";
            var post = 23333;
            IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Parse(host), post);
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            await Task.Delay(2000);
            socket.Connect(iPEndPoint);
            Console.WriteLine("成功连接到服务器");

            //string text = "无语，典型的漂泊者思维";
            //byte[] bufferbody = Encoding.UTF8.GetBytes(text);

            //SendMessage(socket, bufferbody);
            //SendMessage(socket, Encoding.UTF8.GetBytes("我等过很久，我不会再等了"));

            ProtoVector3 v = new ProtoVector3() { X = 100, Y = 200, Z = 100 };
            SendMessage(socket, v.ToByteArray());

            Proto.Vector3 vector = new Proto.Vector3();
            vector.X = 7;
            vector.Y = 8;
            vector.Z = 9;

            //用户登录消息
            Proto.Package package = new Proto.Package();
            package.Request = new Proto.Request();
            package.Request.UserLogin = new Proto.UserLoginRequest();
            package.Request.UserLogin.Username = "xiazm";
            package.Request.UserLogin.Password = "123456";

            MemoryStream rawOutput = new MemoryStream();
            CodedOutputStream output = new CodedOutputStream(rawOutput);
            package.WriteTo(output);
            output.Flush();
            SendMessage(socket, rawOutput.ToArray());

            Console.ReadLine();

        }

        /// <summary>
        /// 按当前约定的协议格式发送消息：先发送 4 字节长度，再发送消息体。
        /// </summary>
        /// <param name="socket">目标连接 Socket。</param>
        /// <param name="bufferbody">已经序列化好的消息体字节数组。</param>
        public static void SendMessage(Socket socket, byte[] bufferbody)
        {
            byte[] lenBytes = BitConverter.GetBytes(bufferbody.Length);
            socket.Send(lenBytes);
            socket.Send(bufferbody);
        }
    }
}
