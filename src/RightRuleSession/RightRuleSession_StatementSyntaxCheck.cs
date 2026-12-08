using RightRule.LanguageProcessor.SyntaxChecker;

namespace RightRule.RightRuleSession;

public sealed partial class RightRuleSession : IRightRuleSession
{
    /// <summary>
    /// Syntax check a Rule Statement to ensure it is valid and can be parsed.
    /// </summary>
    /// <param name="Statement">The rule statement to check.</param>
    /// <returns>The result of the syntax check.</returns>
    /// <exception cref="ArgumentException"></exception>
    public SyntaxCheckResult SyntaxCheck(string Statement)
    {
        if (string.IsNullOrWhiteSpace(Statement))
        {
            return SyntaxCheckResult.FailureResult();
        }
        return SyntaxCheckAsync(Statement).GetAwaiter().GetResult();
    }

    /// <summary>
    /// Syntax check a Rule Statement to ensure it is valid and can be parsed.
    /// </summary>
    /// <param name="Statement">The rule statement to check.</param>
    /// <returns>The result of the syntax check.</returns>
    /// <exception cref="ArgumentException"></exception>
    public async Task<SyntaxCheckResult> SyntaxCheckAsync(string Statement)
    {
        if (string.IsNullOrWhiteSpace(Statement))
        {
            return SyntaxCheckResult.FailureResult();
        }
        return await _rightRuleService.SyntaxCheckAsync(Statement).ConfigureAwait(false);
    }
}
