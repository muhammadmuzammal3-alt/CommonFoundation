using CF.Shared.Models;
using CF.Shared.Models.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization
{
    /// <summary>
    /// Organizatio Service API
    /// </summary>
    public interface IOrganizationsService
    {
        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>Paged Result of Organization Model</returns>
        public PagedResult<OrganizationModel> GetAll([FromQuery] QueryStringParams? queryStringParams);
        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>List of Organization Model</returns>
        public Task<IEnumerable<OrganizationModel>> GetActive();


        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>List of Organization Model</returns>
        public Task<IEnumerable<DateFormatModel>> GetDateFormates();

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>List of Organization Model</returns>
        public Task<IEnumerable<ThousandSeparatorModel>> GetThousandSeparator();

        /// <summary>
        /// Gets the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An organization Model.</returns>
        public Task<OrganizationModel> Get(int id);
        /// <summary>
        /// Posts the entity.
        /// </summary>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>An organization Model.</returns>
        public Task<OrganizationModel> Post(OrganizationModel model,IFormFile file);
        /// <summary>
        /// Updates the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <param name="model">The model of the entity.</param>
        /// <param name="file"></param>
        /// <returns>An organization model </returns>
        /// <returns>null, if the model is not found</returns>
        public Task<OrganizationModel> Put(int id, OrganizationModel model, IFormFile file);
        /// <summary>
        /// Deletes the entity.
        /// </summary>
        /// <param name="id">The id of the entity.</param>
        /// <returns>An ActionResult.</returns>
        public Task<String> Delete(int id);
        /// <summary>
        /// Get all organization types.
        /// </summary>
        /// <returns>List of Organization Type Models</returns>
        public IEnumerable<OrganizationTypeModel> GetTypes();
        /// <summary>
        /// Delete multiple entities by their ids.
        /// </summary>
        /// <param name="model">The model containing ids of the entities.</param>
        /// <returns>Success or failure code with respective message.</returns>
        /// <returns>Null if the model state is not valid</returns>
        public Task<DeleteResponse> BulkDelete(BulkDeleteModel model);
        /// <summary>
        /// Delete all with respect to filter expression.
        /// </summary>
        /// <param name="queryStringParams">The query string params.</param>
        /// <returns>An ActionResult.</returns>
        public DeleteResponse DeleteAll([FromQuery] QueryStringParams? queryStringParams);

        /// <summary>
        /// GetContacts
        /// </summary>
        /// <param name="organizationId"></param>
        /// <returns></returns>
        Task<List<AllContactsModel>> GetContacts(int organizationId);

        /// <summary>
        /// PostEmailAlert
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<EmailAlertUpdateModel> PostEmailAlert(EmailAlertAddModel model);

        /// <summary>
        /// PutEmailAlert
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<EmailAlertUpdateModel> PutEmailAlert(EmailAlertUpdateModel model);

        /// <summary>
        /// PostSMSAlert
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<SMSAlertUpdateModel> PostSMSAlert(SMSAlertAddModel model);

        /// <summary>
        /// PutSMSAlert
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<SMSAlertUpdateModel> PutSMSAlert(SMSAlertUpdateModel model);

        /// <summary>
        /// PostViberAlert
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<ViberAlertUpdateModel> PostViberAlert(ViberAlertAddModel model);

        /// <summary>
        /// PutViberAlert
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<ViberAlertUpdateModel> PutViberAlert(ViberAlertUpdateModel model);
    }
}
