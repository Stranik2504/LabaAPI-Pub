using System.ComponentModel;
using System.Reflection;
using System.Text;
using LabaAPI.Classes;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<ManagerObject<Config>>(_ =>
{
    var manager = new ManagerObject<Config>("files/config.json");
    manager.Load();

    return manager;
});

builder.Services.AddSingleton<TokenService>();

builder.
    Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer("Bearer", options =>
    {
        using var sp = builder.Services.BuildServiceProvider();
        var config = sp.GetRequiredService<ManagerObject<Config>>();

        if (config == null) return;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = config.Obj.JwtIssuer,
            ValidAudience = config.Obj.JwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.Obj.JwtKey))
        };
    });

builder.Services.AddAuthorization();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "LabaAPI",
        Version = "v1"
    });

    options.AddSecurityDefinition("Auth", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            Password = new OpenApiOAuthFlow
            {
                TokenUrl = new Uri("/api/v1/auth/login_swagger", UriKind.Relative),
                Scopes = new Dictionary<string, string>()
            }
        },
        Description = "JWT Authorization header using the Bearer scheme\n(Login and Password from https://my.progtime.net)",
        In = ParameterLocation.Header,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        BearerFormat = "JWT"
    });

    options.OperationFilter<AuthorizeCheckOperationFilter>();

    options.SupportNonNullableReferenceTypes();

    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFilename));
});

var app = builder.Build();

Generator.Load();

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
app.UseSwagger(options =>
{
    options.RouteTemplate = "api/{documentName}/swagger.json";
});
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "api";
    options.SwaggerEndpoint("/api/v1/swagger.json", "LabaAPI v1");
    options.OAuthClientId("swagger-ui");
    options.OAuthClientSecret("swagger");
});
// }

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public class AuthorizeCheckOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var hasAuthorize = context.MethodInfo.DeclaringType != null && (
                           context.MethodInfo.DeclaringType.GetCustomAttributes(true)
                                                            .OfType<AuthorizeAttribute>().Any() ||
                           context.MethodInfo.GetCustomAttributes(true)
                                                            .OfType<AuthorizeAttribute>().Any()
        );

        if (!hasAuthorize)
        {
            return;
        }

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Auth"
                        }
                    },
                    new string[] { }
                }
            }
        };
    }
}