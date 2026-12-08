using RightRule.DataServices.Data;
using RightRule.LanguageProcessor.Parser;
using RightRule.RuleServices.RuleModels;

namespace RightRule.DataServices.DataValidator;

internal sealed class DataValidatorService : IDataValidatorService
{
    public bool ValidateDatasets(List<Dataset> Datasets)
    {
        if (Datasets == null)
        {
            return false;
        }
        if (Datasets.Count == 0)
        {
            return true;
        }

        bool valid = true;
        foreach (var ds in Datasets)
        {
            if (!ValidateDataset(ds))
            {
                valid = false;
                break;
            }
        }
        return valid;
    }

    public bool ValidateDataset(Dataset Dataset)
    {
        if (Dataset == null)
        {
            return false;
        }

        foreach (var dataItem in Dataset.DataItems)
        {
            if (dataItem == null)
            {
                return false;
            }
            if (dataItem.Key == null)
            {
                return false;
            }
            if (dataItem.Value == null)
            {
                return false;
            }
        }
        return true;
    }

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
        return IsNodeValid(DataService, Rule.Node);
    }

    private DataCheckResult IsNodeValid(IDataService DataService, Node Node)
    {
        if (Node is ConditionNode conditionNode)
        {
            // Validate the left and right operands
            var left = IsOperandValid(DataService, conditionNode.Left);
            if (!left)
            {
                return new DataCheckResult(false, $"Invalid Operand: {conditionNode.Left.Raw}");
            }
            var right = IsOperandValid(DataService, conditionNode.Right);
            if (!right)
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

    private bool IsOperandValid(IDataService DataService, Operand Operand)
    {
        if (Operand.Kind == OperandKindEnum.IDENTIFIER)
        {
            return IsDataValid(DataService, Operand.Raw);
        }
        if (Operand.Kind == OperandKindEnum.VARIABLE)
        {
            return IsDataValid(DataService, Operand.Raw);
        }
        // For other operand kinds (STRING, NUMBER, BOOLEAN), we assume they are valid
        return true;
    }

    public bool IsDataValid(IDataService DataService, string DataIdentifier)
    {
        if (DataIdentifier.Contains('.')) // dotted
        {
            if (DataDotted(DataService, DataIdentifier))
            {
                return true;
            }
            return false;
        }
        if (DataNotDotted(DataService, DataIdentifier))
        {
            return true;
        }
        return false;
    }

    private bool DataNotDotted(IDataService DataService, string DataIdentifier)
    {
        var ds = GetDataSet(DataService, DataIdentifier);
        if (ds == null)
        {
            return false;
        }
        var dataItemNames = DataService.GetDataItemNames(ds);
        if (dataItemNames is null)
        {
            return false;
        }
        return (dataItemNames.Contains(DataIdentifier));
    }

    private bool DataDotted(IDataService DataService, string DataIdentifier)
    {
        var parts = DataIdentifier.Split('.');
        if (parts != null && parts.Length == 2)
        {
            return ValidDataItem(DataService, parts[0], parts[1]);
        }
        return false;
    }

    private bool ValidDataItem(IDataService DataService, string DatasetName, string DataItemName)
    {
        var ds = DataService.GetRegisteredData(DatasetName);
        if (ds == null)
        {
            return false;
        }
        var dataItemNames = DataService.GetDataItemNames(ds);
        if (dataItemNames is null)
        {
            return false;
        }
        return dataItemNames.Contains(DataItemName);
    }

    private static Dataset? GetDataSet(IDataService DataService, string DatasetName)
    {
        if (string.IsNullOrWhiteSpace(DatasetName))
        {
            return default;
        }
        return DataService.GetRegisteredData(DatasetName);
    }
}
