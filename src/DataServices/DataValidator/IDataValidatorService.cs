using RightRule.DataServices.Data;
using RightRule.LanguageProcessor.Parser;
using RightRule.RuleServices.RuleModels;

namespace RightRule.DataServices.DataValidator;

internal interface IDataValidatorService
{
    bool DatasetsValid(IDataService DataService, List<Dataset> Datasets);
    bool DatasetsValid(IDataService DataService, List<string> DatasetNames);
    bool DatasetValid(IDataService DataService, string DatasetName);

    DataCheckResult IsDataValid(IDataService DataService, ParsedRule Rule);

    DataCheckResult IsDataItemValid(IDataService DataService, Operand DataIdentifier);
    DataCheckResult IsDataItemValid(IDataService DataService, string DataItemName);
}
