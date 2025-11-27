
namespace BankLibrary
{
    public class BankAccountFactory
    {
        private Dictionary<long, BankAccountWithTransactionsClass> HashTableForAccounts
            = new Dictionary<long, BankAccountWithTransactionsClass>();

        //Без параметров
        public long CreateAccount()
        {
            BankAccountWithTransactionsClass account = new BankAccountWithTransactionsClass();
            HashTableForAccounts.Add(account.GetAccountNumber(), account);
            return account.GetAccountNumber();
        }
        //С начальными средствами
        public long CreateAccount(double initialBalance)
        {
            BankAccountWithTransactionsClass account = new BankAccountWithTransactionsClass(initialBalance);
            HashTableForAccounts.Add(account.GetAccountNumber(), account);
            return account.GetAccountNumber();
        }
        //С типом
        public long CreateAccount(BankAccountType type)
        {
            BankAccountWithTransactionsClass account = new BankAccountWithTransactionsClass(type);
            HashTableForAccounts.Add(account.GetAccountNumber(), account);
            return account.GetAccountNumber();
        }
        //С типом и начальными средствами
        public long CreateAccount(BankAccountType type, double initialBalance)
        {
            BankAccountWithTransactionsClass account = new BankAccountWithTransactionsClass(type, initialBalance);
            HashTableForAccounts.Add(account.GetAccountNumber(), account);
            return account.GetAccountNumber();
        }
        // Получение счета по номеру
        public BankAccountWithTransactionsClass GetAccount(long accountNumber)
        {
            BankAccountWithTransactionsClass account;
            if (HashTableForAccounts.TryGetValue(accountNumber, out account))
            {
                return account;
            }
            else
            {
                Console.WriteLine($"Счет с номером {accountNumber} не найден.");
                return null;
            }
        }
        // Закрытие счета
        public bool CloseAccount(long accountNumber)
        {
            if (HashTableForAccounts.ContainsKey(accountNumber))
            {
                HashTableForAccounts.Remove(accountNumber);
                Console.WriteLine($"Счет {accountNumber} успешно закрыт.");
                return true;
            }
            else
            {
                Console.WriteLine($"Счет {accountNumber} не найден.");
                return false;
            }
        }
        // Печать всех счетов (для проверки)
        public void PrintAllAccounts()
        {
            foreach (BankAccountWithTransactionsClass account in HashTableForAccounts.Values)
            {
                account.PrintInfo();
                Console.WriteLine(string.Empty);
            }
        }
    }

}
