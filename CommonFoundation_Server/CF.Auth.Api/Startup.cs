using AutoMapper;
using CF.Auth.Api.Models.Mapping;
using CF.Auth.Api.Services;
using CF.Auth.Api.Services.ColPreference;
using CF.Auth.Api.Services.ColPreference.Impl;
using CF.Auth.Api.Services.ColPrivileges;
using CF.Auth.Api.Services.ColPrivileges.Impl;
using CF.Auth.Api.Services.impl;
using CF.Auth.Api.Services.RoleScreens;
using CF.Auth.Api.Services.RoleScreens.Impl;
using CF.Auth.Api.Services.ScreenElements;
using CF.Auth.Api.Services.ScreenElements.Impl;
using CF.Auth.Api.Services.Screens;
using CF.Auth.Api.Services.Screens.Impl;
using CF.Auth.Api.Services.UserDetail;
using CF.Auth.Api.Services.UserDetail.Impl;
using CF.Auth.Api.Services.Users;
using CF.Auth.Api.Services.Users.Impl;
using CF.Auth.Api.Services.UserTypes;
using CF.Auth.Api.Services.UserTypes.Impl;
using CF.Auth.Api.Services.VerifyUser;
using CF.Auth.Api.Services.VerifyUser.Impl;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Sender;
using CF.EventBus.RabbitMQ.Sender.Impl;
using CF.HealthChecks;
using CF.HealthChecks.Constants;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Options;
using CF.Shared.Services.MiddlewareExtensions;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.DataEncryption;
using Microsoft.EntityFrameworkCore.DataEncryption.Providers;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.IO;
using System.Reflection;

