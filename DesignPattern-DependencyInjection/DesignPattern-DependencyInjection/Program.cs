using DesignPattern_DependencyInjection;

class Program
{
    static void Main(string[] args)
    {
        // Dependency Injection
        IMessageSender sender = new EmailSender();
        IMessageSender sender1 = new SmsSender();

        MessageService service =
        new MessageService(sender);
        new MessageService(sender1);

        service.Notify();

        Console.ReadLine();
    }
}