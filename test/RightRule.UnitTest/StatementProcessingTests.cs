using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Testing;
using RightRule.DataAdaptors;
using RightRule.DataAdaptors.DataAdaptorLibrary;
using RightRule.DataServices;
using RightRule.DataServices.DataLoader;
using RightRule.DataServices.DataSerializer;
using RightRule.DataServices.DataValidator;
using RightRule.Factories.DataLoaderFactory;
using RightRule.Factories.ParserFactory;
using RightRule.Factories.TokenizerFactory;
using RightRule.Models;
using RightRule.OperatorServices;
using RightRule.OperatorServices.OperatorLoader.CustomOperators;
using RightRule.OperatorServices.OperatorLoader.DefaultOperators;
using RightRule_Developer;
using System.Text.Json;

namespace RightRuleTests;

public class StatementProcessingTests
{
    [Fact]
    public void ProcessUnaryStatement()
    {
        RightRuleOptions options = new RightRuleOptions() { DataCheck = true, Diagnostics = true };

        var rr = new RightRule.RightRule(options).CreateSession();
        Assert.NotNull(rr);

        IPersonX person = new PersonX
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "",
            Age = 25
        };
        Assert.NotNull(person);

        var dataReg = rr.DataService.RegisterData("person", person);
        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var rule1 = rr.RuleService.BuildRule()
            .Number(1)
            .Name("Name")
            .Context("Context")
            .Statement("eval_person person")
            .Decision("GOOD")
            .Build()
            .Register(rr.RuleService);
        Assert.NotNull(rule1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, rule1.Status);

        var result = rr.RuleService.ApplyRule("Context");
        Assert.NotNull(result);
        Assert.Equal("GOOD", result.Decision);
    }

    [Fact]
    public void ProcessUnaryStatement_PersonJSON()
    {
        const string personJson = """
            {
              "$type": "Person",
              "FirstName": "Bob",
              "LastName": "The Builder",
              "Email": "bob@builders.com",
              "Age": 20
            }
            """;

        using var json = JsonDocument.Parse(personJson);
        var personObject = JsonRuntimeObjectFactory.Create(json.RootElement);

        var rr = new RightRule.RightRule(new RightRuleOptions() { DataCheck = true, Diagnostics = true }).CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var registration = rr.DataService.RegisterData(
            "Person",
            "Person",
            personObject);
        Assert.NotNull(registration);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration.Status);

        Console.WriteLine($"Data registration: {registration.Status}");
        Console.WriteLine($"Created CLR type: {personObject.GetType().FullName}");
        Console.WriteLine($"FirstName: {personObject.GetType().GetProperty("FirstName")?.GetValue(personObject)}");
        Console.WriteLine($"Age: {personObject.GetType().GetProperty("Age")?.GetValue(personObject)}");

        var rule = rr.RuleService.BuildRule()
            .Number(1)
            .Name("EvaluatePerson")
            .Context("UnaryTest")
            .Statement("eval_person Person")
            .Decision("PersonIsAdult")
            .Build();
        Assert.NotNull(rule);

        var ruleRegistration = rr.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleRegistration);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, ruleRegistration.Status);

        Console.WriteLine($"Rule registration: {ruleRegistration.Status}");

        var result = rr.RuleService.ApplyRule("UnaryTest");
        Assert.NotNull(result);
        Assert.Equal("PersonIsAdult", result.Decision);

        Console.WriteLine(
            $"Application: {result.Status}; rule={result.RuleName}; result={result.Result}; decision={result.Decision}");
    }

    [Fact]
    public void ParseStatement()
    {
        IOperatorService ops = new OperatorService(CreateDefaultLoader(), CreateCustomLoader());
        var opsResult = ops.RegisterAllOperators();

        IDataService ds = new DataService(
            new DataValidatorService(),
            new DataSerializerService(),
            new DataLoaderService(new DataLoaderFactory(new FakeLogger<DataLoaderFactory>())),
            new DataAdaptorService(new DataAdaptorLibraryManager(new FakeLogger<DataAdaptorLibraryManager>())),
            new FakeLogger<DataService>());
        IDataValidatorService dvs = new DataValidatorService();
        RightRuleOptions ro = new RightRuleOptions();

        var tokenizerFactory = new CompactGrammarTokenizerFactory(ops, ds, dvs, ro);
        ParserFactory parserFactory = new ParserFactory(tokenizerFactory);

        IPersonX personX = new PersonX
        {
            FirstName = "John",
            LastName = "Doe",
            Email = "",
            Age = 25
        };
        var regResult = ds.RegisterData("personX", personX);
        Assert.NotNull(regResult);

        var parser = parserFactory.BuildParser("eval_person personX");
        Assert.NotNull(parser);

        var node = parser.Parse();
        Assert.NotNull(node);
    }

    private static CustomOperatorLoader CreateCustomLoader() =>
        new(NullLogger<CustomOperatorLoader>.Instance);

    private static DefaultOperatorLoader CreateDefaultLoader() =>
        new(NullLogger<DefaultOperatorLoader>.Instance);
}

public interface IPersonX
{
    string FirstName { get; set; }
    string LastName { get; set; }
    string Email { get; set; }
    int Age { get; set; }
}

internal class PersonX : IPersonX
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public int Age { get; set; }
}

