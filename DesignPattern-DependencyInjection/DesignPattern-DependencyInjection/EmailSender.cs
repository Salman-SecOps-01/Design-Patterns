using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern_DependencyInjection
{
    public class EmailSender : IMessageSender

    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Email: " + message);
        }
    }
}
