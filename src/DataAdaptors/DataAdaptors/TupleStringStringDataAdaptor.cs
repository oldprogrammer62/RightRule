using RightRule.System.Common.DataAdaptor;

namespace RightRule.DataAdaptors.DataAdaptors;

internal sealed class TupleStringStringDataAdaptor : DataAdaptorBase<(string Name, string Value)>
{
    public override string AdaptorName { get; init; }

    public TupleStringStringDataAdaptor()
    {
        AdaptorName = "(string,string) DataAdaptor";
        
    }
    public override AdaptorDataStructure Process(string DatasetName, (string Name, string Value) Data)
    {
        var result = new AdaptorDataStructure();
        result.DatasetName = DatasetName;
        result.Data.Add(Data.Name, Data.Value);
        return result;
    }
}
