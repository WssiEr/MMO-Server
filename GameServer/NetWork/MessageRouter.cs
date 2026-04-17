using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.NetWork
{
    class MsgUnit
    {
        public NetConnection sender;
        public Google.Protobuf.IMessage message;
    }

    public class MessageRouter : SingletonBase<MessageRouter>
    {
        private Queue<MsgUnit> messageQueue = new Queue<MsgUnit>();

        public void AddMessage(NetConnection sender, Google.Protobuf.IMessage message)
        {
            messageQueue.Enqueue(new MsgUnit (){ sender = sender,message = message });
            //Console.WriteLine(sender);

        }
    }

}
