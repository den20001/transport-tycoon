using Microsoft.VisualStudio.TestTools.UnitTesting;
using TTC;
namespace TTC_Test;

[TestClass]
public class EconomyManagerTests
{
    [TestMethod]
    public void EconomyManager_DefaultConstructor_ShouldSetStartingBalance()
    {
        var economy = new EconomyManager();
        Assert.AreEqual(100000, economy.Balance);
        Assert.AreEqual(0, economy.Costs);
    }

    [TestMethod]
    public void AddIncome_ValidAmount_ShouldIncreaseBalance()
    {
        var economy = new EconomyManager(1000);
        economy.AddIncome(500);
        Assert.AreEqual(1500, economy.Balance);
    }

    [TestMethod]
    public void AddIncome_NegativeAmount_ShouldNotChangeBalance()
    {
        var economy = new EconomyManager(1000);
        economy.AddIncome(-200); // 0 vagy negatív értéket ignorálnia kell
        Assert.AreEqual(1000, economy.Balance);
    }

    [TestMethod]
    public void DeductCost_ValidAmount_ShouldDecreaseBalance_AndIncreaseCosts()
    {
        var economy = new EconomyManager(1000);
        economy.DeductCost(200);

        Assert.AreEqual(800, economy.Balance);
        Assert.AreEqual(200, economy.Costs);
    }

    [TestMethod]
    public void CanAfford_ShouldReturnTrueIfEnoughMoney()
    {
        var economy = new EconomyManager(1000);
        Assert.IsTrue(economy.CanAfford(1000));
        Assert.IsTrue(economy.CanAfford(500));
        Assert.IsFalse(economy.CanAfford(1001));
    }

    [TestMethod]
    public void DeductCost_BelowZero_ShouldTriggerBankruptEvent()
    {
        var economy = new EconomyManager(100);
        bool isBankrupt = false;

        economy.OnBankrupt += () => isBankrupt = true;

        economy.DeductCost(150); // Ezzel -50 lesz az egyenleg

        Assert.IsTrue(isBankrupt, "A csõd esemény nem hívódott meg!");
    }
}
