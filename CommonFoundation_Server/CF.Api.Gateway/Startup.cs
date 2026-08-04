using CF.Api.Gateway.Extensions;
using CF.Api.Gateway.Middleware;
using CF.Api.Gateway.Services.Authorization;
using CF.Api.Gateway.Services.Authorization.Impl;
using CF.Api.Gateway.Services.Pinging;
using CF.Api.Gateway.Services.RoutesService;
using CF.Api.Gateway.Services.RoutesService.Impl;
using CF.HealthChecks.Constants;
using CF.Shared.Mvc.Options;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Ocelot.Cache.CacheManager;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CF.Api.Gateway
{
    /// <summary>
    /// The startup.
    /// </summary>
    public class Startup
    {

        private readonly string _myAllowSpecificOrigins = "MyAllowSpecificOrigins";

        /// <summary>
        /// Initializes a new instance of the <see cref="Startup"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// Gets the configuration.
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Configures the services for the web api project
        /// </summary>
        /// <param name="services">The services injected</param>
        public void ConfigureServices(IServiceCollection services)
        {
            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });

            // Load routes from configuration.
            services.Configure<List<Ocelot.Configuration.File.FileRoute>>(Configuration.GetSection("Routes"));

            // Configure routes service
            services.AddScoped<IRoutesService, RoutesService>();

            // Addign Ocelt web api capabilities, and add a dictionary based cache
            services.AddOcelot().AddCacheManager(x => x.WithDictionaryHandle());

            // Add authentication
            var key = Encoding.UTF8.GetBytes(Configuration["Jwt:SecretKey"]);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            // Load routes from configuration.
            services.Configure<List<Ocelot.Configuration.File.FileRoute>>(Configuration.GetSection("Routes"));

            // Ocelot pipeline configuration service settings.
            services.Configure<AuthMiddlewareSettings>(Configuration.GetSection(nameof(AuthMiddlewareSettings)));

            // Configure routes service
            services.AddScoped<IRoutesService, RoutesService>();

            // Ocelot pipeline configuration service.
            services.AddSingleton<RequestValidatorConfiguration>();

            // Get origins list from configuration
            string[] AllowedOrigins = Configuration.GetSection(nameof(AllowedOrigins)).Get<string[]>();

            // Add Cors support
            services.AddCors(options =>
            {
                options.AddPolicy(name: _myAllowSpecificOrigins,
                builder =>
                {
                    //Need to specify origin for SignalR cors
                    builder.WithOrigins(AllowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials();
                });
            });

            // Configure health checks
            ConfigureHealthChecks(services);

            // Add http client
            // services.AddHttpClient();

            // Add hosted service
            // services.AddHostedService<PingingService>();

            // Add Authorize route settings
            services.Configure<AuthorizeRouteSettings>(Configuration.GetSection(nameof(AuthorizeRouteSettings)));

            // Add Authorize route service
            services.AddSingleton<IAuthorizeRoute, AuthorizeRoute>();

            // Get service information e.g., service name
            services.Configure<ServiceInformation>(Configuration.GetSection(nameof(ServiceInformation)));

            // Configure SignalR
            services.AddSignalR();

            //Inject message queue service
            services.AddHostedService<PingingService>();
        }

        /// <summary>
        /// Configures the health checks.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureHealthChecks(IServiceCollection services)
        {
            // Get service name from configuration
            string serviceName = Configuration.GetSection(nameof(ServiceInformation))[nameof(serviceName)];

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:9000/api/v1/monitoring/ping"),
                    name: serviceName,
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: new TimeSpan(0, 0, 15, 0, 0),
                    tags: new string[] { serviceName, HealthCheckConstants.Microservice });
        }

        /// <summary>
        /// Configures the API.
        /// </summary>
        /// <param name="app">The application builder.</param>
        /// <param name="env">The web host environment.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="logger">The startup logger.</param>
        /// <param name="services">The configured services from service provider.</param>
        public async void Configure(IApplicationBuilder app, 
                                    IWebHostEnvironment env, 
                                    ILoggerFactory loggerFactory, 
                                    ILogger<Startup> logger, 
                                    IServiceProvider services)
        {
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

            if (Configuration.GetValue<bool>("UseHttpsRedirection"))
                app.UseHttpsRedirection();

            loggerFactory.AddFile(Configuration.GetValue<string>("LogsFilePath"));

            app.UseRouting();

            // Cors Policy
            app.UseCors(_myAllowSpecificOrigins);

            app.UseAuthentication();
            app.UseAuthorization();

            // Use Websockets
            app.UseWebSockets();

            //If web socket authentication is enabled
            if (Configuration.GetValue<bool>("EnableWebSocketAuthentication"))
            {
                // Use websocket authentication
                app.UseWebSocketsAuthentication();
            }

            // Use corelation id middleware
            app.UseCorelationId();

            // Use endpoints
            app.UseEndpoints(endpoints => endpoints.MapControllers());

            // Setup health check endpoint
            app.UseHealthChecks("/healthcheck", new HealthCheckOptions
            {
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            // Use Security headers middleware
            app.UseSecurityHeaders();

            //get service here
            var ocelotPipelineConfig = services.GetRequiredService<RequestValidatorConfiguration>();

            // App ocelot capabilities
            await app.UseOcelot(ocelotPipelineConfig);

            logger.LogInformation("Service Started Successfully.");
            logger.LogInformation("ServicePath: {0}", AppContext.BaseDirectory);
            logger.LogInformation("Version: {0}", Assembly.GetExecutingAssembly().GetName().Version);
            logger.LogInformation("Profile: {0}", System.Diagnostics.Process.GetCurrentProcess().ProcessName);
        }
    }
}
