using RightRule.DataServices;
using RightRule.DataServices.DataValidator;
using RightRule.OperatorServices;
using System.Text;

namespace RightRule.LanguageProcessor.Tokenizer;

/// <summary>Tokenizes compact expressions by separating symbolic operators outside literals.</summary>
internal sealed class CompactGrammarTokenizer : ITokenizer
{
    private readonly ITokenizer _inner;

    public CompactGrammarTokenizer(IOperatorService operators, IDataService data, IDataValidatorService validator,
        string statement, int position, bool dataCheck)
    {
        _inner = new Tokenizer(operators, data, validator, SeparateOperators(statement, operators), position, dataCheck);
    }

    public Token NextToken() => _inner.NextToken();

    internal static string SeparateOperators(string statement, IOperatorService operators)
    {
        var names = operators.OperatorAliases.Keys
            .Where(IsSymbolicOperator)
            .OrderByDescending(x => x.Length).ToArray();
        var output = new StringBuilder();
        char quote = '\0';
        for (var i = 0; i < statement.Length;)
        {
            var c = statement[i];
            if (quote != '\0')
            {
                output.Append(c);
                if (c == '\\' && i + 1 < statement.Length) output.Append(statement[++i]);
                else if (c == quote) quote = '\0';
                i++;
                continue;
            }
            if (c is '\'' or '"') { quote = c; output.Append(c); i++; continue; }
            var match = names.FirstOrDefault(n => i + n.Length <= statement.Length &&
                string.Compare(statement, i, n, 0, n.Length, StringComparison.Ordinal) == 0);
            if (match != null)
            {
                if (output.Length > 0 && !char.IsWhiteSpace(output[^1])) output.Append(' ');
                output.Append(match);
                i += match.Length;
                if (i < statement.Length && !char.IsWhiteSpace(statement[i])) output.Append(' ');
                continue;
            }
            output.Append(c);
            i++;
        }
        return output.ToString();
    }

    private static bool IsSymbolicOperator(string alias) =>
        !string.IsNullOrEmpty(alias) && alias.Any(c => !char.IsLetterOrDigit(c) && c != '_');
}
