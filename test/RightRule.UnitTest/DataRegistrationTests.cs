using RightRule;
using RightRule.LanguageProcessor.Evaluator;
using RightRule.Models;
using RightRule.RuleServices.RuleModels;

namespace RightRuleTests;

public class DataRegistrationTests
{
    private readonly Dictionary<string, object> _Data;

    public DataRegistrationTests()
    {
        // Data
        _Data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            { "name", "John" },
            { "surname", "Doe" },
            { "fullname", "John D. Doe" },
            { "numberoforders", 10 },
            { "goodpayer", true },
            { "joined", new DateTime(2020, 1, 1) } // yyyy mm dd
        };
    }

    [Fact]
    public void RegisterDataTest()
    {
        DefinedRule rule1 = new DefinedRule
        {
            Number = 1,
            Name = "Number of orders Rule",
            Statement = @"Test.numberoforders equals 10",
            Context = "AllContext",
            Decision = "ENOUGHORDERS",
        };

        var rr = new RightRule.RightRule().CreateSession();

        rr.DataService.RegisterData("Test", _Data);
        var registeredRule = rr.RuleService.RegisterRule(rule1);

        Assert.NotNull(registeredRule);
    }

    [Fact]
    public void RegisterListDataTest()
    {
        DefinedRule rule1 = new DefinedRule
        {
            Number = 1,
            Name = "Number of orders Rule",
            Statement = @"Test.numberoforders equals 10",
            Context = "AllContext",
            Decision = "ENOUGHORDERS",
        };

        var rr = new RightRule.RightRule().CreateSession();

        rr.DataService.RegisterData("Test", _Data);
        var registeredRule = rr.RuleService.RegisterRule(rule1);

        Assert.NotNull(registeredRule);
    }

    [Fact]
    public void RegisterDataAndApplyRulesTest()
    {
        // Rule
        DefinedRule rule1 = new DefinedRule
        {
            Number = 1,
            Name = "Number of orders Rule",
            Statement = @"Test.numberoforders equals 10",
            Context = "AllContext",
            Decision = "ENOUGHORDERS",
        };

        var rr = new RightRule.RightRule().CreateSession();

        rr.DataService.RegisterData("Test", _Data);
        var newRule1 = rr.RuleService.RegisterRule(rule1);

        var appliedRules = rr.RuleService.ApplyRules("AllContext", EvaluationTypeEnum.FIRST);
        var appliedRule = appliedRules.FirstOrDefault();
        Assert.NotNull(appliedRule);
        Assert.Equal(appliedRule.Decision, rule1.Decision);
    }

    [Fact]
    public void AddDataToExistingDataObjectRegistration()
    {
        var r1 = ("r1", 100);
        var r2 = ("r2", 200);

        var rr = new RightRule.RightRule().CreateSession();
        var added1 = rr.DataService.RegisterData("r", r1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, added1.Status);
        var dsName = Assert.Single(rr.DataService.GetDataSetNames());

        var added2 = rr.DataService.RegisterData("r", r2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, added2.Status);
        Assert.Equal(2, rr.DataService.GetDataItemNames(dsName).Count);
    }


    [Fact]
    public void AddDataToExistingData_RejectRegistration()
    {
        var r1 = ("r1", 100);
        var r2 = ("r1", 200);

        var rr = new RightRule.RightRule().CreateSession();
        var added1 = rr.DataService.RegisterData("r", r1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, added1.Status);
        Assert.Single(rr.DataService.GetDataSetNames());

        var added2 = rr.DataService.RegisterData("r", r2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, added2.Status);
        var dsName = Assert.Single(rr.DataService.GetDataSetNames());

        Assert.Single(rr.DataService.GetDataItemNames(dsName));
    }
}
