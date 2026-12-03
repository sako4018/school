using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class DALTests
{
    [TestMethod]
    public void MayOctoberStudio_Returns50()
    {
        DAL dal = new DAL();

        double result = dal.MayOctoberStudio();

        Assert.AreEqual(50, result);
    }
}
