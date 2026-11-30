using RightRule.DataServices.Data;
using RightRule.Models;
using RightRule.RightRuleSession;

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

    [Fact]
    public void DataRegistration_Dictionary_Test_UsingMethodCreatedByDeveloper()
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

        // Trust that rr is updated by reference
        RegisterData_DiscountValues(rr);

        var dataset = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(dataset);
        Assert.Equal(4, dataset.DataItems.Count);

        string fieldName;
        object fieldValue;
        DataItem? dataItem;

        fieldName = "LowValueOrder";
        fieldValue = 10;
        dataItem = rr.DataService.GetDataItem("DiscountValues", fieldName);
        Assert.NotNull(dataItem);
        Assert.Equal(fieldName, dataItem.Key);
        Assert.Equal(fieldValue, dataItem.Value);

        fieldName = "HighValueOrder";
        fieldValue = 25;
        dataItem = rr.DataService.GetDataItem("DiscountValues", fieldName);
        Assert.NotNull(dataItem);
        Assert.Equal(fieldName, dataItem.Key);
        Assert.Equal(fieldValue, dataItem.Value);

        fieldName = "HighestValueOrder";
        fieldValue = 50;
        dataItem = rr.DataService.GetDataItem("DiscountValues", fieldName);
        Assert.NotNull(dataItem);
        Assert.Equal(fieldName, dataItem.Key);
        Assert.Equal(fieldValue, dataItem.Value);

        fieldName = "NewCustomerOrder";
        fieldValue = 2;
        dataItem = rr.DataService.GetDataItem("DiscountValues", fieldName);
        Assert.NotNull(dataItem);
        Assert.Equal(fieldName, dataItem.Key);
        Assert.Equal(fieldValue, dataItem.Value);
    }

    [Fact]
    public void RuleRegistration_CreatedByDeveloper()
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

        // Trust that rr is updated by reference
        RegisterRules_NewCustomer(rr);

        var rules = rr.RuleService.GetRegisteredRules();
        Assert.NotNull(rules);
        Assert.NotEmpty(rules);
        Assert.Equal(2, rules.Count);
    }

    private bool RegisterData_DiscountValues(IRightRuleSession rr)
    {
        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["LowValueOrder"] = 10,
            ["HighValueOrder"] = 25,
            ["HighestValueOrder"] = 50,
            ["NewCustomerOrder"] = 2,
        };
        rr.DataService.RegisterData("DiscountValues", data);
        return true;
    }

    private bool RegisterRules_NewCustomer(IRightRuleSession rr)
    {
        var ruleRegistration1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("CustomerAllowed")
            .Context("NewCustomer")
            .Statement("Person.Age >= 21")
            .Decision("Allowed")
            .DecisionData("\"\"")
            .OptionalData("\"\"")
            .Build()
            .Register(rr.RuleService);
        var ruleRegistration2 = rr.RuleService.BuildRule()
            .Number(2)
            .Name("CustomerNotAllowed")
            .Context("NewCustomer")
            .Statement("Person.Age < 21")
            .Decision("NotAllowed")
            .DecisionData("\"\"")
            .OptionalData("\"\"")
            .Build()
            .Register(rr.RuleService);
        return true;
    }
}
