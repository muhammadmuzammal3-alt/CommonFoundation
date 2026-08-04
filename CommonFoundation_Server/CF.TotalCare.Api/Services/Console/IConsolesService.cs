using CF.Shared.Models;
using CF.TotalCare.Api.Models;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.Console
{
    public interface IConsolesService
    {
        Task<ConsoleAddModel> Create(ConsoleAddModel model);
        Task<ConsoleUpdateModel> Update(ConsoleUpdateModel model);
        Task<string> DeleteById(long id);
        CustomDeleteResponse DeleteAll(string filterExpression);
        Task<CustomDeleteResponse> BulkDelete(CustomBulkDeleteModel model);
        Shared.Models.PagedResult<ConsoleReturnModel> GetAll(QueryStringParams queryStringParams);
        ConsoleGetByIdModel GetById(int id);
    }
}
