using RightRule.System.Common.Operator.Models;

namespace Eval_Person;

public class Eval_Person : Operator
{
    public override List<string> Aliases => ["eval_person"];

    public override bool IsUnary => true;

    protected override Task<OperatorResult> ExecuteUnaryAsync(object Right, object? OptionalData)
    {
        var person = MakePerson(Right);
        if (person == null)
        {
            return Task.FromResult(OperatorResult.FailureResult(this.Name, "Invalid person object."));
        }
        if (person.Age >= 18)
        {
            return Task.FromResult(OperatorResult.SuccessResult(this.Name, true));
        }
        return Task.FromResult(OperatorResult.SuccessResult(this.Name, false));
    }

    private Person? MakePerson(object? Right)
    {
        var person = new Person();
        try
        {
            person.FirstName = Right?.GetType().GetProperty("FirstName")?.GetValue(Right)?.ToString() ?? string.Empty;
            person.LastName = Right?.GetType().GetProperty("LastName")?.GetValue(Right)?.ToString() ?? string.Empty;
            person.Email = Right?.GetType().GetProperty("Email")?.GetValue(Right)?.ToString() ?? string.Empty;
            person.Age = Convert.ToInt32(Right?.GetType().GetProperty("Age")?.GetValue(Right) ?? 0);
        }
        catch
        {
            return null;
        }
        return person;
    }
}
