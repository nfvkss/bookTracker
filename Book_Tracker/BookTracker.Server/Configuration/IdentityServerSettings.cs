namespace Book_Tracker.Server.Configuration;

public class IdentityServerSettings
{
    public string IdentityServerUrl { get; set; } = string.Empty;
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
}