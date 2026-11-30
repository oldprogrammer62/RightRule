using RightRule.Models;

namespace RightRuleTests;

public class Developer_Tests
{
    [Fact]
    public void DataRegistration_Dictionary_Test()
    {
        RightRuleOptions options = new RightRuleOptions()
        {
            DataCheck = false,
            Diagnostics = true,
            LoadCustomOperators = true,
            LoadDefaultOperators = true
        };
        var rr = new RightRule.RightRule(options).CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["Name"] = "John",
            ["Surname"] = "Smith",
            ["Age"] = 20,
        };
        var dr = rr.DataService.RegisterData("Person", data);
        Assert.NotNull(dr);
        Assert.Equal("SUCCESS", dr.Status.ToString());

        var datas = rr.DataService.GetDataSetNames();
        Assert.NotNull(datas);
        
        var dataFound = Assert.Single(datas);
        Assert.Equal("Person", dataFound);
    }

    [Fact]
    public void DataRegistration_SimpleVariables_Test()
    {
        RightRuleOptions options = new RightRuleOptions()
        {
            DataCheck = false,
            Diagnostics = true,
            LoadCustomOperators = true,
            LoadDefaultOperators = true
        };
        var rr = new RightRule.RightRule(options).CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var Name = "John";
        var d1 = rr.DataService.RegisterData("Person", Name);
        Assert.NotNull(d1);
        Assert.Equal("SUCCESS", d1.Status.ToString());

        var Surname = "Smith";
        var d2 = rr.DataService.RegisterData("Person", Surname);
        Assert.NotNull(d2);
        Assert.Equal("SUCCESS", d2.Status.ToString());

        var Age = 20;
        var d3 = rr.DataService.RegisterData("Person", Age);
        Assert.NotNull(d3);
        Assert.Equal("SUCCESS", d3.Status.ToString());

        var datas = rr.DataService.GetDataSetNames();
        Assert.NotNull(datas);
    }
}
