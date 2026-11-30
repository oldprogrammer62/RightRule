using RightRule;
using RightRule.DataServices.DataRegistration;
using RightRule.Models;
using System.Text;

namespace RightRuleTests;

public class DataLoader_Tests
{
    [Fact]
    public void Json_LoadSingleDataset()
    {
        var rr = new RightRule.RightRule().CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var json = SingleDatasetJsonData();
        Assert.NotNull(json);

        List<DataRegistrationResult>? data = rr.DataService.LoadData(json);
        Assert.NotNull(data);
        Assert.Single(rr.DataService.GetRegisteredData());

        var dataNames = rr.DataService.GetDataItemNames(rr.DataService.GetRegisteredData()[0]);
        Assert.NotNull(dataNames);
        Assert.Equal(3, dataNames.Count);

        var serializedRules = rr.DataService.SerializeData();
        Assert.NotNull(serializedRules);
        Assert.Contains("\"DatasetName\":\"Customer\"", serializedRules);
    }

    [Fact]
    public void Json_LoadMultipleDataset()
    {
        var rr = new RightRule.RightRule().CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var json = MultipleDatasetJsonData();
        Assert.NotNull(json);

        List<DataRegistrationResult>? data = rr.DataService.LoadData(json);
        Assert.NotNull(data);
        Assert.Equal(2, rr.DataService.GetRegisteredData().Count);

        var serializedRules = rr.DataService.SerializeData();
        Assert.NotNull(serializedRules);
        Assert.Contains("\"DatasetName\":\"Customer1\"", serializedRules);
        Assert.Contains("\"DatasetName\":\"Customer2\"", serializedRules);
    }

    [Fact]
    public void SerializeThenLoadData_MultipleDatasets()
    {
        using var rr = new RightRule.RightRule().CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var registration = rr.DataService.RegisterData(
            "Customer",
            new Dictionary<string, object>
            {
                ["name"] = "Alice",
                ["age"] = 30,
                ["isActive"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration.Status);

        var registration2 = rr.DataService.RegisterData(
            "Order",
            new Dictionary<string, object>
            {
                ["orderValue"] = 123.99,
                ["orderDate"] = "01.10.2026",
                ["isPaid"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration2.Status);

        Assert.Equal(2, rr.DataService.GetRegisteredData().Count);

        var serializedData = rr.DataService.SerializeData();
        Assert.NotNull(serializedData);
        Assert.Contains("\"DatasetName\":\"Customer\"", serializedData);
        Assert.Contains("\"DatasetName\":\"Order\"", serializedData);

        // Clear all the data from the data service so we can test loading it back in
        rr.DataService.DeRegisterData();
        Assert.Empty(rr.DataService.GetRegisteredData());

        List<DataRegistrationResult>? data = rr.DataService.LoadData(serializedData);
        Assert.NotNull(data);
        Assert.Equal(2, rr.DataService.GetRegisteredData().Count);
        Assert.Equal("Customer", rr.DataService.GetRegisteredData()[0].DatasetName);
        Assert.Equal("Order", rr.DataService.GetRegisteredData()[1].DatasetName);
    }

    [Fact]
    public void SerializeThenLoadData_SingleDatasets()
    {
        using var rr = new RightRule.RightRule().CreateSession();
        Assert.NotNull(rr);
        Assert.NotNull(rr.DataService);

        var registration = rr.DataService.RegisterData(
            "Customer",
            new Dictionary<string, object>
            {
                ["name"] = "Alice",
                ["age"] = 30,
                ["isActive"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration.Status);

        var registration2 = rr.DataService.RegisterData(
            "Order",
            new Dictionary<string, object>
            {
                ["orderValue"] = 123.99,
                ["orderDate"] = "01.10.2026",
                ["isPaid"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration2.Status);

        Assert.Equal(2, rr.DataService.GetRegisteredData().Count);

        var serializedData = rr.DataService.SerializeData("Customer");
        Assert.NotNull(serializedData);
        Assert.Contains("\"DatasetName\":\"Customer\"", serializedData);

        // Clear all the data from the data service so we can test loading it back in
        rr.DataService.DeRegisterData();
        Assert.Empty(rr.DataService.GetRegisteredData());

        List<DataRegistrationResult>? data = rr.DataService.LoadData(serializedData);
        Assert.NotNull(data);
        Assert.Single(rr.DataService.GetRegisteredData());

        var regisisteredData = rr.DataService.GetRegisteredData();
        Assert.NotNull(regisisteredData);
        Assert.Single(regisisteredData);
 
        Assert.Equal("Customer", rr.DataService.GetRegisteredData()[0].DatasetName);
    }

    [Fact]
    public void DataLoadFromFile_Test()
    {
        string filePath = @"C:\temp\Session1-data.json";

        if (File.Exists(filePath))
        {
            var dataContent = File.ReadAllText(filePath);
            if (!string.IsNullOrWhiteSpace(dataContent))
            {
                RightRuleOptions options = new RightRuleOptions()
                {
                    DataCheck = false,
                    LoadDefaultOperators = true,
                    LoadCustomOperators = true,
                    Diagnostics = true
                };
                using var rr = new RightRule.RightRule(options).CreateSession();
                Assert.NotNull(rr);
                Assert.NotNull(rr.DataService);

                var dataReg = rr.DataService.LoadData(dataContent);
                Assert.NotNull(dataReg);
                foreach (var dr in dataReg)
                {
                    Assert.Equal(RegistrationStatusEnum.SUCCESS, dr.Status);
                }

                var regData = rr.DataService.GetRegisteredData();
                Assert.NotNull(regData);
                Assert.Equal(dataReg.Count, regData.Count);
                foreach (var rd in regData)
                {
                    Assert.NotNull(rd.DatasetName);
                    Assert.NotNull(rd.DataItems);
                }
            }
        }
    }

    private static string SingleDatasetJsonData()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append('[');
        sb.Append("{\"DatasetName\":\"Customer\",\"DataItems\":[{\"Key\":\"name\",\"Value\":\"Alice\"},{\"Key\":\"age\",\"Value\":30},{\"Key\":\"isActive\",\"Value\":true}]}");
        sb.Append(']');
        return sb.ToString();
    }

    private static string MultipleDatasetJsonData()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append('[');
        sb.Append("{\"DatasetName\":\"Customer1\",\"DataItems\":[{\"Key\":\"name\",\"Value\":\"Alice\"},{\"Key\":\"age\",\"Value\":30},{\"Key\":\"isActive\",\"Value\":true}]}");
        sb.Append(',');
        sb.Append("{\"DatasetName\":\"Customer2\",\"DataItems\":[{\"Key\":\"name\",\"Value\":\"Alice\"},{\"Key\":\"age\",\"Value\":30},{\"Key\":\"isActive\",\"Value\":true}]}");
        sb.Append(']');
        return sb.ToString();
    }
}
