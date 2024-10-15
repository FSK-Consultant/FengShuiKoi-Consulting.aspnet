using Feng_Shui_Koi.API.Constants;
using Feng_Shui_Koi.API.Services.Implements;
using Feng_Shui_Koi.API.Services.Interfaces;
using Feng_Shui_Koi.Domain.Entites;
using Feng_Shui_Koi.Repository.Implements;
using Feng_Shui_Koi.Repository.Interfaces;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using Hangfire;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Net.payOS;
using System.Text;
using System.Text.Json;
using Vonage;
using Vonage.Request;
using YourProject.API.Services.Implements;

namespace Feng_Shui_Koi.API.Extentions
{
    public static class DependencyServices
    {
        public static IServiceCollection AddUnitOfWork(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork<PhongthuyContext>, UnitOfWork<PhongthuyContext>>();
            return services;
        }

        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddEnvironmentVariables().Build();
            services.AddDbContext<PhongthuyContext>(options => options.UseSqlServer(configuration.GetValue<string>("FengShuiKoiConnectionString")));
            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddEnvironmentVariables().Build();

            string firebaseCred = "firebasekey.json";
            var environment = config.GetValue<string>("ASPNETCORE_ENVIRONMENT");

            if (environment == "Development")
            {
                firebaseCred = "firebasekey.json";
            }
            else if (environment == "Production")
            {
                   firebaseCred = "/etc/secrets/firebasekey.json";
            }else
            {
                firebaseCred = "/home/etc/secrets/firebasekey.json";
            }

            var firebaseApp = FirebaseApp.Create(new AppOptions()
            {
                Credential = GoogleCredential.FromFile(firebaseCred)
            });
            var storageClient = StorageClient.Create(GoogleCredential.FromFile(firebaseCred));

            var credentials = Credentials.FromApiKeyAndSecret(
                    config.GetValue<string>("VONAGE_API_KEY"),
                    config.GetValue<string>("VONAGE_API_SECRET")
            );
            var vonageClient = new VonageClient(credentials);

            var clientId = config.GetValue<string>("PAYOS_CLIENT_ID");
            var apiKey = config.GetValue<string>("PAYOS_API_KEY");
            var checksumKey = config.GetValue<string>("PAYOS_CHECKSUM_KEY");
            var payOS = new PayOS(clientId, apiKey, checksumKey);

            services.AddSingleton(payOS);
            services.AddSingleton(firebaseApp);
            services.AddSingleton(storageClient);
            services.AddSingleton(vonageClient);

            services.AddHangfire(configuration => configuration.UseSqlServerStorage(config.GetValue<string>("HangfireConnectionString")));
            services.AddHangfireServer();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IFirebaseService, FirebaseService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBlogService, BlogService>();
            services.AddScoped<IFishService, FishService>();
            services.AddScoped<IHarmonyService, HarmonyService>();
            services.AddScoped<IPondService, PondService>();
            services.AddScoped<IPaymentPlanService, PaymentPlanService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IFishService, FishService>();
            services.AddScoped<IHarmonyService, HarmonyService>();
            services.AddScoped<IAdvertisingService, AdvertisingService>();
            services.AddScoped<IFengShuiService, FengShuiService>();
            services.AddScoped<IPaymentService, PaymentService>();
            services.AddScoped<IConsultingService, ConsultingService>();
            return services;
        }

        public static IServiceCollection AddConfigSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo() { Title = "Feng Shui Koi", Version = "v1" });
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { }
                }
            });
                options.MapType<IFormFile>(() => new OpenApiSchema
                {
                    Type = "string",
                    Format = "binary"
                });
            });
            return services;
        }

        public static IServiceCollection AddJwtValidation(this IServiceCollection services)
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .AddEnvironmentVariables().Build();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidIssuer = configuration.GetValue<string>(JwtConstant.Issuer),
                    ValidateIssuer = true,
                    ValidateAudience = false,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey =
                        new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration.GetValue<string>(JwtConstant.SecretKey)))
                };
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        var result = JsonSerializer.Serialize(new { code = StatusCodes.Status401Unauthorized, message = "Invalid token" });
                        return context.Response.WriteAsync(result);
                    },
                    OnChallenge = context =>
                    {
                        context.HandleResponse();

                        if (!context.Response.HasStarted)
                        {
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";
                            var result = JsonSerializer.Serialize(new { code = StatusCodes.Status401Unauthorized, message = "You are not authorized" });
                            return context.Response.WriteAsync(result);
                        }

                        return Task.CompletedTask;
                    },
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        context.Response.ContentType = "application/json";
                        var result = JsonSerializer.Serialize(new { code = StatusCodes.Status403Forbidden, message = "You do not have access to this resource" });
                        return context.Response.WriteAsync(result);
                    }
                };
            });

            return services;
        }

    }
}
