using System;

namespace BankShmoninAS
{
    internal static class ProgramShmoninAS
    {
        public static void Main()
        {
            var account = new BankAccountShmoninAS("Артемий Шмонин", 244.75);
            account.CreditShmoninAS(20.00);
            account.DebitShmoninAS(66.25);
            Console.WriteLine("Владелец счёта {0}. Остаток {1:F2}.",
                account.OwnerShmoninAS, account.BalanceShmoninAS);
        }
    }
}
