using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Network
{
    /// <summary>
    /// 会话对象占位类。
    /// 后续可以在这里统一封装连接、收发消息和断线清理等会话级能力。
    /// </summary>
    public class Session
    {
        private System.Net.Sockets.Socket mSocket;
    }
}
