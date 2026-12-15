using RightRule.System.Common.DataAdaptor;

namespace RightRule.DataAdaptors.DataAdaptors;

internal sealed class TupleStringObjectDataAdaptor : DataAdaptorBase<(string Name, object Value)>
{
    public override string AdaptorName { get; init; }

    public TupleStringObjectDataAdaptor()
    {
        AdaptorName = "(string(object) DataAdaptor";
        
    }
    public override AdaptorDataStructure Process(string DatasetName, (string Name, object Value) Data)
    {
        var result = new AdaptorDataStructure();
        result.DatasetName = DatasetName;
        result.Data.Add(Data.Name, Data.Value);
        return result;
    }
}
