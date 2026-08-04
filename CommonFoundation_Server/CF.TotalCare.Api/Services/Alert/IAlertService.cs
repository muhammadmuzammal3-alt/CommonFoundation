using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.Alert
{
    public interface IAlertService
    {
        PagedResult<AlertBaseModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        AlertModel GetById(int id);

        Task<AlertUpdateModel> Create(AlertAddModel model);

        AlertReminderModel GetReminderById(int id);

        Task<AlertReminderUpdateModel> CreateReminder(AlertReminderAddModel model);

        Task<AlertReminderUpdateModel> UpdateReminder(AlertReminderUpdateModel model);

        Task<AlertUpdateModel> Update(AlertUpdateModel model);

        string DeleteReminderById(long id);

        Task<CustomDeleteResponse> BulkDeleteReminder(CustomBulkDeleteModel model);

        CustomDeleteResponse DeleteAllReminder(string filterExpression);

        string DeleteById(long id);

        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);

        Task<CustomDeleteResponse> DeleteAllAsync(QueryStringParams? queryStringParams);

        List<AlertTemplateModel> GetAllEmailTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds);

        List<AlertTemplateModel> GetAllSMSTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds);

        List<AlertTemplateModel> GetAllViberTemplateByOrganizationIds(CustomBulkDeleteModel organizationIds);

        List<AlertTemplateModel> GetAllTemplatesByOrganizationIds(CustomBulkDeleteModel organizationIds);
    }
}
