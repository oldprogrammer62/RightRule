using RightRule;
using RightRule.Models;

namespace RightRuleTests;

public class DataValidatorTests
{
    [Fact]
    public void DataValidationService_ValidateData_Success()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("a", 100);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("a = 100")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.True(dataCheck.IsValid);
    }

    [Fact]
    public void DataValidationService_ValidateData_SuccessNot()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("a", 100);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("not a = 100")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.True(dataCheck.IsValid);
    }

    [Fact]
    public void DataValidationService_ValidateData_ComplexSuccess()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("a", 100);
        rr.DataService.RegisterData("b", 200);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("a = 100 and b.b = 200")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.True(dataCheck.IsValid);
    }

    [Fact]
    public void DataValidationService_ValidateData_False()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("b", 100);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("a = 100")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.False(dataCheck.IsValid);
    }

    [Fact]
    public void DataValidationService_ValidateData_FailNot()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("a", 100);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("not b = 100")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.False(dataCheck.IsValid);
    }

    [Fact]
    public void DataValidationService_ValidateData_FalseComplex()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("a", 100);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("a = 100 and b.b = 200")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.False(dataCheck.IsValid);
    }

    [Fact]
    public void DataValidationService_ValidateData_FalseComplex2()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = false }).CreateSession();

        rr.DataService.RegisterData("a", 100);

        var ruleRegResult = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("b.b = 100 and a = 200")
            .Decision("Decision1")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(ruleRegResult.RegisteredRule);

        var dataCheck = rr.DataCheck(ruleRegResult.RegisteredRule);
        Assert.False(dataCheck.IsValid);
    }

    [Fact]
    public void ValidatorTest_Success()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = true }).CreateSession();

        var r1 = rr.DataService.RegisterData("a", 100);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, r1.Status);

        var r2 = rr.DataService.RegisterData("b", 100);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, r2.Status);

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"a", 100},
            {"b", 100}
        };
        var r3 = rr.DataService.RegisterData("Data", data);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, r3.Status);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("a = 100 and b.b = 100 and Data.a = 100 and Data.b = 100")
            .Decision("Decision1")
            .Build();
        var rule1reg = rr.RuleService.RegisterRule(rule1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, rule1reg.Status);
    }

    [Fact]
    public void ValidatorTest_Fail()
    {
        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = true }).CreateSession();

        var r1 = rr.DataService.RegisterData("a", 100);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, r1.Status);

        var r2 = rr.DataService.RegisterData("b", 100);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, r2.Status);

        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            {"a", 100},
            {"b", 100}
        };
        var r3 = rr.DataService.RegisterData("Data", data);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, r3.Status);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name1")
            .Context("Context")
            .Statement("a = 100 and b.b = 100 and Data.a = 100 and Data.b = 100 and NotFound = 10")
            .Decision("Decision1")
            .Build();
        var rule1reg = rr.RuleService.RegisterRule(rule1);
        Assert.Equal(RegistrationStatusEnum.ERROR, rule1reg.Status);
        Assert.Contains("NotFound", rule1reg.Message);
    }

    [Fact]
    public void Validate_Identifiers_True()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var validationResult = rr.DataCheck("Location.Town");
        Assert.True(validationResult.IsValid);

        var validationResult2 = rr.DataCheck("Location.Population");
        Assert.True(validationResult2.IsValid);
    }

    [Fact]
    public void Validate_Identifiers_False()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var drResult = rr.DataService.RegisterData("Location", "Town", "New York");
        var drResult2 = rr.DataService.RegisterData("Location", "Population", 2000000);

        var validationResult = rr.DataCheck("Location.City");
        Assert.False(validationResult.IsValid);

        var validationResult2 = rr.DataCheck("Location.Number");
        Assert.False(validationResult2.IsValid);
    }
}
