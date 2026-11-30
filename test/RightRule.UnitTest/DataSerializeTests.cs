using RightRule.Models;
using RightRule.RuleServices.RuleModels;

namespace RightRuleTests;

public class DataSerializationTests
{
    [Fact]
    public void SerializeData_ReturnsAllRegisteredData()
    {
        using var rightRule = new RightRule.RightRule().CreateSession();

        var registration = rightRule.DataService.RegisterData(
            "Customer",
            new Dictionary<string, object>
            {
                ["name"] = "Alice",
                ["age"] = 30,
                ["isActive"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration.Status);

        var registration2 = rightRule.DataService.RegisterData(
            "Order",
            new Dictionary<string, object>
            {
                ["orderValue"] = 123.99,
                ["orderDate"] = "01.10.2026",
                ["isPaid"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration2.Status);

        var serializedData = rightRule.DataService.SerializeData();

        Assert.Contains("\"DatasetName\":\"Customer\"", serializedData);
        Assert.Contains("\"Key\":\"name\"", serializedData);
        Assert.Contains("\"Value\":\"Alice\"", serializedData);

        Assert.Contains("\"DatasetName\":\"Order\"", serializedData);
        Assert.Contains("\"Key\":\"orderValue\"", serializedData);
        Assert.Contains("\"Value\":123.99", serializedData);
    }

    [Fact]
    public void SerializeData_ReturnsSpecifiedData()
    {
        using var rightRule = new RightRule.RightRule().CreateSession();

        var registration = rightRule.DataService.RegisterData(
            "Customer",
            new Dictionary<string, object>
            {
                ["name"] = "Alice",
                ["age"] = 30,
                ["isActive"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration.Status);

        var registration2 = rightRule.DataService.RegisterData(
            "Order",
            new Dictionary<string, object>
            {
                ["orderValue"] = 123.99,
                ["orderDate"] = "01.10.2026",
                ["isPaid"] = true
            });
        Assert.Equal(RegistrationStatusEnum.SUCCESS, registration2.Status);

        var serializedData = rightRule.DataService.SerializeData("Order");

        Assert.DoesNotContain("\"DatasetName\":\"Customer\"", serializedData);
        Assert.DoesNotContain("\"Key\":\"name\"", serializedData);
        Assert.DoesNotContain("\"Value\":\"Alice\"", serializedData);

        Assert.Contains("\"DatasetName\":\"Order\"", serializedData);
        Assert.Contains("\"Key\":\"orderValue\"", serializedData);
        Assert.Contains("\"Value\":123.99", serializedData);
    }


    [Fact]
    public void SerializeData_WritesSerializedDataToFile()
    {
        RightRuleOptions options = new RightRuleOptions()
        {
            DataCheck = false,
            LoadCustomOperators = true,
            LoadDefaultOperators = true,
            Diagnostics = true
        };

        using var rr = new RightRule.RightRule(options).CreateSession();

        var filePath = Path.Combine(Path.GetTempPath(), "DataSample.json");
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        try
        {
            Dictionary<string, object> Person = new Dictionary<string, object>()
            {
                { "FirstName", "John" },
                { "Surname", "Smith" },
                { "Age", 30 },
            };
            var data = rr.DataService.RegisterData("Person", Person);
            var data1 = rr.DataService.RegisterData("a", 100);
            var data2 = rr.DataService.RegisterData("b", 200);
            var data3 = rr.DataService.RegisterData("c", 300);
            var data4 = rr.DataService.RegisterData("d", 400);

            File.WriteAllText(filePath, rr.DataService.SerializeData());

            var fileContents = File.ReadAllText(filePath);
        }
        finally
        {
        }
    }
}
