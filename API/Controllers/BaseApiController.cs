using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Application.Core;

namespace API.Controllers
{
    [RequireHttps]
    [Route("[controller]")]
    [ApiController]
    public class BaseApiController : ControllerBase
    {
        private IMediator _mediator;
        protected IMediator Mediator =>
            _mediator ??= HttpContext.RequestServices.GetService<IMediator>();

        protected ActionResult HandleResult<T>(Result<T> result)
        {
            if (result.ResultCode == 200)
                return Ok(result);
            if (result.ResultCode == 400 || result.ResultCode == -400)
                return BadRequest(result);
            if (result.ResultCode == 404 || result.ResultCode == -404)
                return NotFound(result);
            if (result.ResultCode == -1400)
                return BadRequest(result);
            return BadRequest(result);
        }
    }
}
