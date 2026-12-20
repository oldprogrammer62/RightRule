using Microsoft.Extensions.Logging;
using RightRule.DataAdaptors;
using RightRule.DataServices;
using RightRule.DataServices.DataValidator;
using RightRule.LanguageProcessor.SyntaxChecker;
using RightRule.Models;
using RightRule.OperatorServices;
using RightRule.RuleServices;
using RightRule.RuleServices.RuleModels;

namespace RightRule.RightRuleSession;

public interface IRightRuleSession : IDisposable, IAsyncDisposable
{
    IRuleService RuleService { get; }
    IDataService DataService { get; }
    IDataAdaptorService DataAdaptorService { get; }
    IOperatorService? OperatorService { get; }
    RightRuleOptions RightRuleOptions { get; }
    IServiceProvider ServiceProvider { get; }
    ILogger<RightRuleSession> Logger { get; }

    SyntaxCheckResult SyntaxCheck(string Statement);
    Task<SyntaxCheckResult> SyntaxCheckAsync(string Statement);

    DataCheckResult DataCheck(ParsedRule rule);
    DataCheckResult DataCheck(string identifier);
}
