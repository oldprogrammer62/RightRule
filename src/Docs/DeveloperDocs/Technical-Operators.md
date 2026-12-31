# Operators

Operators compare the left and right operands of a rule condition. A statement selects an operator by an alias, such as `equals`, `=`, or a custom word alias. The active aliases are available from `session.OperatorService.GetRegisteredAliases()`; operator names and aliases are resolved case-insensitively. Operators may also receive the rule's `OptionalData` as operator-specific configuration.

The standard service registration uses compact grammar for symbolic aliases. A registered symbol can touch either operand (`Customer.age>=18` or `Customer.status="active"`); text aliases still require spaces (`Customer.status equals "active"`). The compact tokenizer chooses the longest registered symbolic alias at each position outside quoted strings, then passes the separated statement to the regular tokenizer. This lets longer aliases such as `>=` take precedence over shorter prefixes when both are registered. It does not make unregistered symbols valid. Check the active alias map when documenting or composing statements.

### Unary Operators

A unary operator takes one operand, and that operand must resolve to an object with the properties the operator expects.  
The registration of the data item required for a Unary Operator can be either:
- An object referenced by a data item name  
Or  
- An object literal in JSON format.  

The unary operator can then access the properties of that object at runtime.

## JSON Data for Unary Operators
```json
{"FirstName":"Ada","LastName":"Lovelace","Email":"ada@example.com","Age":36}
```

Register it under a data item name such as `person`, then use that operand in a rule statement such as `eval_person person`. RightRule Developer creates a runtime CLR object with public properties for the JSON fields; nested JSON objects also become runtime objects, and arrays become arrays. The optional `$type` field supplies a readable runtime type name and is not exposed as an object property. For example, `"$type":"Person"` creates a type named `Person` with the other JSON fields as properties. This supports operators that inspect properties dynamically, as the shipped `eval_person` operator does. If an operator requires a particular compiled CLR class or interface, a runtime-generated shape with matching properties is not enough; that operator needs a dedicated typed adapter.

## Built-in operators

RightRule ships with `Contains`, `DoesNotContain`, `Equals`, `GreaterThanOrEquals`, `In`, `LessThan`, and `NotEquals`. Use aliases reported by the current operator service as the supported statement spellings. Input types and comparison semantics depend on each operator; make sure registered values and literal values are compatible.

## Implement a custom operator

Implement the operator contract (commonly by deriving from `Operator`), provide one or more aliases, and implement its asynchronous execution method. Validate operand types and optional configuration, and return an `OperatorResult` that identifies the operator and whether evaluation succeeded.

```csharp
public sealed class IsSmallerThan : Operator
{
    public override List<string> Aliases => ["IsSmallerThan"];

    protected override Task<OperatorResult> ExecuteAsync(
        object left, object right, object? optionalData)
    {
        if (left is not int leftValue || right is not int rightValue)
            return Task.FromResult(OperatorResult.FailureResult(
                "IsSmallerThan", "Both values must be integers"));

        return Task.FromResult(leftValue < rightValue
            ? OperatorResult.SuccessResult("IsSmallerThan", true)
            : OperatorResult.FailureResult(
                "IsSmallerThan", "Left is not smaller than Right"));
    }
}
```

Register an instance with `session.OperatorService.RegisterOperator` and check the returned `OperatorRegistrationResult`. Operator names and aliases must not conflict with already registered operators. A runtime registration belongs to that session.

## Load custom operators from an assembly

Startup loading is controlled by `LoadDefaultOperators`, `LoadCustomOperators`, and `CustomOperatorLibraryPath` in `RightRuleOptions`. Custom operator configuration is stored in `customoperatorconfig.json`, which identifies assemblies to load. Set the options before creating the RightRule instance/session so its startup loader can read them. `RegisterAllOperators(options)` can replace the active operator set; inspect the result. Operator instances registered with a session are disposed when that session is disposed, so avoid sharing disposable instances across sessions.
