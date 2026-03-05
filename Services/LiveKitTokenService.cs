using Livekit.Server.Sdk.Dotnet;

namespace LiveKitConference.Services;

public class LiveKitTokenService
{
    private readonly string _apiKey;
    private readonly string _apiSecret;
    private readonly string _serverUrl;

    public LiveKitTokenService(IConfiguration config)
    {
        _apiKey    = config["LiveKit:ApiKey"]    ?? throw new InvalidOperationException("LiveKit:ApiKey is missing in configuration.");
        _apiSecret = config["LiveKit:ApiSecret"] ?? throw new InvalidOperationException("LiveKit:ApiSecret is missing in configuration.");
        _serverUrl = config["LiveKit:ServerUrl"] ?? throw new InvalidOperationException("LiveKit:ServerUrl is missing in configuration.");
    }

    public string GetServerUrl() => _serverUrl;

    public string GenerateToken(string roomName, string participantName)
    {
        var grants = new VideoGrants
        {
            RoomJoin      = true,
            Room          = roomName,
            CanPublish    = true,
            CanSubscribe  = true,
            CanPublishData = true,
        };

        var token = new AccessToken(_apiKey, _apiSecret)
            .WithIdentity(participantName)
            .WithName(participantName)
            .WithTtl(TimeSpan.FromHours(4))
            .WithGrants(grants);

        return token.ToJwt();
    }
}
