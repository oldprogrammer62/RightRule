using RightRule.DataServices.Data;

namespace RightRule.DataServices.DataValidator;

internal sealed partial class DataValidatorService : IDataValidatorService
{
    public bool DatasetsValid(IDataService DataService, List<Dataset> Datasets)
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

    public bool DatasetsValid(IDataService DataService, List<string> DatasetNames)
    {
        if (DatasetNames == null)
        {
            return false;
        }
        if (DatasetNames.Count == 0)
        {
            return true;
        }

        bool valid = true;
        foreach (var dsName in DatasetNames)
        {
            if (!DatasetValid(DataService, dsName))
            {
                valid = false;
                break;
            }
        }
        return valid;
    }

    public bool DatasetValid(IDataService DataService, string DatasetName)
    {
        if (DatasetName == null)
        {
            return false;
        }

        var ds = GetRegisteredDataSet(DataService, DatasetName);
        if (ds == null)
        {
            return false;
        }
        return ValidateDataset(ds);
    }

    private bool ValidateDataset(Dataset Dataset)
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
}
