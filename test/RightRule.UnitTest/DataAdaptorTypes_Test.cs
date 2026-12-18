using RightRule.Models;
using RightRule.System.Common.DataAdaptor;

namespace RightRuleTests;

public class DataAdaptorTypes_Test
{
    [Fact]
    public void Adaptor_DictionaryStringObject()
    {
        var rr = new RightRule.RightRule().CreateSession();

        Dictionary<string, object> Data = new Dictionary<string, object>();
        Data.Add("Name", "John");
        Data.Add("Age", 30);

        var dataReg = rr.DataService.RegisterData("Data", Data);

        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count);
    }

    [Fact]
    public void Adaptor_ListTupleStringInt()
    {
        var rr = new RightRule.RightRule().CreateSession();

        List<(string, int)> Data = new List<(string, int)>();
        Data.Add(("Height", 1700));
        Data.Add(("Age", 30));

        var dataReg = rr.DataService.RegisterData("Data", Data);

        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count);
    }

    [Fact]
    public void Adaptor_ListTupleStringString()
    {
        var rr = new RightRule.RightRule().CreateSession();

        List<(string, string)> Data = new List<(string, string)>();
        Data.Add(("Height", "1700"));
        Data.Add(("Age", "30"));

        var dataReg = rr.DataService.RegisterData("Data", Data);

        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count);
    }

    [Fact]
    public void Adaptor_ListTupleStringObject()
    {
        var rr = new RightRule.RightRule().CreateSession();

        List<(string, object)> Data = new List<(string, object)>();
        Data.Add(("Name", "John"));
        Data.Add(("Age", 30));

        var dataReg = rr.DataService.RegisterData("Data", Data);

        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count);
    }

    // This test proves that registering individual Objects is difficult.
    // The system doesn't know the data item name, so it defaults to the datasetname
    // This means the first item registers, but subsequent items do not.
    // The combination of dataset name and data item name already exists
    [Fact]
    public void Adaptor_Object()
    {
        var rr = new RightRule.RightRule().CreateSession();

        object Data1 = "abc";
        object Data2 = 123;

        var dataReg1 = rr.DataService.RegisterData("Data", Data1);
        var dataReg2 = rr.DataService.RegisterData("Data", Data2);

        Assert.NotNull(dataReg1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg1.Status);

        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Single(ds.GetDataItems()); // This should be 2, but the second item was not registered because the data item name is the same as the dataset name
    }

    // This test proves that registering individual strings is difficult.
    // The system doesn't know the data item name, so it defaults to the datasetname
    // This means the first item registers, but subsequent items do not.
    // The combination of dataset name and data item name already exists
    [Fact]
    public void Adaptor_String()
    {
        var rr = new RightRule.RightRule().CreateSession();

        string Data1 = "abc";
        string Data2 = "123";

        var dataReg1 = rr.DataService.RegisterData("Data", Data1);
        var dataReg2 = rr.DataService.RegisterData("Data", Data2);

        Assert.NotNull(dataReg1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg1.Status);

        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Single(ds.GetDataItems()); // This should be 2, but the second item was not registered because the data item name is the same as the dataset name
    }

    [Fact]
    public void Adaptor_TupleStringInt()
    {
        var rr = new RightRule.RightRule().CreateSession();

        (string, int) Data1 = ("111", 1);
        (string, int) Data2 = ("222", 2);

        var dataReg1 = rr.DataService.RegisterData("Data", Data1);
        var dataReg2 = rr.DataService.RegisterData("Data", Data2);

        Assert.NotNull(dataReg1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg1.Status);

        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count());
    }

    [Fact]
    public void Adaptor_TupleStringObject()
    {
        var rr = new RightRule.RightRule().CreateSession();

        (string, object) Data1 = ("111", 1);
        (string, object) Data2 = ("222", 2);

        var dataReg1 = rr.DataService.RegisterData("Data", Data1);
        var dataReg2 = rr.DataService.RegisterData("Data", Data2);

        Assert.NotNull(dataReg1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg1.Status);

        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count());
    }

    [Fact]
    public void Adaptor_TupleStringString()
    {
        var rr = new RightRule.RightRule().CreateSession();

        (string, string) Data1 = ("111", "1");
        (string, string) Data2 = ("222", "2");

        var dataReg1 = rr.DataService.RegisterData("Data", Data1);
        var dataReg2 = rr.DataService.RegisterData("Data", Data2);

        Assert.NotNull(dataReg1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg1.Status);

        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count());
    }

    [Fact]
    public void NoAdaptor_DatasetDataItemObject()
    {
        var rr = new RightRule.RightRule().CreateSession();

        string Data1 = "111";
        string Data2 = "222";

        var dataReg1 = rr.DataService.RegisterData("Data", "Data1", Data1);
        var dataReg2 = rr.DataService.RegisterData("Data", "Data2", Data2);

        Assert.NotNull(dataReg1);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg1.Status);

        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(2, ds.GetDataItems().Count());
    }

    [Fact]
    public void Adaptor_AddNewDataItem()
    {
        var rr = new RightRule.RightRule().CreateSession();

        Dictionary<string, object> Data = new Dictionary<string, object>();
        Data.Add("Name", "John");
        Data.Add("Age", 30);

        var dataReg = rr.DataService.RegisterData("Data", Data);
        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var dataReg1 = rr.DataService.RegisterData("Data", "Data1", "Hello World");
        var dataReg2 = rr.DataService.RegisterData("Data", "Data2", 12345);

        var ds = Assert.Single(rr.DataService.RegisteredDatasets);
        Assert.NotNull(ds);
        Assert.Equal("Data", ds.DatasetName);
        Assert.Equal(4, ds.GetDataItems().Count);
    }
}