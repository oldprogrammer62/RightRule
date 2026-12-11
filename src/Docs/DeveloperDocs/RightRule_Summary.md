# RightRule summary

RightRule is a .NET 10 library for evaluating business rules against registered data. Rules are grouped by a `Context`; applying a context returns a decision and optional decision data for the calling application.

## Typical use

1. Create a `RightRule` instance or register RightRule with Microsoft dependency injection.
2. Resolve or create an `IRightRuleSession`.
3. Register input data and rules in that session.
4. Apply rules for a context and handle the returned status and decision.
5. Dispose the session or its DI scope.

```csharp
using IRightRuleSession session = new RightRule.RightRule().CreateSession();
session.DataService.RegisterData("Customer", new Dictionary<string, object>
{
    ["age"] = 25
});

var rule = session.RuleService.BuildRule()
    .Number(1)
    .Name("Adult")
    .Context("Eligibility")
    .Statement("Customer.age>=18")
    .Decision("ELIGIBLE")
    .Build();

session.RuleService.RegisterRule(rule);
var result = await session.RuleService.ApplyRuleAsync("Eligibility");
```

The standard service registration supports compact symbolic comparisons such as `>=`; word operators require spaces. See [getting started](getting-started.md) and the [technical user manual](RIGHTRULE_TECHNICAL_USER_MANUAL.md) for setup, results, and configuration.

## Important concepts

- **Session:** Owns the rule, data, adaptor, and operator service state. Do not expect registrations to be shared across sessions.
- **Context:** Names the decision point and filters which rules are applied. Register and apply using the same context.
- **Rule order:** Lower-numbered rules are considered first in `FIRST` mode.
- **Decision and decision data:** These form the application-facing outcome contract. The caller should handle applicable, default, and error results explicitly.
- **Default rule:** Supplies a context fallback when `FIRST` finds no match and when `ALL` cannot satisfy its combined condition.
- **Adaptors:** Convert application input into named dataset items addressable as `Dataset.Item`.

## Evaluation modes

`FIRST` selects the first true rule, or the context default. `ANY` returns each evaluated rule outcome, including false results. `ALL` returns the successful group only when every rule is true; otherwise the context default is returned. Evaluation methods return `RightRuleResult<IProcessedRule>` values; inspect `Status` before using decision fields.
