using CF.Audit.Api.Services;
using CF.Domain.Core.Helpers;
using CF.Domain.Core.Repository;
using CF.EventBus.RabbitMQ.Event;
using CF.EventBus.RabbitMQ.Receiver;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace CF.Audit.Api.Events.Handlers
{
    /// <summary>
    /// The audit event handler.
    /// </summary>
    public class AuditEventHandler : IEventHandler
    {
        private readonly IRepository<Domain.Core.Entities.AuditEntity> _auditRepository;
        private readonly IAuditService _service;

        /// <summary>
        /// Initializes a new instance of the <see cref="AuditEventHandler"/> class.
        /// </summary>
        /// <param name="auditRepository">The Audit user repository.</param>
        /// <param name="service"></param>
        public AuditEventHandler(IRepository<Domain.Core.Entities.AuditEntity> auditRepository, IAuditService service)
        {
            _auditRepository = auditRepository;
            _service = service;
        }

        /// <summary>
        /// Handles the audit event.
        /// It converts each model (Created, Updated or Deleted) to audit model and save "audit log" inside a database,
        /// using provided audit repository.
        /// </summary>
        /// <param name="eventMsg">The event msg.</param>
        public void HandlerEvent(string eventMsg)
        {
            var eventObj = JsonConvert.DeserializeObject<MQEvent<List<AuditEntry>>>(eventMsg);

            var auditEntries = eventObj.Model;

            foreach (var auditEntry in auditEntries)
            {
                var entity = auditEntry.ToAudit();
                _auditRepository.Insert(entity);
                _service.AddTableAndUser(entity);
            }

            _auditRepository.SaveChanges(nameof(AuditEventHandler));


        }
    }
}
