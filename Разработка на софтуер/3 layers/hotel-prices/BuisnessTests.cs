using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class BuisnessTests
{
    Buisness buisness = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        buisness = new Buisness();
    }

    [TestCleanup]
    public void TestCleanup()
    {
        Console.WriteLine("Test finished");
    }

    [TestMethod]
    public void CalculatePrice_MayStudio5Days_Returns50()
    {
        decimal result = buisness.CalculatePrice("May", "Studio", 5);

        Assert.AreEqual(50m, result);
    }

    [TestMethod]
    public void CalculatePrice_MayStudio10Days_Returns47_50()
    {
        decimal result = buisness.CalculatePrice("May", "Studio", 10);

        Assert.AreEqual(47.50m, result);
    }

    [TestMethod]
    public void CalculatePrice_JuneStudio20Days_Returns60_16()
    {
        decimal result = buisness.CalculatePrice("June", "Studio", 20);

        Assert.AreEqual(60.16m, result);
    }

    [TestMethod]
    public void CalculatePrice_WrongMonth_Returns0()
    {
        decimal result = buisness.CalculatePrice("January", "Studio", 5);

        Assert.AreEqual(0m, result);
    }

    [TestMethod]
    [DataRow("May", 5, 50.0)]
    [DataRow("May", 10, 47.5)]
    [DataRow("May", 20, 35.0)]
    public void CalculatePrice_Studio_ReturnsPrice(string month, int days, double expected)
    {
        decimal result = buisness.CalculatePrice(month, "Studio", days);

        Assert.AreEqual((decimal)expected, result);
    }

    [TestMethod]
    [Ignore("Total price for all days is not implemented")]
    public void CalculatePrice_MayStudio5Days_ReturnsTotal250()
    {
        decimal result = buisness.CalculatePrice("May", "Studio", 5);

        Assert.AreEqual(250m, result);
    }
}
