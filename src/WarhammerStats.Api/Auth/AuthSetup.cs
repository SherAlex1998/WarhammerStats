using System.Net;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using WarhammerStats.Api.Models.Enums;

namespace WarhammerStats.Api.Auth;

public static class AuthSetup
{
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromDays(60);
    private static readonly TimeSpan RegistrationLifetime = TimeSpan.FromMinutes(30);

    public static void AddAuth(this WebApplicationBuilder builder)
    {
        var settings = builder.Configuration.GetSection("SignIn").Get<SignInSettings>() ?? new SignInSettings();
        builder.Services.AddSingleton(settings);
        builder.Services.AddScoped<SessionEvents>();

        var authentication = builder.Services
            .AddAuthentication(AuthSchemes.Session)
            .AddCookie(AuthSchemes.Session, options =>
            {
                ConfigureCookie(options, "session", SessionLifetime);
                options.EventsType = typeof(SessionEvents);
            })
            .AddCookie(AuthSchemes.Newcomer, options => ConfigureCookie(options, "newcomer", RegistrationLifetime));

        if (settings.Telegram.IsConfigured)
        {
            var isDevelopment = builder.Environment.IsDevelopment();
            authentication.AddOpenIdConnect(
                AuthSchemes.Telegram, options => ConfigureTelegram(options, settings.Telegram, isDevelopment));
        }

        builder.Services.AddAuthorization(options =>
        {
            foreach (var permission in Enum.GetNames<Permission>())
            {
                options.AddPolicy(permission, policy => policy.RequireClaim(SessionPrincipal.PermissionClaim, permission));
            }
        });

        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
    }

    private static void ConfigureCookie(CookieAuthenticationOptions options, string name, TimeSpan lifetime)
    {
        options.Cookie.Name = name;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.MaxAge = lifetime;
        options.ExpireTimeSpan = lifetime;
    }

    private static void ConfigureTelegram(
        OpenIdConnectOptions options, TelegramSignInSettings settings, bool isDevelopment)
    {
        options.SignInScheme = AuthSchemes.Newcomer;
        options.Authority = settings.Authority;
        options.RequireHttpsMetadata = !isDevelopment;
        options.ClientId = settings.ClientId;
        options.ClientSecret = settings.ClientSecret;
        options.CallbackPath = "/api/sign-in/telegram/callback";
        
        options.BackchannelHttpHandler = new SocketsHttpHandler { AutomaticDecompression = DecompressionMethods.All };

        options.ResponseType = OpenIdConnectResponseType.Code;
        options.ResponseMode = OpenIdConnectResponseMode.Query;
        options.StateDataFormat = new SignInStateStore(options.RemoteAuthenticationTimeout);
        options.CorrelationCookie.SameSite = SameSiteMode.Lax;
        options.ProtocolValidator.RequireNonce = false;
        options.MapInboundClaims = false;
        options.DisableTelemetry = true;

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");

        options.Events.OnTokenValidated = context =>
        {
            var identity = IdentityClaims.FromTelegram(context.Principal!);
            if (identity is null) context.Fail("Telegram did not return the user id");
            else context.Principal = IdentityClaims.ToPrincipal(identity);
            return Task.CompletedTask;
        };
        options.Events.OnRemoteFailure = context =>
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<OpenIdConnectHandler>>();
            logger.LogWarning("Sign-in through Telegram failed: {Error}", context.Failure?.Message);

            context.Response.Redirect("/login?failed=1");
            context.HandleResponse();
            return Task.CompletedTask;
        };
    }
}
