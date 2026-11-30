namespace RightRule.DataServices.Data;

public sealed class Dataset
{
    public string DatasetName { get; init; }

    public List<DataItem> DataItems { get; init; }

    public Dataset() : this("DefaultDatasetName")
    {
    }

    public Dataset(string DatasetName)
    {
        this.DatasetName = DatasetName;
        this.DataItems = [];
    }

    public Dataset(string DatasetName, string DataItemName, object DataItemValue)
        : this(DatasetName)
    {
        AddDataItem(DataItemName, DataItemValue);
    }

    public Dataset(string DatasetName, Dictionary<string, object> DataItems)
        : this(DatasetName)
    {
        AddDataItems(DataItems);
    }

    public List<string> GetDataItemNames()
    {
        return this.DataItems.Select(x => x.Key).ToList();
    }

    public bool AddDataItems(Dictionary<string, object> DataItems)
    {
        foreach (var item in DataItems)
        {
            if (!AddDataItem(item.Key, item.Value))
                return false;
        }
        return true;
    }

    public bool AddDataItems(List<ValueTuple<string, object>> DataItems)
    {
        foreach (var item in DataItems)
        {
            if (!AddDataItem(item.Item1, item.Item2))
                return false;
        }
        return true;
    }

    public bool AddDataItem(string DataItemName, object DataItemValue)
    {
        if (GetDataItem(DataItemName) == null)
        {
            return AddData(DataItemName, DataItemValue);
        }
        return false;
    }

    private bool AddData(string DataItemName, object DataItemValue)
    {
        try
        {
            this.DataItems.Add(new DataItem(DataItemName, DataItemValue));
            return true;
        }
        catch
        {
            return false;
        }
    }

    public object? GetDataValue(string DataItemName)
    {
        var dataItem = GetDataItem(DataItemName);
        return dataItem?.Value;
    }

    public DataItem? GetDataItem(string DataItemName)
    {
        return this.DataItems.FirstOrDefault(x => x.Key.Equals(DataItemName, StringComparison.OrdinalIgnoreCase));
    }

    public List<DataItem> GetDataItems()
    {
        return this.DataItems;
    }
}
