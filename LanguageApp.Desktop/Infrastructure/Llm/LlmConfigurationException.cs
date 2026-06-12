namespace LanguageApp.Desktop.Infrastructure.Llm;

public sealed class LlmConfigurationException : Exception
{
    public LlmConfigurationException(string message) : base(message)
    {
    }
}
