using AutoMapper;
using CF.EventBus.RabbitMQ.Config;
using CF.EventBus.RabbitMQ.Sender;
using CF.EventBus.RabbitMQ.Sender.Impl;
using CF.HealthChecks;
using CF.HealthChecks.Constants;
using CF.Shared.Models.Helpers;
using CF.Shared.Models.Models;
using CF.Shared.Mvc.Options;
using CF.Shared.Services.MiddlewareExtensions;
using CF.TransactionServer.Api.Helpers;
using CF.TransactionServer.Api.Models.Mapping;
using CF.TransactionServer.Api.Services.Branches;
using CF.TransactionServer.Api.Services.Branches.Impl;
using CF.TransactionServer.Api.Services.CardPaymentTransactionsReport;
using CF.TransactionServer.Api.Services.CardPaymentTransactionsReport.Impl;
using CF.TransactionServer.Api.Services.DailyDispensedPiecesPerDenominationReport;
using CF.TransactionServer.Api.Services.DailyDispensedPiecesPerDenominationReport.Impl;
using CF.TransactionServer.Api.Services.DailyRequestedTransactionsReport;
using CF.TransactionServer.Api.Services.DailyRequestedTransactionsReport.Impl;
using CF.TransactionServer.Api.Services.DetailedTransaction;
using CF.TransactionServer.Api.Services.DetailedTransaction.Impl;
using CF.TransactionServer.Api.Services.Orders;
using CF.TransactionServer.Api.Services.Orders.Impl;
using CF.TransactionServer.Api.Services.Products;
using CF.TransactionServer.Api.Services.Products.Impl;
using CF.TransactionServer.Api.Services.Transactions;
using CF.TransactionServer.Api.Services.Transactions.Impl;
using CF.TransactionServer.Api.Services.TransactionsReport;
using CF.TransactionServer.Api.Services.TransactionsReport.Impl;
using CF.TransactionServer.Domain.Database;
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

namespace CF.TransactionServer.Api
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

        // This method gets called by the runtime. Use this method to add services to the container.
        /// <summary>
        /// Configures the services.
        /// </summary>
        /// <param name="services">The services.</param>
        public void ConfigureServices(IServiceCollection services)
        {
            // Configure auto mapper
            ConfigureAutoMapper(services);

            // Adding MVC API controllers to services
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });

            // Configure Swagger
            ConfigureSwagger(services);

            //Get Sql connection string
            string connectionString = GetSqlConnectionString();

            // Adding Db Context to services
            services.AddDbContext<DEH_DEVContext>(options =>
            {
                options.UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()));
                options.UseSqlServer(connectionString, x => x.MigrationsAssembly("CF.TransactionServer.Domain"));

            });

            // Configures the event bus.
            ConfigureEventBus(services);

            // Configure health checks
            ConfigureHealthChecks(services);

            // Setting up Http Context Accessor to be used to get username from header
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // Configure transactions service
            services.AddScoped<ITransactionsService, TransactionsService>();

            // Configure branches service
            services.AddScoped<IBranchesService, BranchesService>();

            // Configure products service
            services.AddScoped<IProductsService, ProductsService>();

            // Configure orders service
            services.AddScoped<IOrderServices, OrderService>();

            // Configure Transaction Details Service
            services.AddScoped<ITransactionDetailsService, TransactionDetailsService>();

            // Configure Transactions Report Service
            services.AddScoped<ITransactionsReportService, TransactionsReportService>();

            // Configure Daily Requested Transactions Report Service
            services.AddScoped<IDailyRequestedTransactionsReportService, DailyRequestedTransactionsReportService>();

            // Configure Daily Dispensed Pieces Per Denomination Transactions Report Service
            services.AddScoped<IDailyDispensedPiecesPerDenominationReportService, DailyDispensedPiecesPerDenominationReportService>();

            // Configure CardPayment Transactions Report Service
            services.AddScoped<ICardPaymentTransactionsReportService, CardPaymentTransactionsReportService>();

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
        private static void ConfigureAutoMapper(IServiceCollection services)
        {
            var mapperConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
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

            //Get Sql connection string
            string connectionString = GetSqlConnectionString();

            // Registers required services for health checks
            services.AddHealthChecks()
                .AddUrlGroup(
                    new Uri("http://localhost:6101/api/v1/monitoring/ping"),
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
                    Title = "Unixfor Foundation - Transaction Service",
                    Description = "Unixfor Foundation - Transaction Service",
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
        /// <param name="logger">The logger.</param>
        /// <param name="context">The database context.</param>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILoggerFactory loggerFactory, ILogger<Startup> logger, DEH_DEVContext context)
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

            app.UseStaticFiles();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger(c =>
            {
                c.SerializeAsV2 = true;
            });

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Unixfor Foundation - Transaction Service");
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
