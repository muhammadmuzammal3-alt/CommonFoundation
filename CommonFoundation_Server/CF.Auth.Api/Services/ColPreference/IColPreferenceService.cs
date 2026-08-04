using CF.Auth.Api.Models;
using CF.Domain.Core.Entities;
using CF.Shared.Models.Privileges;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CF.Auth.Api.Services.ColPreference
{
    public interface IColPreferenceService
    {
        List<ColumnsModel> GetVisible(int userId);
        ColumnsModel GetVisible(int userId, int screenId);
        string PostOrdering(ColumnsModel model);
        string PostVisibility(int userId, ColumnsModel model);

    }
}