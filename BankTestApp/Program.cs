using BankLibrary;
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        //==================================================
        //=================== Упражнение 1 =================
        //==================================================
        Console.WriteLine("Упражнение 1");
        BankAccountFactory factory = new BankAccountFactory();
        long accountNumber1 = factory.CreateAccount();
        long accountNumber2 = factory.CreateAccount(1000);
        long accountNumber3 = factory.CreateAccount(BankAccountType.Saving);
        long accountNumber4 = factory.CreateAccount(BankAccountType.Saving, 5000);
        Console.WriteLine("Созданы следующие счета:");
        factory.PrintAllAccounts();
        BankAccountWithTransactionsClass account1 = factory.GetAccount(accountNumber1);
        if (account1 != null)
        {
            account1.Deposit(200);
            account1.Withdraw(50);
            account1.PrintAllTransactions();
        }
        BankAccountWithTransactionsClass accountNotExist = factory.GetAccount(9999);
        factory.CloseAccount(accountNumber2);
        Console.WriteLine("Счета после закрытия одного из них:");
        factory.PrintAllAccounts();

    }
}

