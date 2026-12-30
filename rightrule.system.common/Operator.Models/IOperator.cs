namespace RightRule.System.Common.Operator.Models
{
    public interface IOperator
    {
        List<string> Aliases { get; }
        bool IsCustom { get; }
        string Name { get; }
        bool IsUnary { get; }

        void Dispose();
        Task<OperatorResult> ProcessAsync(object Left, object Right, object? OptionalData);
        Task<OperatorResult> ProcessUnaryAsync(object Right, object? OptionalData);
    }
}