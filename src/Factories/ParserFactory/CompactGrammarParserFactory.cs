using RightRule.Factories.TokenizerFactory;
using RightRule.LanguageProcessor.Parser;
using RightRule.RuleServices.RuleModels.BaseModels;

namespace RightRule.Factories.ParserFactory;

internal sealed class CompactGrammarParserFactory : IParserFactory
{
    private readonly ITokenizerFactory _tokenizers;
    public CompactGrammarParserFactory(ITokenizerFactory tokenizers) => _tokenizers = tokenizers;
    public IParser BuildParser(RuleDefinition definition) => BuildParser(definition.Statement);
    public IParser BuildParser(string Statement) => new Parser(_tokenizers.BuildTokenizer(Statement, 0), Statement);
}
