namespace ITI.FleetPulse.Shared.Auth;

public class JwtSettings
{
    public const string SecretKey = "ThisIsASuperSecretKeyForTheFleetPulseLabDoNotUseInProduction123!";
    public const string Issuer = "ITI.FleetPulse";
    public const string Audience = "ITI.FleetPulse.Clients";
}