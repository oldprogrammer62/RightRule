using RightRule.System.Common.DataAdaptor;

namespace RightRule.DataAdaptors.DataAdaptors;

internal sealed class ListTupleStringObjectDataAdaptor : DataAdaptorBase<List<(string Name, object Value)>>
{
    public override string AdaptorName { get; init; }

    public ListTupleStringObjectDataAdaptor()
    {
        AdaptorName = "List<(string(object)> DataAdaptor";
    }

    public override AdaptorDataStructure Process(string DatasetName, List<(string Name, object Value)> Data)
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
