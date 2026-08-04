using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Services.Controllers.Generic;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The City Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CityController : GenericController<CityEntity, CityModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CityController"/> class.
        /// </summary>
        /// <param name="context">The foundation datbase context.</param>
        /// <param name="mapper">The mapper for mapping Models</param>
        public CityController(CFDbContext context, IMapper mapper)
            : base(context, mapper) { }

        /// <summary>
        /// Get all by county id.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("{countyId}")]
        public IActionResult GetActive(int countyId)
        {
            var list = _repository.Get("IsActive == true && CountyId == " + countyId, "Name", 1000, 1).List;
            return Ok(new { Items = list.Select(x => _mapper.Map<CityModel>(x)).ToList() });
        }
    }
}
