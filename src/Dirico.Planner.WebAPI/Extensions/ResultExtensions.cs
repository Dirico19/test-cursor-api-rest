using Dirico.Planner.Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace Dirico.Planner.WebAPI.Extensions;

public static class ResultExtensions
{
    public static ActionResult<T> ToActionResult<T>(this Result<T> result, ControllerBase controller)
    {
        if (result.IsSuccess)
        {
            return controller.Ok(result.Value);
        }

        return result.Code switch
        {
            ResultCodes.Validation => controller.BadRequest(new { errors = result.Errors, title = "Validation Failed", status = 400, detail = result.Message }),
            ResultCodes.Unauthorized => controller.Unauthorized(new { title = "Unauthorized", status = 401, detail = result.Message }),
            ResultCodes.NotFound => controller.NotFound(new { title = "Not Found", status = 404, detail = result.Message }),
            _ => controller.Problem(detail: result.Message, title: "An unexpected error occurred", statusCode: 500)
        };
    }

    public static ActionResult ToActionResult(this Result<bool> result, ControllerBase controller)
    {
        if (result.IsSuccess)
        {
            return controller.NoContent();
        }

        return result.Code switch
        {
            ResultCodes.Validation => controller.BadRequest(new { errors = result.Errors, title = "Validation Failed", status = 400, detail = result.Message }),
            ResultCodes.Unauthorized => controller.Unauthorized(new { title = "Unauthorized", status = 401, detail = result.Message }),
            ResultCodes.NotFound => controller.NotFound(new { title = "Not Found", status = 404, detail = result.Message }),
            _ => controller.Problem(detail: result.Message, title: "An unexpected error occurred", statusCode: 500)
        };
    }
}
