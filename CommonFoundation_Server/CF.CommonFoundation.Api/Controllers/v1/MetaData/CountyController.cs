using AutoMapper;
using CF.CommonFoundation.Api.Models;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Shared.Services.Controllers.Generic;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The County Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CountyController : GenericController<CountyEntity, CountyModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CountyController"/> class.
        /// </summary>
        /// <param name="context">The foundation datbase context.</param>
        /// <param name="mapper">The mapper for mapping Models</param>
        public CountyController(CFDbContext context, IMapper mapper)
            : base(context, mapper) { }

        /// <summary>
        /// Get all by geographical dept id.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("{geographicalDeptId}")]
        public IActionResult GetActive(int geographicalDeptId)
        {
            var list = _repository.Get("IsActive == true && GeographicalDeptId == " + geographicalDeptId, "Name", 1000, 1).List;
            return Ok(new { Items = list.Select(x => _mapper.Map<CountyModel>(x)).ToList() });
        }
    }
}
