using DesignPattern_Factory;

Console.WriteLine("1. Email");
Console.WriteLine("2. SMS");

Console.Write("Select Notification: ");

int choice = Convert.ToInt32(Console.ReadLine());

string type = choice == 1 ? "Email" : "SMS";

INotification notification =
NotificationFactory.Create(type);

notification.Send("Welcome to our system!");