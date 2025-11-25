using Week5.Task1;

namespace Week5.Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            BankAccount myAcc = new BankAccount("NABIL23001349", 5000);

            Console.WriteLine("Account Number: " + myAcc.AccountNumber);
            Console.WriteLine("Initial Balance: " + myAcc.Balance);

            myAcc.Deposit(2000);
            myAcc.Withdraw(1500);

            Console.WriteLine("Remaining Balance: " + myAcc.Balance);

        }
    }
}