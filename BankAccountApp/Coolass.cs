using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountApp
{
    public class Coolass
    {
        public string Owner {  get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balances { get; protected set; }

        public Coolass(String owner)
        {
            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balances = 0;
        }
        public virtual string Deposit(decimal amount)
        {
            if (amount <= 0)           
                return $"You can not deposit ${amount}";
            if (amount > 20000)
                return "AML deposit reached.";
            Balances += amount;
            return "Deposit completed successfully";
        }
        public string Withdraw(decimal amount)
        {
            if (amount <= 0)
                return $"You can not withdraw ${amount}";
            if (amount > Balances)
                return "You don't have enough money";
            Balances -= amount;
            return "Withdraw completed successfully";
        }
    }
}
