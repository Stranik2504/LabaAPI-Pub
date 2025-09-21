using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using LabaAPI.Classes;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using LoginRequest = LabaAPI.Classes.LoginRequest;

namespace LabaAPI.Controllers;

[ApiController]
[Route("api/v1/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;

    public AuthController(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    /// <summary>
    /// Method to authorize and use other methods
    /// </summary>
    /// <param name="request">Login and password from my.progtime.net</param>
    /// <response code="200">Access token, which works for 1 hour, and refresh token to refresh access token</response>
    /// <response code="401">Invalid login or password</response>
    [HttpPost("login")]
    [ProducesResponseType(typeof(Tokens), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!await CheckRegistration(request))
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        var accessToken = _tokenService.GenerateAccessToken(request.Username);
        var refreshToken = _tokenService.GenerateRefreshToken(request.Username);

        return Ok(new { access_token = accessToken, refresh_token = refreshToken });
    }

    [ApiExplorerSettings(IgnoreApi = true)]
    [HttpPost("login_swagger")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> LoginSwagger([FromForm] LoginRequestSwagger request)
    {
        var req = new LoginRequest()
        {
            Username = request.Username,
            Password = request.Password
        };

        if (!await CheckRegistration(req))
        {
            return Unauthorized(new { message = "Invalid username or password" });
        }

        var accessToken = _tokenService.GenerateAccessToken(request.Username);
        var refreshToken = _tokenService.GenerateRefreshToken(request.Username);

        return Ok(new {
            access_token = accessToken,
            refresh_token = refreshToken,
            token_type = "bearer",
            expires_in = 3600
        });
    }

    /// <summary>
    /// Method to refresh access token
    /// </summary>
    /// <param name="refreshToken">Refresh token</param>
    /// <response code="200">Get new access and refresh tokens</response>
    /// <response code="401">Invalid refresh token</response>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(Tokens), StatusCodes.Status200OK)]
    public IActionResult Refresh([FromBody] string refreshToken)
    {
        var username = _tokenService.GetUsernameFromRefreshToken(refreshToken);
        if (username == null) return Unauthorized();

        var newAccessToken = _tokenService.GenerateAccessToken(username);
        return Ok(new { access_token = newAccessToken });
    }

    private static async Task<bool> CheckRegistration(LoginRequest request)
    {
        var client = new HttpClient();
        client.DefaultRequestHeaders.Add("Accept", "application/json");
        const string url = "https://my.progtime.net/api/v1/auth/login";
        var text = JsonConvert.SerializeObject(request).Replace("Password", "password").Replace("Username", "username");
        var content = new StringContent(
            text,
            Encoding.UTF8,
            "application/json"
        );

        var response = await client.PostAsync(url, content);
        return response is { IsSuccessStatusCode: true, StatusCode: HttpStatusCode.OK };
    }
}

