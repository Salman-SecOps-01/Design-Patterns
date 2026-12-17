using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern_Factory
{
    internal class NotificationFactory
    {
        public static INotification Create(string type)
        {
            if (type == "Email")
                return new EmailNotification();

            else if (type == "SMS")
                return new SMSNotification();

            else
                throw new Exception("Invalid Notification Type");
        }
    }
}
