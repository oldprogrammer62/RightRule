using RightRule.DataServices.Data;
using RightRule.LanguageProcessor.Parser;

namespace RightRule.DataServices.DataValidator;

internal sealed partial class DataValidatorService : IDataValidatorService
{
    public DataCheckResult IsDataItemValid(IDataService DataService, Operand DataIdentifier)
    {
        return IsDataItemValid(DataService, DataIdentifier.Raw);
    }

    public DataCheckResult IsDataItemValid(IDataService DataService, string DataIdentifier)
    {
        if (DataIdentifier.Contains('.')) // dotted
        {
            if (ValidateDottedData(DataService, DataIdentifier))
            {
                return new DataCheckResult(true, string.Empty);
            }
            return new DataCheckResult(false, $"Invalid Operand: {DataIdentifier}");
        }
        if (ValidateNotDottedData(DataService, DataIdentifier))
        {
            return new DataCheckResult(true, string.Empty);
        }
        return new DataCheckResult(false, $"Invalid Operand: {DataIdentifier}");
    }

    private bool ValidateNotDottedData(IDataService DataService, string DataIdentifier)
    {
        return ValidateDataItem(DataService, DataIdentifier, DataIdentifier);
    }

    private bool ValidateDottedData(IDataService DataService, string DataIdentifier)
    {
        var parts = DataIdentifier.Split('.');
        if (parts != null && parts.Length == 2)
        {
            return ValidateDataItem(DataService, parts[0], parts[1]);
        }
        return false;
    }

    private bool ValidateDataItem(IDataService DataService, string DatasetName, string DataItemName)
    {
        var ds = GetRegisteredDataSet(DataService, DatasetName);
        if (ds == null)
        {
            return false;
        }
        var dataItemNames = GetDataItemNames(DataService, ds);
        if (dataItemNames is null)
        {
            return false;
        }
        return DataItemExists(ds, DataItemName);
    }

    private static bool DataItemExists(Dataset dataset, string dataItemName)
    {
        if (dataset == null)
        {
            return false;
        }
        if (string.IsNullOrWhiteSpace(dataItemName))
        {
            return false;
        }
        return dataset.DataItems.Any(di => di.Key == dataItemName);
    }
}
