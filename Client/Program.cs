using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using ProtoVector3 = Proto.Vector3;
namespace Client
{
    internal class Program
    {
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
            Console.ReadKey();  

        }

        public static void SendMessage(Socket socket, byte[] bufferbody)
        {
            byte[] lenBytes = BitConverter.GetBytes(bufferbody.Length);
            socket.Send(lenBytes);
            socket.Send(bufferbody);
        }
    }
}
