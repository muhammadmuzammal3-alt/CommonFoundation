using AutoMapper;
using CF.Domain.Core;
using CF.Domain.Core.Entities;
using CF.Domain.Core.Repository;
using CF.Domain.Core.Repository.impl;
using CF.Shared.Models;
using CF.Shared.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace CF.Shared.Services.Controllers.Generic
{
    /// <summary>
    /// The generic controller.
    /// </summary>
    public class GenericController<T, TModel> : PilotBaseController
        where T : BaseEntity
        where TModel : IdNameModelBase
    {
        /// <summary>
        /// Repository
        /// </summary>
        protected readonly IRepository<T> _repository;

        /// <summary>
        /// Mapper
        /// </summary>
        protected readonly IMapper _mapper;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericController{T, TModel}"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="mapper">The mapper.</param>
        public GenericController(CFDbContext context, IMapper mapper)
        {
            _repository = new GenericRepository<T>(context);
            _mapper = mapper;
        }

        /// <summary>
        /// Get all entities.
        /// </summary>
        /// <param name="queryStringParams">The query string parameters.</param>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        public ActionResult<Response> Get([FromQuery] QueryStringParams? queryStringParams)
        {
            return Ok(new
            {
                Items = _repository.Get(filter: queryStringParams.FilterExpression, orderBy: "Id", pageSize: 1000)
                        .List.Select(x => _mapper.Map<TModel>(x))
            });
        }

        /// <summary>
        /// Get all active.
        /// </summary>
        /// <returns>An ActionResult.</returns>
        [HttpGet]
        [Route("all")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _repository.GetAllActiveAsync("Name");
            return Ok(new { Items = result.List.Select(x => _mapper.Map<TModel>(x)).ToList() });
        }
    }
}
