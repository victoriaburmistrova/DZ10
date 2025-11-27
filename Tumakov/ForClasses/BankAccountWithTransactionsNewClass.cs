using BankAccount_Task1;
using BankEnums;
namespace BankAccountWithTransactionsNew
{
    class BankAccountWithTransactionsNewClass
    {
        private static long lastAccountNumber = 1;
        private long accountNumber;
        private double balance;
        private BankAccountType accountType;
        private Queue<BankTransaction> transactions = new Queue<BankTransaction>();
        internal BankAccountWithTransactionsNewClass()
        {
            accountNumber = GenerateAccountNumber();
            balance = 0;
            accountType = BankAccountType.Current;
        }
        internal BankAccountWithTransactionsNewClass(double initialBalance)
        {
            accountNumber = GenerateAccountNumber();
            balance = initialBalance;
            accountType = BankAccountType.Current;
        }
        internal BankAccountWithTransactionsNewClass(BankAccountType type)
        {
            accountNumber = GenerateAccountNumber();
            accountType = type;
            balance = 0;
        }
        internal BankAccountWithTransactionsNewClass(BankAccountType type, double initialBalance)
        {
            accountNumber = GenerateAccountNumber();
            accountType = type;
            balance = initialBalance;
        }
        private static long GenerateAccountNumber()
        {
            lastAccountNumber++;
            return lastAccountNumber;
        }
        public long GetAccountNumber() { return accountNumber; }
        public double GetBalance() { return balance; }
        public BankAccountType GetAccountType() { return accountType; }
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"На счёт {accountNumber} поступило {amount} руб. Новый баланс: {balance} руб.");
                transactions.Enqueue(new BankTransaction(amount));
            }
            else Console.WriteLine("Сумма для внесения должна быть положительной.");
        }
        public void Withdraw(double amount)
        {
            if (amount > 0)
            {
                if (amount <= balance)
                {
                    balance -= amount;
                    Console.WriteLine($"Со счёта {accountNumber} снято {amount} руб. Остаток: {balance} руб.");
                    transactions.Enqueue(new BankTransaction(-amount));
                }
                else Console.WriteLine("Недостаточно средств для снятия.");
            }
            else Console.WriteLine("Сумма для снятия должна быть положительной.");
        }
        public void Transfer(BankAccountWithTransactionsNewClass fromAccount, double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма перевода должна быть положительной.");
                return;
            }

            if (fromAccount.GetBalance() >= amount)
            {

                fromAccount.Withdraw(amount);
                Deposit(amount);

                Console.WriteLine($"Перевод выполнен: {amount} руб. со счёта {fromAccount.accountNumber} на счёт {accountNumber}");
                Console.WriteLine($"Баланс отправителя: {fromAccount.GetBalance()} руб.");
                Console.WriteLine($"Баланс получателя: {GetBalance()} руб.");
            }
            else Console.WriteLine($"Недостаточно средств на счёте {fromAccount.accountNumber} для перевода {amount} руб.");
        }
        public void PrintInfo()
        {
            Console.WriteLine("Информация о банковском счете:");
            Console.WriteLine($"Номер счета: {accountNumber}");
            Console.WriteLine($"Баланс: {balance} руб.");
            Console.WriteLine($"Тип счета: {accountType}");
        }
        public void PrintAllTransactions()
        {
            Console.WriteLine($"История операций по счёту {accountNumber}:");
            foreach (BankTransaction transaction in transactions)
                transaction.PrintTransactionInfo();
        }
        public void Dispose()
        {
            string fileName = $"BankAccount_{accountNumber}_Transactions.txt";
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine($"История операций по счёту {accountNumber}:");
                foreach (BankTransaction transaction in transactions)
                    writer.WriteLine($"Дата: {transaction.TransactionDate}, Сумма: {transaction.Amount} руб.");
            }
            GC.SuppressFinalize(this);
            Console.WriteLine($"История операций сохранена в файл {fileName}");
        }
        // 1. Переопределение ToString
        public override string ToString()
        {
            return $"Счет №{accountNumber}, Тип: {accountType}, Баланс: {balance}";
        }

        // 2. Переопределение Equals
        public override bool Equals(object inputObject)
        {
            if (inputObject == null)
            {
                return false;
            }
            if (inputObject is BankAccountWithTransactionsNewClass == false)
            {
                return false;
            }
            BankAccountWithTransactionsNewClass otherAccount = (BankAccountWithTransactionsNewClass)inputObject;
            if (accountNumber == otherAccount.accountNumber)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public override int GetHashCode()
        {
            return accountNumber.GetHashCode();
        }

        public static bool operator ==(BankAccountWithTransactionsNewClass account1, BankAccountWithTransactionsNewClass account2)
        {
            if (ReferenceEquals(account1, null) && ReferenceEquals(account2, null))
            {
                return true;
            }
            if (ReferenceEquals(account1, null) || ReferenceEquals(account2, null))
            {
                return false;
            }
            return account1.Equals(account2);
        }

        public static bool operator !=(BankAccountWithTransactionsNewClass account1, BankAccountWithTransactionsNewClass account2)
        {
            return !(account1 == account2);
        }
    }

}
