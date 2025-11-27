namespace BankLibrary
{
    public class BankTransaction
    {
        private readonly DateTime transactionDate;
        private readonly double amount;

        public DateTime TransactionDate => transactionDate;
        public double Amount => amount;
        public BankTransaction(double amount)
        {
            this.amount = amount;
            this.transactionDate = DateTime.Now; 
        }

        public void PrintTransactionInfo()
        {
            Console.WriteLine($"Дата: {transactionDate}, Сумма: {amount} руб.");
        }
    }
}
