using Application.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Extensions
{
    public static class ModelStateExtension
    {
        public static ObjectResult InvalidModelStateResponse(ModelStateDictionary modelState)
            => new BadRequestObjectResult(Result<string>.Failure(-400,
                modelState.Values.First()?.Errors.First().ErrorMessage));
    }
}
