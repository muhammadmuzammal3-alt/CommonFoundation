using CF.Domain.Core.Entities;
using CF.Shared.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ServicesServicePointModel: ServicePointEntity
    {
        public List<ServiceWithWorkingScheduleModel> Services { get; set; }
    }
}
