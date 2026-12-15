using RightRule.System.Common.DataAdaptor;

namespace RightRule.DataAdaptors.DataAdaptors;

internal sealed class ListTupleStringStringDataAdaptor : DataAdaptorBase<List<(string Name, string Value)>>
{
    public override string AdaptorName { get; init; }

    public ListTupleStringStringDataAdaptor()
    {
        AdaptorName = "List<(string,string)> DataAdaptor";
    }

    public override AdaptorDataStructure Process(string DatasetName, List<(string Name, string Value)> Data)
    {
        var result = new AdaptorDataStructure();
        result.DatasetName = DatasetName;
        foreach (var (Name, Value) in Data)
        {
            result.Data.Add(Name, Value);
        }
        return result;
    }
}
