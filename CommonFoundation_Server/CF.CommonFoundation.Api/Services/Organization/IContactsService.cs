using CF.CommonFoundation.Api.Models.MetaData;
using CF.Shared.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.CommonFoundation.Api.Services.Organization
{
    public interface IContactsService
    {
        PagedResult<AllContactsModel> GetAll([FromQuery] QueryStringParams? queryStringParams);

        Task<AllContactsModel> Create(ContactAddModel model);
        Task<AllContactsModel> Update(ContactUpdateModel model);
        Task<List<ContactTypesModel>> GetAllContactTypes();
        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);
        Task<bool> BulkUpdate(ContactBulkUpdateModel model);

        CustomDeleteResponse DeleteAll(string filterExpression);

        string DeleteById(long id);

        List<AllContactsModel> GetActive();
        Task<List<ServicePointModel>> GetServicePoints(int contactId);
        Task<List<LocationModel>> GetLocations(int contactId);
        Task<List<ServicePointGroupModel>> GetServicePointGroups(int contactId);
        AllContactsModel GetContactById(int contactId);

        Task<GenericResponse<int>> HardDeleteContactById(HardDeleteContactByIdModel model);
    }
}
