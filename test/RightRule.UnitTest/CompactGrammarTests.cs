using RightRule.LanguageProcessor.Tokenizer;
using RightRule.OperatorServices;
using System.Reflection;

namespace RightRuleTests;

public sealed class CompactGrammarTests
{
    [Theory]
    [InlineData("Customer.Age>=18", "Customer.Age >= 18")]
    [InlineData("A=BandC=D", "A = BandC = D")]
    [InlineData("Name='GreaterThan'", "Name = 'GreaterThan'")]
    [InlineData("a>=b", "a >= b")]
    public void SeparateOperatorsSupportsAdjacentSymbolicOperators(string statement, string expected)
    {
        var names = new[] { "GreaterThan", "equals", "in", ">", ">=", "=" };
        var actual = CompactGrammarTokenizer.SeparateOperators(statement,
            OperatorAliasesStub.Create(names));

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void SeparateOperatorsLeavesTextualAliasesAndIdentifiersAlone()
    {
        var actual = CompactGrammarTokenizer.SeparateOperators("Test.intvalue equals 100",
            OperatorAliasesStub.Create(["in", "equals"]));

        Assert.Equal("Test.intvalue equals 100", actual);
    }

    private class OperatorAliasesStub : DispatchProxy
    {
        public static IOperatorService Create(string[] names)
        {
            var proxy = Create<IOperatorService, OperatorAliasesStub>();
            ((OperatorAliasesStub)(object)proxy).Names = names;
            return proxy;
        }

        private string[] Names { get; set; } = [];
        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            targetMethod?.Name == "get_OperatorAliases"
                ? Names.ToDictionary(n => n, _ => (RightRule.System.Common.Operator.Models.Operator)null!)
                : throw new NotSupportedException();
    }
}
