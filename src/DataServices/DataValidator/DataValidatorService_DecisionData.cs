using RightRule.DataServices.Data;
using RightRule.LanguageProcessor.Parser;

namespace RightRule.DataServices.DataValidator;

internal sealed partial class DataValidatorService : IDataValidatorService
{
    public DataCheckResult IsDataValid(IDataService DataService, string DecisionData)
    {
        if (string.IsNullOrWhiteSpace(DecisionData))
        {
            return new DataCheckResult(false, "Decision data is null or empty");
        }

        return null;
    }
}
