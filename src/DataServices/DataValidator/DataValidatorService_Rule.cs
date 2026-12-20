using Newtonsoft.Json.Linq;
using RightRule.LanguageProcessor.Parser;
using RightRule.RuleServices.RuleModels;
using System.Text.RegularExpressions;

namespace RightRule.DataServices.DataValidator;

internal sealed partial class DataValidatorService : IDataValidatorService
{
    public DataCheckResult IsDataValid(IDataService DataService, ParsedRule Rule)
    {
        if (Rule == null)
        {
            return new DataCheckResult(false, "Rule is null");
        }
        if (Rule.Node == null)
        {
            return new DataCheckResult(false, "Rule Node is null");
        }
        var nodeValidationResult = IsNodeValid(DataService, Rule.Node);
        var decisionDataValidationResult = IsDecisionDataValid(DataService, Rule.DecisionData);
        return MakeDataCheckResult(nodeValidationResult, decisionDataValidationResult);
    }

    private DataCheckResult MakeDataCheckResult(DataCheckResult nodeValidationResult, DataCheckResult decisionDataValidationResult)
    {
        var nodeValid = nodeValidationResult.IsValid;
        var ddValid = decisionDataValidationResult.IsValid;

        if (!nodeValid && ddValid)
        {
            return new DataCheckResult(false, $"{nodeValidationResult.Message}");
        }
        if (nodeValid && !ddValid)
        {
            return new DataCheckResult(false, $"{decisionDataValidationResult.Message}");
        }
        if (!nodeValid && !ddValid)
        {
            return new DataCheckResult(false, $"{nodeValidationResult.Message}; {decisionDataValidationResult.Message}");
        }
        return new DataCheckResult(true, string.Empty);
    }

    private DataCheckResult IsDecisionDataValid(IDataService DataService, object? DecisionData)
    {
        if (DecisionData == null)
        {
            return new DataCheckResult(true, string.Empty);
        }
        if (DecisionData is not string)
        {
            return new DataCheckResult(false, "DecisionData is not a string");
        }
        if (DecisionData is string && string.IsNullOrEmpty(DecisionData.ToString()))
        {
            return new DataCheckResult(true, string.Empty);
        }
 
        string decisionDataStr = DecisionData.ToString() ?? string.Empty;
        return IsDecisionDataValid(DataService, decisionDataStr);
    }

    private DataCheckResult IsDecisionDataValid(IDataService DataService, string DecisionData)
    {
        var DollarStrings = ExtractDollarPrefixedStrings(DecisionData);
        if (DollarStrings is null)
        {
            return new DataCheckResult(true, string.Empty);
        }
        if (DollarStrings.Count == 0)
        {
            return new DataCheckResult(true, string.Empty);
        }
        bool valid = true;
        string message = "Invalid DecisionData: ";
        foreach (var dollarString in DollarStrings)
        {
            var identifier = dollarString.StartsWith('$') ? dollarString[1..] : dollarString;
            var result = IsOperandValid(DataService, identifier);
            if (!result.IsValid)
            {
                valid = false;
                message += $"{identifier}; ";
            }
        }
        if (!valid)
        {
            return new DataCheckResult(false, message.TrimEnd(' ', ';'));
        }
        return new DataCheckResult(true, string.Empty);
    }

    private DataCheckResult IsNodeValid(IDataService DataService, Node Node)
    {
        if (Node is ConditionNode conditionNode)
        {
            // Validate the left and right operands
            var left = IsOperandValid(DataService, conditionNode.Left);
            if (!left.IsValid)
            {
                return new DataCheckResult(false, $"Invalid Operand: {conditionNode.Left.Raw}");
            }
            var right = IsOperandValid(DataService, conditionNode.Right);
            if (!right.IsValid)
            {
                return new DataCheckResult(false, $"Invalid Operand: {conditionNode.Right.Raw}");
            }
            return new DataCheckResult(true, string.Empty);
        }
        else if (Node is BinaryNode binaryNode)
        {
            // Validate the left and right nodes
            var left = IsNodeValid(DataService, binaryNode.Left);
            if (!left.IsValid)
            {
                return left;
            }
            var right = IsNodeValid(DataService, binaryNode.Right);
            if (!right.IsValid)
            {
                return right;
            }
            return new DataCheckResult(true, string.Empty);
        }
        else if (Node is NotNode notNode)
        {
            // Validate the inner node
            return IsNodeValid(DataService, notNode.Inner);
        }
        else
        {
            // Unknown node type
            return new DataCheckResult(false, "Unknown node type");
        }
    }

    private DataCheckResult IsOperandValid(IDataService DataService, Operand Operand)
    {
        if (Operand.Kind == OperandKindEnum.IDENTIFIER)
        {
            return IsDataItemValid(DataService, Operand);
        }
        if (Operand.Kind == OperandKindEnum.VARIABLE)
        {
            return IsDataItemValid(DataService, Operand);
        }
        // For other operand kinds (STRING, NUMBER, BOOLEAN), we assume they are valid
        return new DataCheckResult(true, string.Empty);
    }

    private DataCheckResult IsOperandValid(IDataService DataService, string dataIdentifier)
    {
        return IsDataItemValid(DataService, dataIdentifier);
    }

    private List<string> ExtractDollarPrefixedStrings(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return [];
        }

        const string pattern = @"\$[a-zA-Z0-9_]+(?:\.[a-zA-Z0-9_]+)?(?=\s|[^a-zA-Z]|$)";
        return Regex.Matches(input, pattern)
            .Select(match => match.Value)
            .ToList();
    }
}
