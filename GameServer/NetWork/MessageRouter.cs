using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.NetWork
{
    /// <summary>
    /// 路由队列中的单条消息单元。
    /// 用于把消息发送者和解析后的消息体一起保存起来，等待后续分发处理。
    /// </summary>
    class MsgUnit
    {
        public NetConnection sender;
        public Google.Protobuf.IMessage message;
    }

    /// <summary>
    /// 消息路由器。
    /// 当前阶段主要负责把收到的消息压入队列，后续可以继续扩展为真正的消息分发中心。
    /// </summary>
    public class MessageRouter : SingletonBase<MessageRouter>
    {
  
        private Queue<MsgUnit> messageQueue = new Queue<MsgUnit>();


        public delegate void MessageHandler<T>(NetConnection sender, T message);
        private Dictionary<string,Delegate> delegateMap  = new Dictionary<string,Delegate>();


        /// <summary>
        /// 把收到的消息加入路由队列，等待后续统一分发处理。
        /// </summary>
        /// <param name="sender">消息来源连接。</param>
        /// <param name="message">已经解析完成的 protobuf 消息对象。</param>
        public void AddMessage(NetConnection sender, Google.Protobuf.IMessage message)
        {
            messageQueue.Enqueue(new MsgUnit (){ sender = sender,message = message });
            //Console.WriteLine(sender);

        }

        public void On<T>(MessageHandler<T> handler) where T : Google.Protobuf.IMessage
        {
            string key= typeof(T).Name;
            if (!delegateMap.ContainsKey(key))
            {
                delegateMap[key] = null;
            }
            delegateMap[key] = (MessageHandler<T>)delegateMap[key] + handler;
        }

        public void Off<T>(MessageHandler<T> handler) where T : Google.Protobuf.IMessage
        {
            string key = typeof(T).Name;
            if (!delegateMap.ContainsKey(key))
            {
                delegateMap[key] = null;
            }
            delegateMap[key] = (MessageHandler<T>)delegateMap[key] - handler;
        }
    }

}
