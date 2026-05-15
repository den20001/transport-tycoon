using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TTC
{
    public class EconomyManager
    {
        public event Action<double>? BalanceChanged;
        public event Action? OnBankrupt;

        public double Balance { get; private set; }
        public double Costs { get; private set; }

        public EconomyManager(double startingBalance = 100000)
        {
            Balance = startingBalance;
            Costs = 0;
        }

        public void AddIncome(double amount)
        {
            if (amount <= 0) return;

            Balance += amount;
            BalanceChanged?.Invoke(Balance);
        }

        // Költségek levonása
        public void DeductCost(double amount)
        {
            if (amount <= 0) return;

            Balance -= amount;
            Costs += amount;

            BalanceChanged?.Invoke(Balance);

            if (Balance < 0)
            {
                OnBankrupt?.Invoke(); //TODO: értesíteni az engine-t
            }
        }

        // Van-e elég pénz építeni/vásárolni
        public bool CanAfford(double amount)
        {
            return Balance >= amount;
        }

        public void Tick(double deltaTime)
        {
            // TODO: rendszeres (pl. havi) fenntartási költségek levonása
        }

        public void LoadState(double balance, double costs)
        {
            Balance = balance;
            Costs = costs;
            BalanceChanged?.Invoke(Balance);
        }
    }
}
