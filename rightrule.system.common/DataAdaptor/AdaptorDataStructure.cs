namespace RightRule.System.Common.DataAdaptor;

public sealed class AdaptorDataStructure
{
    public string DatasetName { get; set; } = string.Empty;

    public Dictionary<string, object> Data { get; set; } = new();

    public AdaptorDataStructure()
        : this(string.Empty, new Dictionary<string, object>())
    {
    }

    public AdaptorDataStructure(string datasetName)
        : this(datasetName, new Dictionary<string, object>())
    {
    }

    public AdaptorDataStructure(string datasetName, Dictionary<string, object> data)
    {
        DatasetName = datasetName;
        Data = data;
    }
}
