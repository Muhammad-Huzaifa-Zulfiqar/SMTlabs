namespace DesignPatterns
{
    // Facade: hides the three subsystem classes behind one simple method.
    internal class ATMFacade
    {
        private readonly Account account = new Account();
        private readonly Bank bank = new Bank();
        private readonly ATM atm = new ATM();

        public void WithdrawMoney()
        {
            account.VerifyAccount();
            bank.CheckBalance();
            atm.DispenseCash();
        }
    }
}
