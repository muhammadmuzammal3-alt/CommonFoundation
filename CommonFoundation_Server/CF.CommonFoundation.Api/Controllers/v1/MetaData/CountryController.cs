using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Services.Controllers.Generic;
using Microsoft.AspNetCore.Mvc;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Country Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CountryController : GenericController<CountryEntity, CountryModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CountryController"/> class.
        /// </summary>
        /// <param name="context">The foundation datbase context.</param>
        /// <param name="mapper">The mapper for mapping Models</param>
        public CountryController(CFDbContext context, IMapper mapper)
            : base(context, mapper) { }
    }
}
