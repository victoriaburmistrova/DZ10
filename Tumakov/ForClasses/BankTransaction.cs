namespace BankAccount_Task1
{
    class BankTransaction
    {
        private readonly DateTime transactionDate;
        private readonly double amount;
        public DateTime TransactionDate => transactionDate;
        public double Amount => amount;
        public BankTransaction(double amount)
        {
            this.amount = amount;
            transactionDate = DateTime.Now; 
        }
        public void PrintTransactionInfo()
        {
            Console.WriteLine($"Дата: {transactionDate}, Сумма: {amount} руб.");
        }
    }
}
