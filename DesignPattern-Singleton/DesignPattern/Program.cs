using DesignPattern;

class Program
{
    static void Main()
    {
        // First object request
        DatabaseConnection db1 =
        DatabaseConnection.GetInstance();

        // Second object request
        DatabaseConnection db2 =
        DatabaseConnection.GetInstance();

        db1.ShowMessage();

        // Check whether both references are same
        Console.WriteLine(
        Object.ReferenceEquals(db1, db2)
        );
    }
}