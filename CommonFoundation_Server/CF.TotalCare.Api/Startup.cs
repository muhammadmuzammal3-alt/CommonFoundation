using AutoMapper;
using CF.AssetsManager;
using CF.Domain.Core;
using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Receiver;
using CF.EventBus.RabbitMQ.Receiver.Impl;
using CF.EventBus.RabbitMQ.Sender;
using CF.EventBus.RabbitMQ.Sender.Impl;
using CF.HealthChecks;
using CF.HealthChecks.Constants;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Options;
using CF.Shared.Services.CacheMemory;
using CF.Shared.Services.CacheMemory.Impl;
using CF.Shared.Services.CommonLocations;
using CF.Shared.Services.CommonLocations.Impl;
using CF.Shared.Services.HolidayProfiles;
using CF.Shared.Services.HolidayProfiles.Impl;
using CF.Shared.Services.Localizations;
using CF.Shared.Services.Localizations.Impl;
using CF.Shared.Services.Location;
using CF.Shared.Services.Location.Impl;
using CF.Shared.Services.Machines;
using CF.Shared.Services.Machines.Impl;
using CF.Shared.Services.MiddlewareExtensions;
using CF.Shared.Services.Models.Mapping;
using CF.Shared.Services.ServicePointGroups;
using CF.Shared.Services.ServicePointGroups.Impl;
using CF.Shared.Services.WorkingSchedules;
using CF.Shared.Services.WorkingSchedules.Impl;
using CF.TotalCare.Api.Events;
using CF.TotalCare.Api.Extensions;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Hubs.Dashboard.Impl;
using CF.TotalCare.Api.Models.Mapping;
using CF.TotalCare.Api.Services.Alert;
using CF.TotalCare.Api.Services.Alert.Impl;
using CF.TotalCare.Api.Services.AlertCommunication;
using CF.TotalCare.Api.Services.AlertCommunication.Impl;
using CF.TotalCare.Api.Services.AlertHistory;
using CF.TotalCare.Api.Services.AlertHistory.Impl;
using CF.TotalCare.Api.Services.AlertsTemplate;
using CF.TotalCare.Api.Services.AlertsTemplate.Impl;
using CF.TotalCare.Api.Services.AllMessages;
using CF.TotalCare.Api.Services.AllMessages.Impl;
using CF.TotalCare.Api.Services.BackgroundServices;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Api.Services.BulidCacheMemory.Impl;
using CF.TotalCare.Api.Services.CatalogueConfiguration;
using CF.TotalCare.Api.Services.CatalogueConfiguration.Impl;
using CF.TotalCare.Api.Services.Colour;
using CF.TotalCare.Api.Services.Colour.Impl;
using CF.TotalCare.Api.Services.Console;
using CF.TotalCare.Api.Services.Console.Impl;
using CF.TotalCare.Api.Services.DowntimeMessageCategory;
using CF.TotalCare.Api.Services.DowntimeMessageCategory.Impl;
using CF.TotalCare.Api.Services.GlobalCategory;
using CF.TotalCare.Api.Services.GlobalCategory.Impl;
using CF.TotalCare.Api.Services.GlobalMessage;
using CF.TotalCare.Api.Services.GlobalMessage.Impl;
using CF.TotalCare.Api.Services.MessageCatalogueConfiguration;
using CF.TotalCare.Api.Services.MessageCatalogueConfiguration.Impl;
using CF.TotalCare.Api.Services.ServiceAvailability;
using CF.TotalCare.Api.Services.ServiceAvailability.Impl;
using CF.TotalCare.Api.Services.ServicePointAvailability;
using CF.TotalCare.Api.Services.ServicePointAvailability.Impl;
using CF.TotalCare.Api.Services.ServicePointsExtended;
using CF.TotalCare.Api.Services.ServicePointsExtended.Impl;
using CF.TotalCare.Api.Services.ServicePointUptime;
using CF.TotalCare.Api.Services.ServicePointUptime.Impl;
using CF.TotalCare.Api.Services.ServicesAndRules;
using CF.TotalCare.Api.Services.ServicesAndRules.Impl;
using CF.TotalCare.Api.Services.TotalCareDashboard;
using CF.TotalCare.Api.Services.TotalCareDashboard.Impl;
using CF.TotalCare.Domain.Database;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.DataEncryption;
using Microsoft.EntityFrameworkCore.DataEncryption.Providers;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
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
using System.Net;
using System.Net.WebSockets;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api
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
            ConfigureAutoMapper(services);

            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            }).AddJsonOptions(x =>
             x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve);

            // Configure event bus
            ConfigureEventBus(services);

            // Configure swagger
            ConfigureSwagger(services);

            // Configures the encryption provider.
            ConfigureEncryptionProvider(services);

            // Configure db context
            services.AddDbContext<TotalCareContext>(options =>
            {
                options.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                options.UseSqlServer(GetSqlConnectionString("DBConnections:LocalDB"), x => x.MigrationsAssembly("CF.TotalCare.Domain"));
            });

            // Configure common foundation db context
            services.AddDbContext<CFDbContext>(options =>
            {
                options.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                options.UseSqlServer(GetSqlConnectionString("DBConnections:CommonDB"), x => x.MigrationsAssembly("CF.Domain.Core"));
            });

            // Configure health checks
            ConfigureHealthChecks(services);

            // Add http client
            services.AddHttpClient();

            // Add total care services
            services.AddTotalCareServices();

            // Get service information e.g., service name
            services.Configure<ServiceInformation>(Configuration.GetSection(nameof(ServiceInformation)));

            // Setting up Http Context Accessors to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            //setting up global category service
            services.AddScoped<IGlobalCategoryService, GlobalCategoryService>();

            //setting up catalogue configuration service
            services.AddScoped<ICatalogueConfigurationService, CatalogueConfigurationService>();

            //setting up global messages service
            services.AddScoped<IGlobalMessagesService, GlobalMessagesService>();

            //setting up catalogue configuration service
            services.AddScoped<IMessageCatalogueConfigurationService, MessageCatalogueConfigurationService>();

            // Configure Holiday Profiles service
            services.AddScoped<IHolidayProfilesService, HolidayProfilesService>();

            // Configure Localizations Serive
            services.AddScoped<ILocalizationsService, LocalizationsService>();

            // Configure shared locations service.
            services.AddScoped<ISharedLocationsService, SharedLocationsService>();

            // Configure Common Locations Service
            services.AddScoped<ICommonLocationsService, CommonLocationsService>();

            //Configure Working Schedule Service
            services.AddScoped<IWorkingSchedulesService, WorkingSchedulesService>();

            // Configure asset management service.
            ConfigureStorageService(services);

            // Machines service
            services.AddScoped<IMachinesService, MachinesService>();

            // DateTimeHelper service
            services.AddScoped<IDateTimeHelper, DateTimeHelper>();

            // DateTimeHelper service
            services.AddScoped<IServicePointAvailabilityService, ServicePointAvailabilityService>();

            // Machines service
            services.AddScoped<IServicePointUptimeService, ServicePointUptimeService>();

            // Service point groups service
            services.AddScoped<IServicePointGroupsService, ServicePointGroupsService>();

            // Service points service
            services.AddScoped<IServicePointsExtendedService, ServicePointsExtendedService>();

            // Console service
            services.AddScoped<IConsolesService, ConsolesService>();

            // Console service
            services.AddScoped<IAlertService, AlertService>();

            // Incommiong message service
            services.AddScoped<IInCommingMessagesService, InCommingMessagesService>();

            //Service Availability service
            services.AddScoped<IServiceAvailabilityService, ServiceAvailabilityService>();

            // Total care dashboard service
            services.AddScoped<ITotalCareDashboardService, TotalCareDashboardService>();

            // Total care Downtime Message Category
            services.AddScoped<IDowntimeMessageCategoryService, DowntimeMessageCategoryService>();

            // Total care Alert Communication
            services.AddScoped<IAlertCommunicationService, AlertCommunicationService>();

            // Colour service
            services.AddScoped<IColourService, ColourService>();

            // Alerts Template service
            services.AddScoped<IAlertTemplateService, AlertTemplateService>();

            // ServicesAndRules service
            services.AddScoped<IServicesAndRulesService, ServicesAndRulesService>();

            // AlertHistory service
            services.AddScoped<IAlertHistory, AlertHistory>();

            // Configure SignalR
            services.AddSignalR();

            // Dashboard Hub service
            services.AddHostedService<DashboardHubService>();

            // Total care CacheMemory service
            services.AddMemoryCache();

            // Re-dis Services
            services.AddStackExchangeRedisCache(option =>
            {
                option.Configuration = Configuration.GetConnectionString("Redis");
                option.InstanceName = Configuration.GetConnectionString("InstanceName");
            });

            // Cache memory factory design
            services.AddSingleton<ICacheMemory, MemoryCacheFactoryDesign>();

            // Cache memory builder
            services.AddSingleton<ICacheMemoryBuilder, CacheMemoryBuilder>();

            // Add Cors support
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(builder =>
                builder.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            //Inject message queue service
            services.AddHostedService<MessagesToQueueService>();
        }

        /// <summary>
        /// Configures the storage service.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureStorageService(IServiceCollection services)
        {
            string useStorage = Configuration.GetValue<string>("UseStorage");
            if (string.IsNullOrWhiteSpace(useStorage)) useStorage = "S3Storage";

            if (string.Compare(useStorage, "LocalStorage", true) == 0)
            {
                // Load settings from configuration for the service.
                services.Configure<LocalStorageSettings>(Configuration.GetSection($"LocalStorageSettings"));

                // Use local storage for saving files
                services.AddSingleton<IStorageManager, LocalStorageManager>();
            }
            else
            {
                // Load settings from configuration for the service.
                services.Configure<S3StorageSettings>(Configuration.GetSection($"S3StorageSettings"));

                // Use AWS S3 for saving files
                services.AddSingleton<IStorageManager, S3StorageManager>();
            }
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
        /// Gets the sql connection string.
        /// </summary>
        /// <param name="sectionName">The section name.</param>
        /// <returns>A string.</returns>
        private string GetSqlConnectionString(string sectionName)
        {
            SqlConnectionConfiguration config = Configuration.GetSection(sectionName)
                                                                .Get<SqlConnectionConfiguration>();
            return SqlConnectionHelper.ToConnectionString(config);
        }

        /// <summary>
        /// Configures the auto mapper.
        /// </summary>
        /// <param name="services">The services.</param>
        private void ConfigureAutoMapper(IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
                mc.AddProfile(new CommonMappingProfile());
            });

            IMapper mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);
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
            string connectionString1 = GetSqlConnectionString("DBConnections:LocalDB");
            string connectionString2 = GetSqlConnectionString("DBConnections:CommonDB");

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:6009/api/v1/monitoring/ping"),
                    name: serviceName,
                    failureStatus: HealthStatus.Unhealthy,
                    timeout: new TimeSpan(0, 0, 15, 0, 0),
                    tags: new string[] { serviceName, HealthCheckConstants.Microservice })
                .AddCheck(
                    $"{serviceName}{HealthCheckConstants.Database}",
                    new SqlConnectionHealthCheck(connectionString1),
                    HealthStatus.Unhealthy,
                    new string[] { serviceName, HealthCheckConstants.Database })
                .AddCheck(
                    $"{serviceName}{HealthCheckConstants.CommonDb}",
                    new SqlConnectionHealthCheck(connectionString2),
                    HealthStatus.Unhealthy,
                    new string[] { serviceName, HealthCheckConstants.CommonDb })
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

            services.AddTransient<IQueueHandlerMappingFactory, QueueHandlerMappingFactory>();

            services.AddHostedService<EventListener>();
        }

        /// <summary>
        /// Configures the swagger.
        /// </summary>
        /// <param name="services">The services collection.</param>
        private void ConfigureSwagger(IServiceCollection services)
        {
            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("v1", new OpenApiInfo
                {
                    Version = "v1",
                    Title = "UnixFor Foundation - Total Care",
                    Description = "UnixFor Foundation - Total Care",
                });
            });
        }

        /// <summary>
        /// Configures the.
        /// </summary>
        /// <param name="app">The app.</param>
        /// <param name="env">The env.</param>
        /// <param name="loggerFactory">The logger factory.</param>
        /// <param name="logger">The logger.</param>
        /// <param name="context">The database context</param>
        public void Configure(IApplicationBuilder app,
                              IWebHostEnvironment env,
                              ILoggerFactory loggerFactory,
                              ILogger<Startup> logger,
                              ICacheMemoryBuilder _cacheMemoryBuilder,
                              TotalCareContext context)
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

            // Enable logging
            loggerFactory.AddFile(Configuration.GetValue<string>("LogsFilePath"));

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "UnixFor Foundation - Total Care");
            });

            // Use routing
            app.UseRouting();

            // Cors Policy
            app.UseCors();

            // Use authorization
            app.UseAuthorization();

            // Use Websockets
            app.UseWebSockets();

            // Use total care middleware
            app.UseTotalCareMiddlewares();

            // Use endpoints
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHub<DashboardHub>("api/v1/hubs/dashboard");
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

          //_cacheMemoryBuilder.BulidCacheMemory();
        }
    }
}
