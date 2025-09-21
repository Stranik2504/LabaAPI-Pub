using System.Text.Json.Serialization;

namespace LabaAPI.Classes;

public class LoginRequestSwagger
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    [JsonPropertyName("client_id")]
    public string? ClientId { get; set; } = string.Empty;
    [JsonPropertyName("client_secret")]
    public string? ClientSecret { get; set; } = string.Empty;
    [JsonPropertyName("grant_type")]
    public string? GrantType { get; set; } = string.Empty;
}