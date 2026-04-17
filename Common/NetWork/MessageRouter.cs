using Common;
using Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Network
{


    /// <summary>
    /// 路由队列中的单条消息单元。
    /// 用于把消息发送者和解析后的消息体一起保存起来，等待后续分发处理。
    /// </summary>
    class Msg
    {
        public NetConnection sender;
        public Proto.Package message;
    }

    /// <summary>
    /// 消息路由器。
    /// 当前阶段主要负责把收到的消息压入队列，后续可以继续扩展为真正的消息分发中心。
    /// </summary>
    public class MessageRouter : SingletonBase<MessageRouter>
    {
        int ThreadCount = 1;
        int WorkerCount = 0;
        bool isRunning = false;
        AutoResetEvent threadEvent = new AutoResetEvent(true);

        private Queue<Msg> messageQueue = new Queue<Msg>();


        public delegate void MessageHandler<T>(NetConnection sender, T message);
        private Dictionary<string,Delegate> delegateMap  = new Dictionary<string,Delegate>();


        /// <summary>
        /// 把收到的消息加入路由队列，等待后续统一分发处理。
        /// </summary>
        /// <param name="sender">消息来源连接。</param>
        /// <param name="message">已经解析完成的 protobuf 消息对象。</param>
        public void AddMessage(NetConnection sender, Proto.Package message)
        {
            messageQueue.Enqueue(new Msg (){ sender = sender,message = message });
            threadEvent.Set();
        }

        public void On<T>(MessageHandler<T> handler) where T : Google.Protobuf.IMessage
        {
            string typename= typeof(T).Name;
            if (!delegateMap.ContainsKey(typename))
            {
                delegateMap[typename] = null;
            }
            delegateMap[typename] = (MessageHandler<T>)delegateMap[typename] + handler;
            Console.WriteLine(typename + ":" + delegateMap[typename].GetInvocationList().Length); 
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

        void Fire<T>(NetConnection sender,T msg)
        {
            string type  = typeof(T).Name;
            if (delegateMap.ContainsKey(type))
            {
                MessageHandler<T> handler = (MessageHandler<T>)delegateMap[type];
                try
                {
                    handler?.Invoke(sender, msg);
                }
                catch (Exception ex )
                {
                    Console.WriteLine("MessageRouter.Fire error" + ex.StackTrace);
                }
            }
        }

        public void Start(int ThreadCount)
        {
            isRunning = true;
            this.ThreadCount = Math.Min(Math.Max(ThreadCount, 1),200);
            this.ThreadCount = Math.Min(ThreadCount, 200);
            for (int i = 0; i < this.ThreadCount; i++)
            {
                ThreadPool.QueueUserWorkItem(new WaitCallback(MessageWork));
            }
            while (WorkerCount < this.ThreadCount)
            {
                Thread.Sleep(100);
            }
        }

        public void Stop()
        {
            isRunning = false;
            messageQueue.Clear();
            while (WorkerCount > 0)
            {
                threadEvent.Set();
            }
            Thread.Sleep(100);
        }
        private void MessageWork(object? state)
        {
            Console.WriteLine("MessageWork thread start");
            try
            {
                WorkerCount = Interlocked.Increment(ref WorkerCount);
                while (isRunning)
                {
                    if(messageQueue.Count == 0)
                    {
                        threadEvent.WaitOne();
                        continue;
                    }
                    Msg msg = messageQueue.Dequeue();
                    Proto.Package package = msg.message;
                    if (package != null)
                    {
                        if (package.Request != null)
                        {
                            DoRequest(msg.sender,package.Request);
                        }

                        if (package.Response != null)
                        {
                            DoResponse(msg.sender,package.Response);
                        }
                    }

                }
            }
            catch (Exception ex)
            { }
            finally
            {
                WorkerCount = Interlocked.Decrement(ref WorkerCount);
            }
            Console.WriteLine("MessageWork thread End");
        }

        private void DoRequest(NetConnection sender, Proto.Request request)
        {
                if (request.UserRegister != null)
                {
                    Fire(sender, request.UserRegister);
                }
                if (request.UserLogin != null)
                {
                   Fire(sender,request.UserLogin);
                }
        }
        private void DoResponse(NetConnection sender, Proto.Response response)
        {
            if (response.UserRegister != null)
            {
                Fire(sender, response.UserRegister);
            }
            if (response.UserLogin != null)
            {
                Fire(sender,response.UserLogin);
            }
        }


    }

}
