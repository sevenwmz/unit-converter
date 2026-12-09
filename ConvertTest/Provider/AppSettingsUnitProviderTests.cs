using ConvertEngine.Model;
using ConvertEngine.Provider;

namespace ConvertTest.Provider;

[TestClass]
public class AppSettingsUnitProviderTests
{
    private const double Tolerance = 1e-6;

    private const string ValidJson = @"{
  ""Units"": [
    { ""Quantity"": ""Length"", ""Symbol"": ""m"",  ""Name"": ""Metre"",      ""FactorToBase"": 1.0,     ""OffsetToBase"": 0.0, ""Mode"": ""Linear"" },
    { ""Quantity"": ""Length"", ""Symbol"": ""cm"", ""Name"": ""Centimetre"", ""FactorToBase"": 0.01,    ""OffsetToBase"": 0.0, ""Mode"": ""Linear"" },
    { ""Quantity"": ""Mass"",   ""Symbol"": ""kg"", ""Name"": ""Kilogram"",  ""FactorToBase"": 1.0,     ""OffsetToBase"": 0.0, ""Mode"": ""Linear"" }
  ]
}";

    private static string WriteTempJson(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), $"units_{Guid.NewGuid():N}.json");
        File.WriteAllText(path, json);
        return path;
    }

    [TestMethod]
    public void Load_ValidJson_ParsesUnits()
    {
        string path = WriteTempJson(ValidJson);
        try
        {
            var provider = new AppSettingsUnitProvider(path);
            var definitions = provider.GetDefinitions();

            Assert.AreEqual(3, definitions.Count);
            Assert.AreEqual(Quantity.Length, definitions["m"].Quantity);
            Assert.AreEqual(1.0, definitions["m"].FactorToBase, Tolerance);
            Assert.AreEqual(0.01, definitions["cm"].FactorToBase, Tolerance);
            Assert.AreEqual(Quantity.Mass, definitions["kg"].Quantity);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Load_MissingFile_ThrowsFileNotFound()
    {
        string missing = Path.Combine(Path.GetTempPath(), $"missing_{Guid.NewGuid():N}.json");

        Assert.ThrowsException<FileNotFoundException>(() => new AppSettingsUnitProvider(missing));
    }

    [TestMethod]
    public void Load_DuplicateSymbol_ThrowsInvalidOperation()
    {
        string json = @"{
  ""Units"": [
    { ""Quantity"": ""Length"", ""Symbol"": ""m"", ""Name"": ""Metre"", ""FactorToBase"": 1.0, ""OffsetToBase"": 0.0, ""Mode"": ""Linear"" },
    { ""Quantity"": ""Length"", ""Symbol"": ""m"", ""Name"": ""Metre Duplicate"", ""FactorToBase"": 1.0, ""OffsetToBase"": 0.0, ""Mode"": ""Linear"" }
  ]
}";
        string path = WriteTempJson(json);
        try
        {
            Assert.ThrowsException<InvalidOperationException>(() => new AppSettingsUnitProvider(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Load_EmptyUnits_ThrowsInvalidOperation()
    {
        string path = WriteTempJson("{ \"Units\": [] }");
        try
        {
            Assert.ThrowsException<InvalidOperationException>(() => new AppSettingsUnitProvider(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
