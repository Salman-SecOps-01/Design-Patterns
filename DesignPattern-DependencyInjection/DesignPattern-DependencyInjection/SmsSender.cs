using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern_DependencyInjection
{
    public class SmsSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("SMS: " + message);
        }
    }
}
