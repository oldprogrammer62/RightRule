using RightRule.DataServices.Data;

namespace RightRule.DataServices.DataValidator;

internal sealed partial class DataValidatorService : IDataValidatorService
{
    private static Dataset? GetRegisteredDataSet(IDataService DataService, string DatasetName)
    {
        if (string.IsNullOrWhiteSpace(DatasetName))
        {
            return default;
        }
        return DataService.GetRegisteredData(DatasetName);
    }

    private static List<string>? GetDataItemNames(IDataService DataService, Dataset dataset)
    {
        return DataService.GetDataItemNames(dataset);
    }
}
