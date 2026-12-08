using RightRule;
using RightRule.LanguageProcessor.SyntaxChecker;
using RightRule.Models;
using RightRule.RuleServices.RuleModels;

namespace RightRuleTests;

public class SyntaxCheckTests
{
    private readonly Dictionary<string, object> _Data;

    public SyntaxCheckTests()
    {
        // Data
        _Data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            { "A", 1 },
            { "B", 2 },
            { "C", 3 },
            { "D", 4 },
            { "E", 1 }
        };
    }

    [Fact]
    public async Task ValidStatement_TextualOperator()
    {
        var rr = new RightRule.RightRule().CreateSession();
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync("Data.name equals \"John\" and Data.numberoforders equals 10");

        Assert.True(result.IsValid);
        Assert.DoesNotContain(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task ValidStatement_SymbolicOperator()
    {
        var rr = new RightRule.RightRule().CreateSession();
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync("Data.name=\"John\" and Data.numberoforders=10");

        Assert.True(result.IsValid);
        Assert.DoesNotContain(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task ValidStatement_ReturnsValid()
    {
        var rr = new RightRule.RightRule().CreateSession();
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync("Data.name equals \"John\" and Data.numberoforders equals 10");

        Assert.True(result.IsValid);
        Assert.DoesNotContain(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task ValidStatement_WithArray()
    {
        var rr = new RightRule.RightRule().CreateSession();
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync("number in [1,2,3,4,5]");

        Assert.True(result.IsValid);
        Assert.DoesNotContain(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task ValidStatement_WithArrayInvalid()
    {
        var rr = new RightRule.RightRule().CreateSession();
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync("number in [1,2,3,4,5");

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task UnterminatedString_ReportsDiagnostic_WithSuggestion()
    {
        var rr = new RightRule.RightRule().CreateSession();
        var stmt = "Data.name equals \"John";
        var result = await rr.SyntaxCheckAsync(stmt);

        Assert.False(result.IsValid);
        var diag = result.Diagnostics.FirstOrDefault();
        Assert.NotNull(diag);
        Assert.Contains("Unterminated", diag.Message, System.StringComparison.OrdinalIgnoreCase);
        Assert.NotNull(diag.Suggestion);
        Assert.True(diag.Position >= 0);
        Assert.True(diag.Length >= 1);
        Assert.NotNull(diag.Snippet);
    }

    [Fact]
    public async Task UnmatchedLeftParenthesis_ReportsDiagnostic_Code()
    {
        var rr = new RightRule.RightRule().CreateSession();
        var stmt = "(Test.numberoforders equals 10";
        var result = await rr.SyntaxCheckAsync(stmt);

        Assert.False(result.IsValid);
        var diag = result.Diagnostics.FirstOrDefault(d => d.Code == "PAR_UNMATCHED_LPAREN");
        Assert.NotNull(diag);
        Assert.Contains("Unmatched opening parenthesis", diag.Message, System.StringComparison.OrdinalIgnoreCase);
        Assert.True(diag.Position >= 0);
        Assert.Equal(1, diag.Length); // length of '(' token
        Assert.NotNull(diag.Snippet);
    }

    [Fact]
    public async Task UnexpectedCharacter_ReportsDiagnostic()
    {
        var rr = new RightRule.RightRule().CreateSession();
        var stmt = "Test.name equals #invalid";
        var result = await rr.SyntaxCheckAsync(stmt);

        Assert.False(result.IsValid);
        var diag = result.Diagnostics.FirstOrDefault();
        Assert.NotNull(diag);
        Assert.Contains("Unexpected '#invalid'", diag.Message, System.StringComparison.OrdinalIgnoreCase);
        Assert.True(diag.Position >= 0);
        Assert.True(diag.Length >= 0);
        Assert.NotNull(diag.Snippet);
    }

    [Fact]
    public void SyntaxError_Exception()
    {
        // Arrange
        var statement = "(1 = 1 and 2 = 2 and 3 = 3) and not 4 = 44 or not (5 = 5";

        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        // Register the data
        rightRule.DataService.RegisterData("TestDataset", _Data);
        var regRule = rightRule.RuleService.RegisterRule(rule);
        
        Assert.NotNull(regRule);
    }

    [Fact]
    public void Invalid_AND()
    {
        // Arrange
        var statement = "TestDataset.A = 1and TestDataset.B = 2";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.ERROR, ruleReg.Status);
    }

    [Fact]
    public void Invalid_OR()
    {
        // Arrange
        var statement = "TestDataset.A = 1or TestDataset.B = 2";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.ERROR, ruleReg.Status);
    }

    [Fact]
    public void Invalid_ANDOR()
    {
        // Arrange
        var statement = "TestDataset.A = 1 and TestDataset.B = 2or (100=100)";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.ERROR, ruleReg.Status);
    }

    [Fact]
    public void Valid_NOT_Space()
    {
        // Arrange
        var statement = "not 100=99";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, ruleReg.Status);
    }

    [Fact]
    public void Invalid_NOT_Space()
    {
        // Arrange
        var statement = "not100=99";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.ERROR, ruleReg.Status);
    }

    [Fact]
    public void Valid_NOT_Brackets()
    {
        // Arrange
        var statement = "not(100=99)";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, ruleReg.Status);
    }

    [Fact]
    public void Valid_NOT_Brackets_AND()
    {
        // Arrange
        var statement = "10=10 and not(100=99)";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, ruleReg.Status);
    }

    [Fact]
    public void Invalid_AND_MissingLeftOperand()
    {
        // Arrange
        var statement = "and 100=99";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.ERROR, ruleReg.Status);
    }

    [Fact]
    public void Invalid_AND_MissingRightOperand()
    {
        // Arrange
        var statement = "100=99 and";
        var rightRule = new RightRule.RightRule().CreateSession();

        // Rule
        DefinedRule rule = new()
        {
            Number = 1,
            Name = "Rule 1",
            Statement = statement,
            Context = "Context",
            Decision = "EQUALS",
        };

        var ruleReg = rightRule.RuleService.RegisterRule(rule);
        Assert.NotNull(ruleReg);
        Assert.Equal(RegistrationStatusEnum.ERROR, ruleReg.Status);
    }

    [Fact]
    public async Task Invalid_AND_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "TestDataset.A = 1and TestDataset.B = 2";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task Invalid_OR_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "TestDataset.A = 1or TestDataset.B = 2";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task Invalid_ANDOR_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "TestDataset.A = 1 and TestDataset.B = 2or (100=100)";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task Valid_NOT_Space_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "not 100=99";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Invalid_NOT_Space_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "not100=99";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task Valid_NOT_Brackets_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "not(100=99)";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Valid_NOT_Brackets_AND_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "10=10 and not(100=99)";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Invalid_AND_MissingLeftOperand_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "and 100=99";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }

    [Fact]
    public async Task Invalid_AND_MissingRightOperand_SyntaxChecker()
    {
        var rr = new RightRule.RightRule().CreateSession();

        var statement = "100=99 and";
        SyntaxCheckResult? result = await rr.SyntaxCheckAsync(statement);

        Assert.False(result.IsValid);
        Assert.Contains(result.Diagnostics, d => d.Severity == DiagnosticSeverityEnum.ERROR);
    }
}
