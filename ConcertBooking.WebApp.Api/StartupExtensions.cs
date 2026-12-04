using System.IdentityModel.Tokens.Jwt;
using System.Text;
using ConcertBooking.WebApp.Api.Services;
using ConcertBooking.WebApp.Application.Contracts.Infrastructure.Identity;
using ConcertBooking.WebApp.Application.Services;
using ConcertBooking.WebApp.Infrastructure.Identity.Services;
using ConcertBooking.WebApp.Infrastructure.Services;
using ConcertBooking.WebApp.Persistence.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;

namespace ConcertBooking.WebApp.Api;

public static class StartupExtensions
{
    public static WebApplicationBuilder ConfigureServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddProblemDetails();
        builder.Services.AddApplicationServices();
        builder.Services.AddInfrastructureServices(builder.Configuration);
        builder.Services.AddPersistenceServices(builder.Configuration);
        
        /*var jwt = builder.Configuration.GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()!;
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false; // keeps "sub" and "role" as they are
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    
                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Secret)),
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = "role"
                };
            });*/
        
        builder.Services.AddAuthorization();
        builder.Services.AddControllers();
        
        // 4. Add generation of OpenAPI documentation with support for JWT Bearer authentication
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer ((document, context, cancellationToken) =>
            {
                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Name = "Authorization",
                    Description = "Paste only your JWT acces token header (without the 'Bearer' prefix)."
                };
                
                return Task.CompletedTask;
            });
        });

        return builder;
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        // 5. Activate OpenAPI documentation and Swagger UI in the request pipeline
        if (app.Environment.IsDevelopment())
        {
            // Expose the OpenAPI documentation at /swagger/v1/swagger.json and the Swagger UI at /swagger
            app.MapOpenApi();
            
            // Scalar interface for testing the API endpoints interactively
            app.MapScalarApiReference(options =>
            {
                options.WithTitle("Concert Booking API - Scalar")
                    .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
                options.Title = "Concert Booking API - Scalar";
                //options.Description = "This is the API for the Concert Booking application.";// à vérifier si on peut mettre une description
                
                //options.ScalarUrl = "/scalar";
            });
            
            // Swagger UI interface -> accessible on https://localhost:<port>/swagger
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/openapi/v1.json", "GoldBook Web API v1");
            });
        }
        app.UseHttpsRedirection();
       
        app.MapControllers();
        app.UseCors();
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
    
}