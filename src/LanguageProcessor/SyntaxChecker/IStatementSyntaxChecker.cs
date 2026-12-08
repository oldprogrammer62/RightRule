namespace RightRule.LanguageProcessor.SyntaxChecker
{
    internal interface IStatementSyntaxChecker
    {
        Task<SyntaxCheckResult> CheckAsync(string Statement);
    }
}