using RightRule.DataServices.DataValidator;
using RightRule.LanguageProcessor.SyntaxChecker;
using RightRule.RuleServices.RuleModels;

namespace RightRule.RightRuleSession;

public sealed partial class RightRuleSession : IRightRuleSession
{
    public DataCheckResult DataCheck(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            return new DataCheckResult(true, string.Empty);
        }
        return _rightRuleService.DataCheck(identifier);
    }

    public DataCheckResult DataCheck(ParsedRule rule)
    {
        if (rule == null)
        {
            return new DataCheckResult(true, string.Empty);
        }
        return _rightRuleService.DataCheck(rule);
    }
}
