namespace OpenTgResearcherDesktop.Tests.MSTest;

[TestClass]
public class FilterRegistryTests
{
    [TestMethod]
    public void RegistryRowKeepsSavedIdentityAndState()
    {
        var dto = new TgStorage.Domain.Filters.TgEfFilterDto { Uid = Guid.NewGuid(), Name = "Документы", IsEnabled = true };
        var row = new OpenTgResearcherDesktop.ViewModels.TgFilterRuleRow(dto);

        Assert.AreEqual(dto.Uid, row.Uid);
        Assert.AreEqual("Документы", row.DisplayName);
        Assert.IsTrue(row.IsEnabled);
    }
}
