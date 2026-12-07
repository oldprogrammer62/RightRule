using Microsoft.Extensions.DependencyInjection;
using RightRule;
using RightRule.Models;
using RightRule.RightRuleSession;
using RightRule.RuleServices.RuleModels;
using RightRule.ServiceRegister;

namespace RightRuleTests;

public class GreaterThanOrEqualsTests
{
    private readonly Dictionary<string, object> _Data;

    public GreaterThanOrEqualsTests()
    {
        // Data
        _Data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            { "intvalue", 100 },
            { "floatvalue", 100.01 },
            { "datevalue", new DateOnly(1970, 01, 01) },
            { "datetimevalue", new DateTime(new DateOnly(1970, 01, 01), new TimeOnly(12, 30, 30)) }
        };
    }

    [Fact]
    public void WithDataCheck_CompactStatement_Symbols()
    {
        var services = new ServiceCollection();
        services.AddRightRule(new RightRuleOptions() { DataCheck = true }).UseCompactGrammar();
        using var provider = services.BuildServiceProvider();
        using var rr = provider.GetRequiredService<IRightRuleSession>();
        var ds = rr.DataService.RegisterData("a", 100);

        string context = "Context";
        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name")
            .Context(context)
            .Statement("a.a>=99")
            .Decision("GOOD")
            .Build();

        rr.RuleService.RegisterRule(rule);

        var result = rr.RuleService.ApplyRule(context);
        Assert.NotNull(result);
    }

    [Fact]
    public void WithDataCheck_LongStatement_Symbols()
    {
        var services = new ServiceCollection();
        services.AddRightRule(new RightRuleOptions() { DataCheck = true }).UseCompactGrammar();
        using var provider = services.BuildServiceProvider();
        using var rr = provider.GetRequiredService<IRightRuleSession>();
        var ds = rr.DataService.RegisterData("a", 100);

        string context = "Context";
        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name")
            .Context(context)
            .Statement("a.a >= 99")
            .Decision("GOOD")
            .Build();

        rr.RuleService.RegisterRule(rule);

        var result = rr.RuleService.ApplyRule(context);
        Assert.NotNull(result);
    }

    [Fact]
    public void WithDataCheck_CompactStatement_Words()
    {
        var services = new ServiceCollection();
        services.AddRightRule(new RightRuleOptions() { DataCheck = true }).UseCompactGrammar();
        using var provider = services.BuildServiceProvider();
        using var rr = provider.GetRequiredService<IRightRuleSession>();
        var ds = rr.DataService.RegisterData("a", 100);

        string context = "Context";
        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name")
            .Context(context)
            .Statement("a.agreaterthanorequals99")
            .Decision("GOOD")
            .Build();

        rr.RuleService.RegisterRule(rule);

        var result = rr.RuleService.ApplyRule(context);
        Assert.NotNull(result);
    }

    [Fact]
    public void WithDataCheck_LongStatement_Words()
    {
        var services = new ServiceCollection();
        services.AddRightRule(new RightRuleOptions() { DataCheck = true }).UseCompactGrammar();
        using var provider = services.BuildServiceProvider();
        using var rr = provider.GetRequiredService<IRightRuleSession>();
        var ds = rr.DataService.RegisterData("a", 100);

        string context = "Context";
        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name")
            .Context(context)
            .Statement("a.a greaterthanorequals 99")
            .Decision("GOOD")
            .Build();

        rr.RuleService.RegisterRule(rule);

        var result = rr.RuleService.ApplyRule(context);
        Assert.NotNull(result);
    }

    [Fact]
    public void GreaterThan_Int_And_Decimal()
    {

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Int Value Rule",
            Statement = @"Test.intvalue greaterthanorequals 10.00",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_Int()
    {
        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Int Value Rule",
            Statement = @"Test.intvalue greaterthanorequals 10",
            Context = "Context",
            Decision = "GREATERTHANOREQUALS",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThanEquals_Int()
    {
        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Equals Int Value Rule",
            Statement = @"Test.intvalue greaterthanorequals 100",
            Context = "Context",
            Decision = "GREATERTHANOREQUALS",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_Float()
    {
        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Float Value Rule",
            Statement = @"Test.floatvalue greaterthanorequals 99.9",
            Context = "Context",
            Decision = "GREATERTHANOREQUALS",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThanEquals_Float()
    {
        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Equals Float Value Rule",
            Statement = @"Test.floatvalue greaterthanorequals 100.01",
            Context = "Context",
            Decision = "GREATERTHANOREQUALS",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_DateOnly()
    {
        var date = new DateOnly(1969, 01, 01);

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Less Than Date Only Value Rule",
            Statement = @$"Test.datevalue greaterthanorequals ""{date}""",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_DateOnly_Equals()
    {
        var date = new DateOnly(1970, 01, 01);

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Less Than Date Only Value Rule",
            Statement = @$"Test.datevalue greaterthanorequals ""{date}""",
            Context = "Context",
            Decision = "EQUALS",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThanOrEquals_DateTime_DateDiff()
    {
        var date = new DateTime(new DateOnly(1969, 01, 01), new TimeOnly(12, 30, 30));

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Datetime Value Rule",
            Statement = @$"Test.datetimevalue greaterthanorequals ""{date}""",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_DateTime_TimeDiff()
    {
        var date = new DateTime(new DateOnly(1970, 01, 01), new TimeOnly(12, 25, 30));

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Datetime Value Rule",
            Statement = @$"Test.datetimevalue greaterthanorequals ""{date}""",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_DateTime_TimeDiff_Compact()
    {
        var date = new DateTime(new DateOnly(1970, 01, 01), new TimeOnly(12, 25, 30));

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Datetime Value Rule",
            Statement = @$"Test.datetimevalue>=""{date}""",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThanOrEquals_DateTime_Equals()
    {
        var date = new DateTime(new DateOnly(1970, 01, 01), new TimeOnly(12, 30, 30));

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Datetime Value Rule",
            Statement = @$"Test.datetimevalue greaterthanorequals ""{date}""",
            Context = "Context",
            Decision = "EQUALS",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(rule.Decision, appliedRule.Decision);
    }

    [Fact]
    public void NotGreaterThan()
    {
        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Not Greater Than Value Rule",
            Statement = @"Test.intvalue greaterthanorequals 1010",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(DefaultRule.DECISIONWORD, appliedRule.Decision);
    }

    [Fact]
    public void GreaterThan_SyntaxError()
    {
        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Greater Than Value Rule",
            Statement = @"Test.intvalue >== 10",
            Context = "Context",
            Decision = "GREATERTHAN",
        };

        var rr = new RightRule.RightRule().CreateSession();
        var newRule = rr.RuleService.RegisterRule(rule);
        rr.DataService.RegisterData("Test", _Data);

        var appliedRule = rr.RuleService.ApplyRule("Context");

        Assert.Equal(ErrorRule.DECISIONWORD, appliedRule.Decision);
    }
}
