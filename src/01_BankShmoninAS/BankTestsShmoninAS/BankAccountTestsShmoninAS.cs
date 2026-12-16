using System;
using BankShmoninAS;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankTestsShmoninAS
{
    [TestClass]
    public sealed class BankAccountTestsShmoninAS
    {
        private const double OpeningBalanceShmoninAS = 264.75;
        private const double ToleranceShmoninAS = 0.000001;

        [TestMethod]
        public void DebitLeavesCorrectBalanceShmoninAS()
        {
            var account = new BankAccountShmoninAS("Артемий Шмонин", OpeningBalanceShmoninAS);
            const double expected = 198.50;

            account.DebitShmoninAS(66.25);

            Assert.AreEqual(expected, account.BalanceShmoninAS, ToleranceShmoninAS,
                "Неверный остаток после списания 66,25.");
        }

        [TestMethod]
        public void RejectBelowZeroShmoninAS()
        {
            var account = new BankAccountShmoninAS("Артемий Шмонин", OpeningBalanceShmoninAS);
            const double amount = -0.01;

            try
            {
                account.DebitShmoninAS(amount);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                StringAssert.Contains(ex.Message, BankAccountShmoninAS.NegativeDebitShmoninAS);
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(amount, (double)ex.ActualValue, ToleranceShmoninAS);
                Assert.AreEqual(OpeningBalanceShmoninAS, account.BalanceShmoninAS, ToleranceShmoninAS);
                return;
            }
            Assert.Fail("Ожидался отказ при списании суммы {0}.", amount);
        }

        [TestMethod]
        public void RejectAboveBalanceShmoninAS()
        {
            var account = new BankAccountShmoninAS("Артемий Шмонин", OpeningBalanceShmoninAS);
            const double amount = 264.76;

            try
            {
                account.DebitShmoninAS(amount);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                StringAssert.Contains(ex.Message, BankAccountShmoninAS.OverdraftShmoninAS);
                Assert.AreEqual("amount", ex.ParamName);
                Assert.AreEqual(amount, (double)ex.ActualValue, ToleranceShmoninAS);
                Assert.AreEqual(OpeningBalanceShmoninAS, account.BalanceShmoninAS, ToleranceShmoninAS);
                return;
            }
            Assert.Fail("Ожидался отказ при списании суммы {0}.", amount);
        }
    }
}
