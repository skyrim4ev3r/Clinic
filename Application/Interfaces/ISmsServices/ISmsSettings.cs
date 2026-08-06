namespace Application.Interfaces.ISmsServices
{
    public interface ISmsSettings
    {
        string ApiKey { get; set; }
        string DefaultSenderLine { get; set; }
    }
}
