namespace RightRule.LanguageProcessor.SyntaxChecker;

public sealed class SyntaxCheckResult
{
    public IReadOnlyList<Diagnostic> Diagnostics { get; }

    public SyntaxCheckResult(IEnumerable<Diagnostic>? diagnostics = null)
    {
        Diagnostics = diagnostics?.ToList().AsReadOnly() ?? new List<Diagnostic>().AsReadOnly();
    }

    public bool IsValid => !Diagnostics.Any(d => d.Severity == DiagnosticSeverityEnum.ERROR);

    public static SyntaxCheckResult SuccessResult() => new SyntaxCheckResult(null);
    public static SyntaxCheckResult FailureResult()
    {
        return new SyntaxCheckResult(new List<Diagnostic>
        {
            new Diagnostic("Syntax error", DiagnosticSeverityEnum.ERROR)
        });
    }
}