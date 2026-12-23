using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace NZWalks.API.CustomActionFilters
{
    public class ValidationModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var logger = context.HttpContext.RequestServices
                    .GetRequiredService<ILogger<ValidationModelAttribute>>();

                logger.LogWarning(
                    "Validation failed for {Path}: {@Errors}",
                    context.HttpContext.Request.Path,
                    context.ModelState);

                context.Result = new BadRequestObjectResult($"{context.ModelState} hmm Failed");
            }
        }
    }
}
