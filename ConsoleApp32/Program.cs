namespace ConsoleApp32
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            BankAccount account1 = new BankAccount();
            account1.ShowAccountDetails();
            BankAccount account2 = new BankAccount("mohamedab", "1234567890", "0101234", "banha", 5000);
            account2.ShowAccountDetails();

        }
    }
}
