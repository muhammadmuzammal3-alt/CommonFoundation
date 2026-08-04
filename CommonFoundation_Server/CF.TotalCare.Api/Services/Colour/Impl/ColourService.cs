using AutoMapper;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Sender;
using CF.Shared.Services.Helpers;
using CF.TotalCare.Api.Services.BulidCacheMemory;
using CF.TotalCare.Domain.Database;
using CF.TotalCare.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace CF.TotalCare.Api.Services.Colour.Impl
{
    public class ColourService : BaseService, IColourService
    {

        private readonly IMapper _mapper;
        private readonly ICustomEntityRepository<ColourEntity> _colourRepository;
        private readonly ICacheMemoryBuilder _cache;

        public ColourService(IMapper mapper,
                                    IEventSender sender,
                                    TotalCareContext context,
                                     IHttpContextAccessor httpContext,
                                      ICacheMemoryBuilder cache) : base(httpContext)
        {

            _colourRepository = new CustomEntityRepository<ColourEntity>(context);

            ((CustomEntityRepository<ColourEntity>)_colourRepository).AfterSave = (logs) =>
            {
                sender.SendEvent(new MQEvent<List<AuditEntry>>("audit_event", (List<AuditEntry>)logs));
            };

            _mapper = mapper;
            _cache = cache;
        }

        public long AddBackgroundColour(string bgColour)
        {
            var query = _colourRepository.Query(x => x.ColourB == bgColour.Trim('#'));
            var bgColourExist = query.FirstOrDefault();
            if (bgColourExist == null)
            {
                var newBgColour = CreateHexa(bgColour);
                return newBgColour.Id;
            }
            else
            {
                return bgColourExist.Id;
            }
        }


        /// <summary>
        /// Add hexadecimal colour in database. 
        /// </summary>
        /// <param name="ColourB"></param>
        /// <returns>A new hexaDecimal colour</returns>
        public ColourEntity CreateHexa(string ColourB)
        {
            var insertNewHexa = new ColourEntity
            {
                ColourB = ColourB.Trim('#'),
                ColourF = ColourB.Trim('#'),
                Description = ColourB.Trim('#')
            };

            _colourRepository.Insert(insertNewHexa);
            _colourRepository.SaveChanges(UserName);

            //refresh color cache
            //_cache.SetColourCache(insertNewHexa);

            return insertNewHexa;
        }
    }
}
