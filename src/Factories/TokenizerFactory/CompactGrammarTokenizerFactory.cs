using RightRule.DataServices;
using RightRule.DataServices.DataValidator;
using RightRule.LanguageProcessor.Tokenizer;
using RightRule.Models;
using RightRule.OperatorServices;

namespace RightRule.Factories.TokenizerFactory;

internal sealed class CompactGrammarTokenizerFactory : ITokenizerFactory
{
    private readonly IOperatorService _operators;
    private readonly IDataService _data;
    private readonly IDataValidatorService _validator;
    private readonly RightRuleOptions _options;

    public CompactGrammarTokenizerFactory(IOperatorService operators, IDataService data, IDataValidatorService validator, RightRuleOptions options)
    { _operators = operators; _data = data; _validator = validator; _options = options; }

    public ITokenizer BuildTokenizer(string statement, int pos) =>
        new CompactGrammarTokenizer(_operators, _data, _validator, statement, pos, _options.DataCheck);
}
