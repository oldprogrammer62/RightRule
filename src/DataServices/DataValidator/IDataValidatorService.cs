using RightRule.DataServices.Data;
using RightRule.RuleServices.RuleModels;

namespace RightRule.DataServices.DataValidator;

internal interface IDataValidatorService
{
    DataCheckResult IsDataValid(IDataService DataService, ParsedRule Rule);
    bool IsDataValid(IDataService DataService, string DataIdentifier);
    bool ValidateDatasets(List<Dataset> Datasets);
}
