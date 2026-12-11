# RightRule technical user manual

RightRule is a .NET 10 library for evaluating Boolean rule statements against named data. Use a session as the unit of state: rules, data, adaptors, and operators registered in one session are available to evaluations in that session.

## Create and use a session

For a standalone application, create an instance and dispose the returned session:

```csharp
using RightRule.Models;
using RightRule.RightRuleSession;

var options = new RightRuleOptions
{
    LoadDefaultOperators = true,
    LoadCustomOperators = false
};
using IRightRuleSession session = new RightRule.RightRule(options).CreateSession();
```

For a Microsoft DI application, call `services.AddRightRule(...)` and resolve `IRightRuleSession` from a scope. Dispose the scope to release its scoped services. See [getting-started.md](getting-started.md) for complete examples and [sessions.md](sessions.md) for lifetime details.

## Register data

Call `session.DataService.RegisterData(datasetName, data)` and check its `DataRegistrationResult`. The active adaptor converts the input to a dataset of named items. Built-in adaptors support dictionaries, strings, tuples, lists of `(string, int)` tuples, and an `object` fallback. A dictionary entry such as `age` registered in dataset `Customer` is referenced as `Customer.age`. Register a custom `IDataAdaptor<TInput>` when application types need a custom shape.

Data can also be loaded from serialized JSON with `LoadData`; inspect its returned results. Data item lookups, dataset enumeration, deregistration, and serialization are available from `IDataService`.

## Define and register rules

A rule has a number, name, context, statement, and decision; optional `DecisionData` and `OptionalData` may also be supplied. `Context` binds a rule set to an application decision point. Use `BuildRule()` for the staged fluent builder or construct a `DefinedRule`, then call `RegisterRule` or `RegisterRules`. Check each `RuleRegistrationResult`.

```csharp
var rule = session.RuleService.BuildRule()
    .Number(10)
    .Name("Adult customer")
    .Context("Eligibility")
    .Statement("Customer.age>=18")
    .Decision("ELIGIBLE")
    .DecisionData(new { Queue = "standard" })
    .Build();

var registration = session.RuleService.RegisterRule(rule);
```

Lower numbers are considered first by `FIRST`. `BuildDefaultRule()` and `RegisterDefaultRule()` configure a fallback for a context. Register defaults for every evaluation path that needs a fallback.

## Rule statements

Statements combine comparisons with lowercase `and`, `or`, and `not`, and parentheses. `and` binds more tightly than `or`. The standard registration supports compact symbolic operators adjacent to operands (`Customer.age>=18`); registered text aliases such as `equals` require spaces on each side. Only registered aliases can be used. See `LanguageProcessor/grammar.txt` and [Technical-Rule-Language-and-Definitions.md](Technical-Rule-Language-and-Definitions.md) for details.

Use `session.SyntaxCheck` or `SyntaxCheckAsync` to check statement grammar. Use `session.DataCheck(parsedRule)` to check whether a parsed rule's data references are available; a null rule is treated as a successful check. These checks are separate: a syntax-valid statement can still refer to missing data or incompatible values.

## Apply rules and handle results

`ApplyRule`/`ApplyRuleAsync` return one first-match result. `ApplyRules`/`ApplyRulesAsync` return a list and accept `EvaluationTypeEnum.FIRST`, `ANY`, or `ALL`; omitting the mode selects `FIRST`. Async variants are preferred in asynchronous code. Results expose a status, Boolean result, rule identity, decision, decision data, statement, and message. Branch on status before acting on a decision. `DecisionData` strings can include `$Dataset.Item` references that are interpolated from registered data.

## Operators and adaptors

Use `OperatorService` to inspect aliases, register or unload operator instances, or reload built-in/custom operators. Custom operators derive from the RightRule `Operator` type and implement its asynchronous execution method. `OptionalData` is passed to the operator for rule-specific configuration.

Use `DataAdaptorService.RegisterDataAdaptor` for a custom `IDataAdaptor`; `ProcessIncomingData` runs adaptation without storing the result. The built-in adaptor base implementations override `AdaptorName` and `Process` to describe the adaptor and map input into `AdaptorDataStructure`. The dictionary adaptor uses the supplied dataset except where its implementation takes an `Id` value as the output dataset name; string/object adaptors wrap an input as one named value, while tuple adaptors map their named values. A custom adaptor can override these two members to define its own conversion. Check registration results and avoid sharing disposable operator instances across sessions.

For the full service method list, including implementation helpers and option behavior, see [service-reference.md](service-reference.md). `RightRule` and `RightRuleSession` are sealed and have no overridable members; adaptor and operator extension points are the supported customization mechanisms.
