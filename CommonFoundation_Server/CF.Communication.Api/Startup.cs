using CF.Communication.Api.Events;
using CF.Communication.Api.Services.Email;
using CF.Communication.Api.Services.Email.SendGrid;
using CF.Communication.Api.Services.Email.SMTP;
using CF.Communication.Api.Services.Viber;
using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Receiver;
using CF.EventBus.RabbitMQ.Receiver.Impl;
using CF.EventBus.RabbitMQ.Sender;
using CF.EventBus.RabbitMQ.Sender.Impl;
using CF.HealthChecks.Constants;
using CF.Shared.Models.Helpers;
using CF.Shared.Mvc.Options;
using CF.Shared.Services.MiddlewareExtensions;
using HealthChecks.UI.Client;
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
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Reflection;
using Path = System.IO.Path;

namespace CF.Communication.Api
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
            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });

            // Setup email sending service
            SetupEmailSendingService(services);

            // Setting up Http Context Accessor to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "Communication Service",
                    Description = "Communication Service",
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                swagger.IncludeXmlComments(xmlPath);
            });

            // Configures the event bus.
            ConfigureEventBus(services);

            // Configure health checks
            ConfigureHealthChecks(services);

            // Get service information e.g., service name
            services.Configure<ServiceInformation>(Configuration.GetSection(nameof(ServiceInformation)));

            // Add Cors support
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            // Add http client
            services.AddHttpClient<MsgSender>();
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

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:9101/api/v1/monitoring/ping"),
                    name: serviceName,
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: new TimeSpan(0, 0, 15, 0, 0),
                    tags: new string[] { serviceName, HealthCheckConstants.Microservice })
                .AddRabbitMQ(
                    $"amqp://{rabbitmqConfig.UserName}:{rabbitmqConfig.Password}@{rabbitmqConfig.Hostname}",
                    name: $"{serviceName}{HealthCheckConstants.RabbitMQ}",
                    failureStatus: HealthStatus.Unhealthy,
                    tags: new string[] { serviceName, HealthCheckConstants.RabbitMQ });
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

            services.AddTransient<IQueueHandlerMappingFactory, QueueHandlerMappingFactory>();

            services.AddHostedService<EventListener>();
        }

        /// <summary>
        /// Configures the application based on environment.
        /// </summary>
        /// <param name="app">The applicationbuilder object</param>
        /// <param name="env">The environment object.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="logger">The logger.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, ILogger<Startup> logger)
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
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Communication Service");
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
            logger.LogInformation("SendEmailUsing: {0}", Configuration.GetValue<string>("SendEmailUsing"));
        }

        /// <summary>
        /// Setups the email sending service.
        /// </summary>
        /// <param name="services">The services.</param>
        private void SetupEmailSendingService(IServiceCollection services)
        {
            string sendEmailUsing = Configuration.GetValue<string>("SendEmailUsing");
            
            if (string.Compare(sendEmailUsing, "SMTP", true) == 0)
            {
                // Load email sending settings from configuration for the email sender service.
                services.Configure<SMTPOptions>(Configuration.GetSection("Email:SMTP"));

                // Inject email sending service. 
                services.AddSingleton<IMailMsgSender, SMTPSender>();

                // Inject Viber sending service. 
                services.AddSingleton<IMsgSender, MsgSender>();
            }
            else
            {
                // Load email sending settings from configuration for the email sender service.
                services.Configure<SendGridOptions>(Configuration.GetSection("SendEmailSettings"));

                // Inject email sending service. 
                services.AddSingleton<IMailMsgSender, SendGridSender>();
            }
        }
    }
}
