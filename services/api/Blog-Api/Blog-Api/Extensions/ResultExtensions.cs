namespace BlogApi.Extensions
{
    using Microsoft.AspNetCore.Mvc;
    using Results;

    public static class ResultExtensions
    {
        public static ActionResult ToProblem(this ControllerBase controller, Result result)
        {
            if (result.Errors.All(e => e.Type == ErrorType.Validation))
            {
                foreach (Error e in result.Errors)
                {
                    controller.ModelState.AddModelError(e.Field ?? string.Empty, e.Message);
                }
                return controller.ValidationProblem(controller.ModelState);
            }

            Error first = result.Errors[0];
            int status = first.Type switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                _ => StatusCodes.Status400BadRequest
            };
            return controller.Problem(detail: first.Message, statusCode: status, title: first.Code);
        }
    }
}