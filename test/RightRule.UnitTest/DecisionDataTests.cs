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
            .Statement("Location.Population=2000000")
            .Decision("SAME")
            .DecisionData("$Location.Town")
            .OptionalData("Hello World from Optional")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1!.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        var result = rr.RuleService.ApplyRule("Context");
        Assert.NotNull(result);
        Assert.Equal(result.DecisionData, "New York");
    }

    [Fact]
    public void DecisionData_Good1()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$Location.Town")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Good2()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("The Location is: $Location.Town")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Good3()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$Location.Town is the Location")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Good4()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$Location.Town is the Location with a population of $Location.Population")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Good5()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);
        var drResult3 = rr.DataService.RegisterData("a", "a", "Hello World");


        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$a")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Good6()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);
        var drResult3 = rr.DataService.RegisterData("a", "a", "Hello World");


        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$a and $Location.Town")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Bad1()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$a.b")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.False(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Bad2()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$a.b and $c.d")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.False(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_GoodAndBad1()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$a.b and $Location.Town")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.False(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_GoodAndBad2()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$Location.Town and $a.b")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.False(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_Bad6()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$b $c")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule1);
        Assert.NotNull(rule1.RegisteredRule);
        var validationResult = rr.DataCheck(rule1.RegisteredRule);

        Assert.NotNull(validationResult);
        Assert.False(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_IdentifiersMayEndWithNonAlphabeticTerminators()
    {
        var rr = new RightRule.RightRule().CreateSession();
        rr.DataService.RegisterData("Location", "Town", "New York");
        rr.DataService.RegisterData("a", "a", "value");

        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("$Location.Town% and $a!")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule?.RegisteredRule);
        var validationResult = rr.DataCheck(rule!.RegisteredRule!);
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void DecisionData_JsonTerminators()
    {
        var rr = new RightRule.RightRule().CreateSession();
        rr.DataService.RegisterData("Location", "Town", "New York");
        rr.DataService.RegisterData("a", "a", "value");

        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("1=1")
            .Decision("SAME")
            .DecisionData("{$a and $Location.Town}")
            .Build()
            .Register(rr.RuleService);

        Assert.NotNull(rule?.RegisteredRule);
        var validationResult = rr.DataCheck(rule!.RegisteredRule!);
        Assert.True(validationResult.IsValid);
    }
}
