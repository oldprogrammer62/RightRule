using Microsoft.Extensions.Logging.Testing;
using RightRule.DataAdaptors;
using RightRule.DataAdaptors.DataAdaptorLibrary;
using RightRule.DataServices;
using RightRule.DataServices.DataLoader;
using RightRule.DataServices.DataSerializer;
using RightRule.DataServices.DataValidator;
using RightRule.Factories.DataLoaderFactory;
using System.Reflection;

namespace RightRuleTests;

public class DataServiceTests
{
    private static DataService CreateDataService()
    {
        IDataService? service = null;
        var proxy = DispatchProxy.Create<IDataService, ForwardingDataServiceProxy>();

        ((ForwardingDataServiceProxy)(object)proxy).Target = () => service!;

        service = new DataService(
            new DataValidatorService(),
            new DataSerializerService(),
            new DataLoaderService(new DataLoaderFactory(new FakeLogger<DataLoaderFactory>())),
            new DataAdaptorService(new DataAdaptorLibraryManager(new FakeLogger<DataAdaptorLibraryManager>())),
            new FakeLogger<DataService>());

        return (DataService)service;
    }

    [Fact]
    public void AddData_OverloadsAddItemsToTheSameDataset()
    {
        var service = CreateDataService();

        var dsName = "Customer";

        var dataset = service.RegisterData(
            dsName,
            new Dictionary<string, object> { ["Name"] = "Ada" });
        Assert.Single(service.GetDataItemNames(dsName));

        var dataset2 = service.RegisterData(
            "Customer",
            new Dictionary<string, object> { ["Age"] = 37 });
        Assert.Equal(2, service.GetDataItemNames(dsName).Count);

        var dataset3 = service.RegisterData(
            "CUSTOMER",
            new List<(string, object)> { ("Active", true) });
        Assert.Equal(3, service.GetDataItemNames(dsName).Count);

        var dataset4 = service.RegisterData(
            "customer",
            new List<(string, object)> { ("City", "London") });
        Assert.Equal(4, service.GetDataItemNames(dsName).Count);

        Assert.Equal("Ada", service.GetDataItemValue("Customer", "Name"));
        Assert.Equal(37, service.GetDataItemValue("Customer", "Age"));
        Assert.Equal(true, service.GetDataItemValue("Customer", "Active"));
        Assert.Equal("London", service.GetDataItemValue("Customer", "City"));
    }

    [Fact]
    public void GetDataItem_IsCaseInsensitiveForItemName()
    {
        var service = CreateDataService();
        service.RegisterData("Customer", "Name", "Ada");

        var item = service.GetDataItem("Customer", "NAME");

        Assert.NotNull(item);
        Assert.Equal("Name", item.Key);
        Assert.Equal("Ada", item.Value);
    }

    [Fact]
    public void GetDataItemAndValue_ReturnNullWhenDatasetOrItemIsMissing()
    {
        var service = CreateDataService();
        service.RegisterData("Customer", "Name", "Ada");

        Assert.Null(service.GetDataItem("Missing", "Name"));
        Assert.Null(service.GetDataItem("Customer", "Missing"));
        Assert.Null(service.GetDataItemValue("Missing", "Name"));
        Assert.Null(service.GetDataItemValue("Customer", "Missing"));
    }

    [Fact]
    public void GetDataItemNames_ReturnsNamesOrAnEmptyListWhenDatasetIsMissing()
    {
        var service = CreateDataService();
        var datasetResult = service.RegisterData(
            "Customer",
            new Dictionary<string, object>
            {
                ["Name"] = "Ada",
                ["Age"] = 37
            });

        Assert.Equal(new[] { "Name", "Age" }, service.GetDataItemNames("Customer"));
        Assert.Empty(service.GetDataItemNames("Missing")!);
    }

    [Fact]
    public void Clear_RemovesAllDatasetsAndCanBeCalledWhenEmpty()
    {
        var service = CreateDataService();
        service.RegisterData("Customer", "Name", "Ada");

        service.DeRegisterData();

        Assert.Empty(service.GetRegisteredData()!);
        Assert.Empty(service.GetDataSetNames());

        service.DeRegisterData();

        Assert.Empty(service.GetRegisteredData()!);
    }

    [Fact]
    public void IsValidDataIdentifier_ValidatesDottedDatasetAndItemNames()
    {
        var service = CreateDataService();
        service.RegisterData("Customer", "Name", "Ada");

        Assert.True(service.IsValidDataIdentifier("Customer.Name"));
        Assert.False(service.IsValidDataIdentifier("Customer.Missing"));
        Assert.False(service.IsValidDataIdentifier("Missing.Name"));
        Assert.False(service.IsValidDataIdentifier("Customer.Name.Extra"));
    }

    private class ForwardingDataServiceProxy : DispatchProxy
    {
        public Func<IDataService>? Target { get; set; }

        protected override object? Invoke(
            System.Reflection.MethodInfo? targetMethod,
            object?[]? args)
        {
            return targetMethod!.Invoke(Target!(), args);
        }
    }
}