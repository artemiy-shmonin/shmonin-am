using System;

namespace BankShmoninAS
{
    public sealed class BankAccountShmoninAS
    {
        public const string OverdraftShmoninAS = "На счёте недостаточно средств.";
        public const string NegativeDebitShmoninAS = "Списывать отрицательную сумму нельзя.";

        public string OwnerShmoninAS { get; }
        public double BalanceShmoninAS { get; private set; }

        public BankAccountShmoninAS(string owner, double openingBalance)
        {
            OwnerShmoninAS = owner;
            BalanceShmoninAS = openingBalance;
        }

        public void DebitShmoninAS(double amount)
        {
            if (amount > BalanceShmoninAS)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, OverdraftShmoninAS);
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), amount, NegativeDebitShmoninAS);

            BalanceShmoninAS -= amount;
        }

        public void CreditShmoninAS(double amount)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount));

            BalanceShmoninAS += amount;
        }
    }
}
