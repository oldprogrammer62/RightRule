using RightRule.Models;
using RightRule.System.Common.DataAdaptor;

namespace RightRuleTests;

public class CustomDataAdaptor_Test
{

    [Fact]
    public void CustomAdaptor_Test()
    {
        var rr = new RightRule.RightRule().CreateSession();

        string dataSetName = "PersonData";
        var regAdaptor = rr.DataAdaptorService.RegisterDataAdaptor(new PersonDataAdaptor());

        var dataReg = rr.DataService.RegisterData(dataSetName, new Person("Alice", 25));
        Assert.NotNull(dataReg);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg.Status);

        var dataReg2 = rr.DataService.RegisterData(dataSetName, "DOB", "01.12.1960");
        Assert.NotNull(dataReg2);
        Assert.Equal(RegistrationStatusEnum.SUCCESS, dataReg2.Status);
    }
}

public class PersonDataAdaptor : DataAdaptorBase<Person>
{
    public override string AdaptorName { get; init; }

    public PersonDataAdaptor()
    {
        AdaptorName = "PersonDataAdaptor";
    }

    public override AdaptorDataStructure Process(string DatasetName, Person Data)
    {
        var result = new AdaptorDataStructure(DatasetName);
        result.Data["Name"] = Data.Name;
        result.Data["Age"] = Data.Age;
        return result;
    }
}

public class Person
{
    public string Name { get; set; } = "";
    public int Age { get; set; } = 0;

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
}
