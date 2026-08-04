
using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Sender;
using CF.EventBus.RabbitMQ.Sender.Impl;
using CF.HealthChecks;
using CF.HealthChecks.Constants;
using CF.Monitoring.Api.Database;
using CF.Monitoring.Api.Models;
using CF.Monitoring.Api.Runner;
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
using Microsoft.EntityFrameworkCore;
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

namespace CF.Monitoring.Api
{
    /// <summary>
    /// The startup.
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
        /// Gets the configuration.
        /// </summary>
        public IConfiguration Configuration { get; }

        /// <summary>
        /// Configures the services.
        /// </summary>
        /// <param name="services">The services.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });
            ConfigureEventBus(services);
            ConfigureSwagger(services);

            //Get Sql connection string
            string connectionString = GetSqlConnectionString();

            services.AddDbContext<MonitoringDbContext>(options =>
                    options.UseSqlServer(connectionString));

            // Configure health checks
            ConfigureHealthChecks(services);

            // Setting up Http Context Accessor to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Add http client
            services.AddHttpClient();

            services.AddOptions();

            services.Configure<MonitoringOptions>(Configuration.GetSection(nameof(MonitoringOptions)));
          
            // Add monitor runner
            services.AddSingleton(typeof(MonitorRunner));

            // Get service information e.g., service name
            services.Configure<ServiceInformation>(Configuration.GetSection(nameof(ServiceInformation)));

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

            //Get Sql connection string
            string connectionString = GetSqlConnectionString();

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:6010/api/v1/monitoring/ping"),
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
        /// Configures the event bus.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureEventBus(IServiceCollection services)
        {
            services.AddOptions();

            services.Configure<RabbitMqConfiguration>(Configuration.GetSection("RabbitMq"));
            services.AddTransient<IEventSender, EventSender>();
        }

        /// <summary>
        /// Configures the swagger.
        /// </summary>
        /// <param name="services">The services collection.</param>
        private static void ConfigureSwagger(IServiceCollection services)
        {
            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "UnixFor Foundation - Monitoring Service",
                    Description = "UnixFor Foundation - Monitoring Service",
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                swagger.IncludeXmlComments(xmlPath);
            });
        }

        /// <summary>
        /// Configures the.
        /// </summary>
        /// <param name="app">The app.</param>
        /// <param name="env">The env.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="logger"></param>
        /// <param name="monitorRunner">The services monitor runner.</param>
        /// <param name="context">The database context.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, ILogger<Startup> logger, MonitorRunner monitorRunner, MonitoringDbContext context)
        {
            if (Configuration.GetValue<bool>("LogEachHttpRequest")) app.UseRequestLogging();

            monitorRunner.StartMonitoring(); // <----- start monitoring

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
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "UnixFor Foundation - Monitoring Service");
            });

            app.UseRouting();

            // Cors Policy
            app.UseCors();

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
    }
}
