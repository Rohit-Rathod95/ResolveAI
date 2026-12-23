namespace ResolveAI.Application.Exceptions;

public sealed class AIProviderException : Exception
{
    public AIProviderException(string message)
        : base(message)
    {
    }

    public AIProviderException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}