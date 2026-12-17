using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern_DependencyInjection
{
    internal interface IMessageSender
    {
        void SendMessage(string message);
    }
}
