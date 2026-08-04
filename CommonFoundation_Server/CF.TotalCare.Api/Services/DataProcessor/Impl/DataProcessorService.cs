using AutoMapper;
using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using CF.TotalCare.Api.Services.DataProcessorProvider;
using CF.TotalCare.Api.Services.InsertNewMassegeInDatabase;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.DataProcessor.Impl
{
    /// <summary>
    /// The process data service.
    /// </summary>
    public class DataProcessorService : IDataProcessorService
    {
        private readonly IDataProcessorProviderService _dataProcessorProvider;
        private readonly IMapper _mapper;
        private readonly IInsertNewMessageInDB _insertNewMessageInDB;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataProcessorService"/> class.
        /// </summary>
        /// <param name="dataProcessorProvider">The data processor provider.</param>
        public DataProcessorService(IDataProcessorProviderService dataProcessorProvider,
                                    IMapper mapper,
                                    IInsertNewMessageInDB IInsertNewMessageInDB)
        {
            _dataProcessorProvider = dataProcessorProvider;
            _mapper = mapper;
            _insertNewMessageInDB = IInsertNewMessageInDB;
        }

        /// <summary>
        /// Processes the message async.
        /// </summary>
        /// <param name="clientInfo">The webSocket client info.</param>
        /// <param name="ms">The Memory stream.</param>
        /// <param name="textData">The message type is text if true else it is binary.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        public async Task ProcessDataAsync(WSClientInfo clientInfo, MemoryStream ms, bool textData, CancellationToken token)
        {
            if (textData)
                await ProcessTextDataAsync(clientInfo, ms, token);
            else
                await ProcessBinaryDataAsync(clientInfo, ms, token);
        }

        /// <summary>
        /// Processes the text message async.
        /// </summary>
        /// <param name="clientInfo">The webSocket client info.</param>
        /// <param name="ms">The memory stream.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        private async Task ProcessTextDataAsync(WSClientInfo clientInfo, MemoryStream ms, CancellationToken token)
        {
            using var reader = new StreamReader(ms, Encoding.UTF8);
            var msg = await reader.ReadToEndAsync();

            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(msg);
            //var dictionary1 = JsonConvert.DeserializeObject<KioskIncidentModel>(msg);
            if (dictionary != null && dictionary.Count > 0)
            {
                foreach (var item in dictionary)
                {
                    //Insert the new message into TCMessagesReceived table
                    var MessageObject = _mapper.Map<KioskIncidentModel>(item.Value);
                    _insertNewMessageInDB.PostAsync(clientInfo, MessageObject, token);

                    var dataProcessor = await _dataProcessorProvider.GetDataProcessorAsync(item.Key);
                    dataProcessor?.Process(clientInfo, item.Value, token);
                }
            }
        }

        /// <summary>
        /// Processes the binary message async.
        /// </summary>
        /// <param name="clientInfo">The webSocket client info.</param>
        /// <param name="ms">The memory stream.</param>
        /// <param name="token">The cancellation token.</param>
        /// <returns>A Task.</returns>
        private static async Task ProcessBinaryDataAsync(WSClientInfo clientInfo, MemoryStream ms, CancellationToken token)
        {
            await Task.CompletedTask;
        }
    }
}
