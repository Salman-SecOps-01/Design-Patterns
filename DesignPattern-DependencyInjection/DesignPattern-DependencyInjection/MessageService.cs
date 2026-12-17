using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern_DependencyInjection
{
    internal class MessageService
    {
        private readonly IMessageSender _sender;

        public MessageService(IMessageSender sender)
        {
            _sender = sender;
        }

        public void Notify()
        {
            _sender.SendMessage("Welcome to DI Pattern!");
        }
    }
}
