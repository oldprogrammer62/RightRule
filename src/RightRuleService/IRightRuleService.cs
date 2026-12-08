using RightRule.DataServices.DataValidator;
using RightRule.LanguageProcessor.SyntaxChecker;
using RightRule.RuleServices.RuleModels;

namespace RightRule.RightRuleService;

internal interface IRightRuleService
{
    DataCheckResult DataCheck(ParsedRule rule);
    Task<SyntaxCheckResult> SyntaxCheckAsync(string Statement);
}
