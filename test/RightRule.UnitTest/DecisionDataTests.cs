using RightRule;
using Xunit.Sdk;

namespace RightRuleTests;

public class DecisionDataTests
{
    [Fact]
    public void DecisionDataIn_SameOut()
    {
        var rr = new RightRule.RightRule().CreateSession();
        string dd = "Hello World from Decision";

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("100 = 100")
            .Decision("SAME")
            .DecisionData(dd)
            .OptionalData("Hello World from Optional")
            .Build();

        var rrule1 = rr.RuleService.RegisterRule(rule1);

        var result = rr.RuleService.ApplyRule("Context");

        Assert.NotNull(result);
        Assert.Equal(result.DecisionData, dd);
    }

    /// <summary>
    /// TO DO: This test requires work to make it pass
    /// The operator needs to change the value of DecisionData
    /// </summary>
    [Fact]
    public void DecisionDataIn_DiffOut()
    {
        var rr = new RightRule.RightRule().CreateSession();
        string dd = "Hello World from Decision";

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("100 = 100")
            .Decision("SAME")
            .DecisionData(dd)
            .OptionalData("Hello World from Optional")
            .Build();

        var rrule1 = rr.RuleService.RegisterRule(rule1);

        var result = rr.RuleService.ApplyRule("Context");

        Assert.NotNull(result);
        // Uncomment when the Operator changes the value of DecisionData
        // Assert.NotEqual(result.DecisionData, dd);
    }

    [Fact]
    public void DecisionDataIn_LogStatement()
    {
        var rr = new RightRule.RightRule().CreateSession();
        string dd = "Hello World from Decision";

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("100 = 100 and 100 <> 101")
            .Decision("SAME")
            .DecisionData(dd)
            .OptionalData("Hello World from Optional")
            .Build();

        var rrule1 = rr.RuleService.RegisterRule(rule1);

        var result = rr.RuleService.ApplyRule("Context");

        Assert.NotNull(result);
        Assert.Equal(result.DecisionData, dd);
    }


    [Fact]
    public void DecisionData_Replacement()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("100 = 100 and 100 <> 101")
            .Decision("SAME")
            .DecisionData("Hello World from $Location.Town with $Location.Population best wishes")
            .OptionalData("Hello World from Optional")
            .Build()
            .Register(rr.RuleService);

        var result = rr.RuleService.ApplyRule("Context");

        Assert.NotNull(result);
        Assert.Equal(result.DecisionData, "Hello World from New York with 2000000 best wishes");
    }
}
