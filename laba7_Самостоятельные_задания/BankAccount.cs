namespace laba7_Самостоятельные_задания
{
    internal class BankAccount
    {
        public string AccountNumber;
        private decimal Balance;

        public BankAccount(string accountNumber)
        {
            this.AccountNumber = accountNumber;
            this.Balance = 0;
        }

        public void Deposit(decimal amount)
        {
            this.Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount > this.Balance)
            {
                Console.WriteLine($"Недостаточно средств. Текущий баланс: {this.Balance}");
            }
            else
            {
                this.Balance -= amount;
                Console.WriteLine($"Со счета снято {amount}");
            }
        }

        public void PrintBalance()
        {
            Console.WriteLine($"Текущий баланс: {this.Balance}");
        }
    }
}
