namespace RightRule.DataServices.DataValidator;

public sealed class DataCheckResult
{
    public bool IsValid { get; }
    public string Message { get; }

    public DataCheckResult(bool isValid, string message)
    {
        IsValid = isValid;
        Message = message;
    }
}
