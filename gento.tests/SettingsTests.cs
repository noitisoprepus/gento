using System.Text.Json;

namespace gento.tests;

public class SettingsTests
{
    [Theory]
    [InlineData("""{"BaseUrl":"https://ollama.example","Model":"test-model"}""", true)]
    [InlineData("""{"BaseUrl":"file:///tmp/ollama","Model":"test-model"}""", false)]
    [InlineData("""{"BaseUrl":"http://localhost:11434","Model":" "}""", false)]
    [InlineData("{", false)]
    public void LoadsValidSavedSettingsAndRejectsInvalidSettings(string json, bool valid)
    {
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, json);

            if (valid)
            {
                var options = SettingsSetup.LoadSettings(path);
                Assert.Equal("https://ollama.example", options.BaseUrl);
                Assert.Equal("test-model", options.Model);
            }
            else
            {
                Assert.ThrowsAny<JsonException>(() => SettingsSetup.LoadSettings(path));
                Assert.Equal(json, File.ReadAllText(path));
            }
        }
        finally
        {
            File.Delete(path);
        }
    }
}
