using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Shared.Models;
using CF.Shared.Services.Controllers.Generic;
using Microsoft.AspNetCore.Mvc;

namespace CF.CommonFoundation.Api.Controllers.v1
{
    /// <summary>
    /// The Inactivation Reason Controller.
    /// </summary>
    [Route("api/v1/[controller]")]
    [ApiController]
    public class InactivationReasonController : GenericController<InactivationReasonEntity, InactivationReasonModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InactivationReasonController"/> class.
        /// </summary>
        /// <param name="context">The foundation datbase context.</param>
        /// <param name="mapper">The mapper for mapping Models</param>
        public InactivationReasonController(CFDbContext context, IMapper mapper)
            : base(context, mapper) { }
    }
}