namespace CF.Auth.Api
{
    /// <summary>
    /// The startup of the API project.
    /// </summary>
    public class Startup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration object from appsettings.json.
        /// </summary>
        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        /// <summary>
        /// Configures the services.
        /// </summary>
        /// <param name="services">The services to which we can call extension methods or inject IOC objects</param>
        public void ConfigureServices(IServiceCollection services)
        {
            ConfigureAutoMapper(services);

            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });

            // Setting up databases based on the appconfig
            SetupDatabaseConfig(services);

            // Setting up Http Context Accessor to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Setting up JWT Token Service
            services.AddScoped<IJWTTokenService, JWTTokenService>();

            // Setting up Auth Service
            services.AddScoped<IAuthService, AuthService>();

            // Setting up privileges service
            services.AddScoped<IPrivilegesService, PrivilegesService>();

            //Setting up column preference Service
            services.AddScoped<IColPreferenceService, ColPreferenceService>();

            //Setting up column Privileges service
            services.AddScoped<IColPrivilegesService, ColPrivilegesService>();

            //setting up Role Screens service
            services.AddScoped<IRoleScreensService, RoleScreensService>();

            //Setting up Roles Services
            services.AddScoped<IRolesService, RolesService>();

            //Setting up User Detail Services
            services.AddScoped<IUserDetailService, UserDetailService>();

            //Setting Screen Elements Service
            services.AddScoped<IScreenElementsService, ScreenElementsService>();

            //Setting Screen preferences Service
            services.AddScoped<IScreenPreferencesService, ScreenPreferencesService>();

            //Setting screen element service
            services.AddScoped<IScreenElementsService, ScreenElementsService>();

            //Setting screen service
            services.AddScoped<IScreensService, ScreensService>();

            //Setting User Group Service
            services.AddScoped<IUserGroupsService, UserGroupsService>();

            //Setting User Service
            services.AddScoped<IUsersService, UsersService>();

            //Setting user types service
            services.AddScoped<IUserTypesService, UserTypesService>();

            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "UnixFor Foundation - Auth Service",
                    Description = "UnixFor Foundation - Auth Service",
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                swagger.IncludeXmlComments(xmlPath);
            });

            // Configures the event bus.
            ConfigureEventBus(services);

            // Configures the encryption provider.
            ConfigureEncryptionProvider(services);

            // Configure health checks
            ConfigureHealthChecks(services);

            // Get service information e.g., service name
            services.Configure<ServiceInformation>(Configuration.GetSection(nameof(ServiceInformation)));

            // Inject user verification service
            services.AddScoped<IUserVerificationService, UserVerificationService>();

            // Add Cors support
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });
        }

        private string GetSqlConnectionString()
        {
            SqlConnectionConfiguration config = Configuration.GetSection($"DBConnections:LocalDB")
                                                                .Get<SqlConnectionConfiguration>();
            return SqlConnectionHelper.ToConnectionString(config);
        }

        /// <summary>
        /// Configures the health checks.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureHealthChecks(IServiceCollection services)
        {
            // Get service name from configuration
            string serviceName = Configuration.GetSection(nameof(ServiceInformation))[nameof(serviceName)];

            // Create rabbit mq connection
            var rabbitmqConfig = new RabbitMqConfiguration();

            var encryptedPassword = Configuration.GetValue<string>($"RabbitMQ:{nameof(rabbitmqConfig.Password)}");
            var decryptedPassword = EncryptionHelper.DecryptString(encryptedPassword);

            rabbitmqConfig.Hostname = Configuration.GetValue<string>($"RabbitMQ:{nameof(rabbitmqConfig.Hostname)}");
            rabbitmqConfig.UserName = Configuration.GetValue<string>($"RabbitMQ:{nameof(rabbitmqConfig.UserName)}");
            rabbitmqConfig.Password = decryptedPassword;

            // Connection string from configuration
            string connectionString = GetSqlConnectionString();

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:6006/api/v1/monitoring/ping"),
                    name: serviceName,
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: new TimeSpan(0, 0, 15, 0, 0),
                    tags: new string[] { serviceName, HealthCheckConstants.Microservice })
                .AddCheck(
                    $"{serviceName}{HealthCheckConstants.Database}",
                    new SqlConnectionHealthCheck(connectionString),
                    HealthStatus.Unhealthy,
                    new string[] { serviceName, HealthCheckConstants.Database })
                .AddRabbitMQ(
                    $"amqp://{rabbitmqConfig.UserName}:{rabbitmqConfig.Password}@{rabbitmqConfig.Hostname}",
                    name: $"{serviceName}{HealthCheckConstants.RabbitMQ}",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new string[] { serviceName, HealthCheckConstants.RabbitMQ });
        }


        /// <summary>
        /// Configures the encryption provider.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureEncryptionProvider(IServiceCollection services)
        {
            string encryptionKey = EncryptionHelper.GetKey();
            IEncryptionProvider encryptionProvider = new AesProvider(Convert.FromBase64String(encryptionKey));
            services.AddSingleton(encryptionProvider);
        }

        /// <summary>
        /// Configures the event bus.
        /// </summary>
        /// <param name="services">The services collection.</param>
        private void ConfigureEventBus(IServiceCollection services)
        {
            services.AddOptions();

            services.Configure<RabbitMqConfiguration>(Configuration.GetSection("RabbitMq"));
            services.AddTransient<IEventSender, EventSender>();
        }

        /// <summary>
        /// Configures the auto mapper.
        /// </summary>
        /// <param name="services">The services collection.</param>
        private void ConfigureAutoMapper(IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
        }

        /// <summary>
        /// Configures the application based on environment.
        /// </summary>
        /// <param name="app">The applicationbuilder object</param>
        /// <param name="env">The environment object.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="context">The database context.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, ILogger<Startup> logger, CFDbContext context)
        {
            if (Configuration.GetValue<bool>("LogEachHttpRequest")) app.UseRequestLogging();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler(a => a.Run(async context =>
                {
                    var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
                    var exception = exceptionHandlerPathFeature.Error;

                    // Log Exception
                    logger.LogError(exception.Message, exception);

                    var result = JsonConvert.SerializeObject(new { error = exception.Message });
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync(result);
                }));
            }

            loggerFactory.AddFile(Configuration.GetValue<string>("LogsFilePath"));

            if (Configuration.GetValue<bool>("UseHttpsRedirection"))
                app.UseHttpsRedirection();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "UnixFor Foundation - Auth Service");
            });

            app.UseRouting();

            // Cors Policy
            app.UseCors();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

            // Setup health check endpoint
            app.UseHealthChecks("/healthcheck", new HealthCheckOptions
            {
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            logger.LogInformation("Service Started Successfully.");
            logger.LogInformation("ServicePath: {0}", AppContext.BaseDirectory);
            logger.LogInformation("Version: {0}", Assembly.GetExecutingAssembly().GetName().Version);
            logger.LogInformation("Profile: {0}", System.Diagnostics.Process.GetCurrentProcess().ProcessName);
        }


        /// <summary>
        /// Sets up the database to teh services based on the config provided in appsettings.json.
        /// </summary>
        /// <param name="services">The services to which we can call extension methods</param>
        private void SetupDatabaseConfig(IServiceCollection services)
        {
            // Adding Db Context to services
            services.AddDbContext<CFDbContext>(options =>
            {
                options.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                options.UseSqlServer(GetSqlConnectionString(), x => 
                {
                    x.MigrationsAssembly("CF.Domain.Core");
                    x.CommandTimeout(60);
                });
            });

            // Adding MS Identity and Role to the services
            services.AddIdentity<UserAuthEntity, IdentityRole>(options =>
            {
                // Password settings.
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;

                //Lock user
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromSeconds(1);
                options.Lockout.MaxFailedAccessAttempts = Configuration.GetValue<int>("PasswordAuthentication:WrongAttempt");

                // User settings.
                options.User.RequireUniqueEmail = true;

                // Signin options.
                options.SignIn.RequireConfirmedAccount = true;

                // Token provider.
                options.Tokens.PasswordResetTokenProvider = "Default";
            })
                .AddEntityFrameworkStores<CFDbContext>()
                .AddErrorDescriber<CustomIdentityErrorDescriber>()
                .AddDefaultTokenProviders()
                .AddTokenProvider<DefaultDataProtectorTokenProvider<UserAuthEntity>>("Default");

            // Set time span for token expiration time from configuration
            var verificationTokenExpirationInHours = Configuration.GetValue<int>("VerificationTokenExpirationInHours");
            services.Configure<DefaultDataProtectorTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(verificationTokenExpirationInHours);
            });
        }
    }
}
