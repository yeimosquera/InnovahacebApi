using Haceb.InnovaHaceb.Application.Database.Solicitud.Queries.GetSoliitudById;
using Haceb.InnovaHaceb.Application.External.GetTokenJWT;
using Haceb.InnovaHaceb.External.GetTokenJWT;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;


namespace Haceb.InnovaHaceb.External
{

    public static class DependencyInjectionService
    {
        public static IServiceCollection AddExternal(this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddTransient<IGetTokenJWTService, GetTokenJWTService>();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(optios =>
            {
                optios.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,                    
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration["SecretJwt"] ?? string.Empty)),
                    ValidIssuer = configuration["IssuerJwt"],
                    ValidAudience = configuration["AudienceJwt"]

                };
            });


            return services;
        }
    }    
 }

