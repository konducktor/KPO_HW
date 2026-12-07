namespace ApiGateway.Clients;

public class ServiceUnavailableException : Exception
{
    public ServiceUnavailableException(string serviceName, string message) : base(message)
    {
        ServiceName = serviceName;
    }


    public ServiceUnavailableException(string serviceName, string message, Exception innerException) : base(message, innerException)
    {
        ServiceName = serviceName;
    }


    public string ServiceName { get; }
}
