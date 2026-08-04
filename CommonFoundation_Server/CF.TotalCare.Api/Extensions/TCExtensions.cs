using CF.TotalCare.Api.Middleware;
using CF.TotalCare.Api.Services.ClientsManager;
using CF.TotalCare.Api.Services.ClientsManager.Impl;
using CF.TotalCare.Api.Services.ClientsStore;
using CF.TotalCare.Api.Services.ClientsStore.Impl;
using CF.TotalCare.Api.Services.DataProcessor;
using CF.TotalCare.Api.Services.DataProcessor.Impl;
using CF.TotalCare.Api.Services.DataProcessorProvider;
using CF.TotalCare.Api.Services.DataProcessorProvider.Impl;
using CF.TotalCare.Api.Services.DataReceiver;
using CF.TotalCare.Api.Services.DataReceiver.Impl;
using CF.TotalCare.Api.Services.Heartbeat;
using CF.TotalCare.Api.Services.Heartbeat.Impl;
using CF.TotalCare.Api.Services.InsertNewMassegeInDatabase;
using CF.TotalCare.Api.Services.InsertNewMassegeInDatabase.Impl;
using CF.TotalCare.Api.Services.ServicesAndRules;
using CF.TotalCare.Api.Services.ServicesAndRules.Impl;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace CF.TotalCare.Api.Extensions
{
    /// <summary>
    /// The total care middleware extensions.
    /// </summary>
    public static class TCExtensions
    {
        /// <summary>
        /// Adds the total care services.
        /// </summary>
        /// <param name="services">The services.</param>
        /// <returns>An IServiceCollection.</returns>
        public static IServiceCollection AddTotalCareServices(this IServiceCollection services)
        {

            // Adds clients manager service
            services.AddSingleton<IClientsManagerService, ClientsManagerService>();

            // Add clients store service
            services.AddSingleton<IClientsStoreService, ClientsStoreService>();

            // Add heartbeat service
            services.AddSingleton<IHeartbeatService, HeartbeatService>();

            // Add data receiver service
            services.AddSingleton<IDataReceiverService, DataReceiverService>();

            // Add data processor service
            services.AddSingleton<IDataProcessorService, DataProcessorService>();

            // Add data processor provider service
            services.AddSingleton<IDataProcessorProviderService, DataProcessorProviderService>();

            // Add Message Received service
            services.AddSingleton<IInsertNewMessageInDB, InsertNewMessageInDB>();
            
            return services;
        }

        /// <summary>
        /// Uses the total care middlewares.
        /// </summary>
        /// <param name="builder">The builder.</param>
        /// <returns>An IApplicationBuilder.</returns>
        public static IApplicationBuilder UseTotalCareMiddlewares(this IApplicationBuilder builder)
        {
            builder.UseMiddleware<TCMiddleware>();

            return builder;
        }
    }
}