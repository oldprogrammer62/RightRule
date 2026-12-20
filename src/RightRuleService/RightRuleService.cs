using RightRule.DataServices;
using RightRule.DataServices.DataValidator;
using RightRule.LanguageProcessor.SyntaxChecker;
using RightRule.RuleServices.RuleModels;

namespace RightRule.RightRuleService;

internal sealed partial class RightRuleService : IRightRuleService, IDisposable
{
    private bool Disposed { get; set; } = false;

    private readonly IDataService _dataService;
    private readonly IStatementSyntaxChecker _statementSyntaxChecker;
    private readonly IDataValidatorService _dataValidatorService;

    public RightRuleService(IDataService dataService, IStatementSyntaxChecker statementSyntaxChecker, IDataValidatorService dataValidatorService)
    {
        _dataService = dataService;
        _statementSyntaxChecker = statementSyntaxChecker;
        _dataValidatorService = dataValidatorService;
    }

    public Task<SyntaxCheckResult> SyntaxCheckAsync(string Statement)
    {
        return _statementSyntaxChecker.CheckAsync(Statement);
    }

    public DataCheckResult DataCheck(ParsedRule rule)
    {
        if (rule == null)
        {
            return new DataCheckResult(true, string.Empty);
        }
        return _dataValidatorService.IsDataValid(_dataService, rule);
    }

    public DataCheckResult DataCheck(string identifier)
    {
        if (string.IsNullOrWhiteSpace(identifier))
        {
            return new DataCheckResult(true, string.Empty);
        }
        return _dataValidatorService.IsDataItemValid(_dataService, identifier);
    }

    public void Dispose()
    {
        if (Disposed) return;

        if (_statementSyntaxChecker is IDisposable disposableSyntaxCheckerService)
        {
            disposableSyntaxCheckerService.Dispose();
        }
        Disposed = true;
    }
}
