using RightRule;
using RightRule.LanguageProcessor;
using RightRule.Models;
using RightRule.RightRuleSession;
using RightRule.RuleServices.RuleModels.BaseModels;
using RightRule.ServiceRegister;
using System;
using System.Collections.Generic;

namespace RightRuleTests;

public class RightRuleDeveloper_Tests
{

    [Fact]
    public void Developer_Integration_Test_FIRST()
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
        Assert.NotNull(rr.RuleService);

        var dataRegistered = RegisterData(rr);
        Assert.True(dataRegistered);

        var rulesRegistered = RegisterRules(rr);
        Assert.True(rulesRegistered);

        var appliedRules = ApplyRules(rr, "NewCustomer", RightRule.LanguageProcessor.Evaluator.EvaluationTypeEnum.FIRST);
        Assert.NotNull(appliedRules);
        var appliedRule = Assert.Single(appliedRules);
        Assert.Equal("CustomerAllowed", appliedRule.RuleName);

        ProcessDecision_NewCustomer(appliedRules);
    }

    private bool RegisterRules(IRightRuleSession rr)
    {
        var registrationSucceeded = true;
        registrationSucceeded = RegisterRules_NewCustomer(rr) && registrationSucceeded;
        registrationSucceeded = RegisterRules_PlaceOrder(rr) && registrationSucceeded;
        return registrationSucceeded;
    }

    private bool RegisterRules_NewCustomer(IRightRuleSession rr)
    {
        var ruleRegistration = rr.RuleService.BuildRule()
            .Number(1)
            .Name("CustomerAllowed")
            .Context("NewCustomer")
            .Statement("Person.Age>=Configuration.AgeLimit and Person.Valid equals true")
            .Decision("Allowed")
            .DecisionData("")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);
        if (ruleRegistration.Status != RegistrationStatusEnum.SUCCESS) return false;
        var ruleRegistration2 = rr.RuleService.BuildRule()
            .Number(2)
            .Name("CustomerNotAllowed")
            .Context("NewCustomer")
            .Statement("Person.Age<Configuration.AgeLimit")
            .Decision("NotAllowed")
            .DecisionData("")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);
        if (ruleRegistration2.Status != RegistrationStatusEnum.SUCCESS) return false;
        return true;
    }

    private bool RegisterRules_PlaceOrder(IRightRuleSession rr)
    {
        var ruleRegistration = rr.RuleService.BuildRule()
            .Number(1)
            .Name("NewCustLowValue")
            .Context("PlaceOrder")
            .Statement("OrderHistory.NumberOfOrders<3 and Order.value<100")
            .Decision("NewCustLowValue")
            .DecisionData("{Discount: $DiscountValues.LowValueOrder}")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);
        if (ruleRegistration.Status != RegistrationStatusEnum.SUCCESS) return false;
        var ruleRegistration2 = rr.RuleService.BuildRule()
            .Number(2)
            .Name("NewCustHighValue")
            .Context("PlaceOrder")
            .Statement("OrderHistory.NumberOfOrders<3 and Order.value>=100")
            .Decision("NewCustHighValue")
            .DecisionData("{Discount: $DiscountValues.HighValueOrder}")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);
        if (ruleRegistration2.Status != RegistrationStatusEnum.SUCCESS) return false;
        var ruleRegistration3 = rr.RuleService.BuildRule()
            .Number(3)
            .Name("ExistCustLowValue")
            .Context("PlaceOrder")
            .Statement("OrderHistory.NumberOfOrders>=3 and Order.Value<100")
            .Decision("ExistingCustLowValue")
            .DecisionData("{Discount: $DiscountValues.HighValueOrder}")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);
        if (ruleRegistration3.Status != RegistrationStatusEnum.SUCCESS) return false;
        var ruleRegistration4 = rr.RuleService.BuildRule()
            .Number(4)
            .Name("ExistingCustHighValue")
            .Context("PlaceOrder")
            .Statement("OrderHistory.NumberOfOrders>=3 and Order.value>=100")
            .Decision("ExistingCustHighValue")
            .DecisionData("{Discount: $DiscountValues.HighestValueOrder}")
            .OptionalData("")
            .Build()
            .Register(rr.RuleService);
        if (ruleRegistration4.Status != RegistrationStatusEnum.SUCCESS) return false;
        return true;
    }

    private void ProcessDecision_NewCustomer(List<RightRuleResult<IProcessedRule>> results)
    {
        if (results == null || results.Count == 0)
        {
            return;
        }
        RightRuleResult<IProcessedRule>? priorityRule = GetPriorityRule(results);
        if (priorityRule == null)
        {
            return;
        }
        switch (priorityRule.Decision)
        {
            case "Allowed": break;
            case "NotAllowed": break;
            default:
                Console.WriteLine($"Unknown decision: {priorityRule.Decision}");
                break;
        }
    }


    private void ProcessDecision_PlaceOrder(List<RightRuleResult<IProcessedRule>> results)
    {
        if (results == null || results.Count == 0)
        {
            return;
        }
        RightRuleResult<IProcessedRule>? priorityRule = GetPriorityRule(results);
        if (priorityRule == null)
        {
            return;
        }
        switch (priorityRule.Decision)
        {
            case "NewCustLowValue": break;
            case "NewCustHighValue": break;
            case "ExistingCustLowValue": break;
            case "ExistingCustHighValue": break;
            default:
                Console.WriteLine($"Unknown decision: {priorityRule.Decision}");
                break;
        }
    }


    private RightRuleResult<IProcessedRule>? GetPriorityRule(List<RightRuleResult<IProcessedRule>> results)
    {
        if (results == null || results.Count == 0)
        {
            return null;
        }
        return results[0];
    }

    public List<RightRule.RightRuleResult<IProcessedRule>> ApplyRules(IRightRuleSession rr, string contextName, RightRule.LanguageProcessor.Evaluator.EvaluationTypeEnum? evaluationType)
    {
        if (string.IsNullOrWhiteSpace(contextName)) return new List<RightRule.RightRuleResult<IProcessedRule>>();
        evaluationType ??= RightRule.LanguageProcessor.Evaluator.EvaluationTypeEnum.FIRST;
        var results = rr.RuleService.ApplyRules(contextName, evaluationType.Value);
        return results ?? new List<RightRule.RightRuleResult<IProcessedRule>>();
    }


    // DATA
    private bool RegisterData(IRightRuleSession rr)
    {
        if (!RegisterData_Person(rr)) return false;
        if (!RegisterData_Order(rr)) return false;
        if (!RegisterData_DiscountValues(rr)) return false;
        if (!RegisterData_OrderHistory(rr)) return false;
        if (!RegisterData_Configuration(rr)) return false;
        return true;
    }

    private bool RegisterData_Person(IRightRuleSession rr)
    {
        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["Name"] = "John",
            ["Surname"] = "Smith",
            ["Age"] = 32,
            ["Customer"] = true,
            ["Valid"] = true,
        };
        rr.DataService.RegisterData("Person", data);
        return true;
    }

    private bool RegisterData_Order(IRightRuleSession rr)
    {
        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["value"] = 500,
        };
        rr.DataService.RegisterData("Order", data);
        return true;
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

    private bool RegisterData_OrderHistory(IRightRuleSession rr)
    {
        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["NumberOfOrders"] = 1,
        };
        rr.DataService.RegisterData("OrderHistory", data);
        return true;
    }

    private bool RegisterData_Configuration(IRightRuleSession rr)
    {
        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["AgeLimit"] = 25,
        };
        rr.DataService.RegisterData("Configuration", data);
        return true;
    }
}
