namespace RightRule.System.Common.Operator.Models;

public abstract class Operator : IOperator, IDisposable
{
    private bool _disposed = false;

    public abstract List<string> Aliases { get; }

    public bool IsCustom { get; }

    public virtual bool IsUnary => false;

    public string Name => this.GetType().Name;

    protected Operator()
    {
        IsCustom = true;
    }

    internal Operator(bool isCustom)
    {
        IsCustom = isCustom;
    }

    public async Task<OperatorResult> ProcessAsync(object Left, object Right, object? OptionalData)
    {
        if (IsUnary)
            throw new InvalidOperationException($"Unary operator '{Name}' cannot be invoked with two operands.");

        try
        {
            return await ExecuteAsync(Left, Right, OptionalData).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error occured in {this.GetType().Name}: {ex.Message}");
        }
    }

    public async Task<OperatorResult> ProcessUnaryAsync(object Right, object? OptionalData)
    {
        if (!IsUnary)
            throw new InvalidOperationException($"Binary operator '{Name}' cannot be invoked with one operand.");

        try
        {
            return await ExecuteUnaryAsync(Right, OptionalData).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error occured in {this.GetType().Name}: {ex.Message}");
        }
    }

    protected virtual Task<OperatorResult> ExecuteAsync(object Left, object Right, object? OptionalData) =>
        throw new NotSupportedException($"Operator '{Name}' does not implement binary execution.");

    protected virtual Task<OperatorResult> ExecuteUnaryAsync(object Right, object? OptionalData) =>
        throw new NotSupportedException($"Operator '{Name}' does not implement unary execution.");

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool Disposing)
    {
        if (_disposed) return;

        // To Do Clean up unmanaged resources

        _disposed = true;
    }
}
