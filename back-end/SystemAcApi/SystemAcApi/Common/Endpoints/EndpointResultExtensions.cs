using Microsoft.AspNetCore.Http;
using MinimalCqrs;

namespace SystemAcApi.Common.Endpoints;

public static class EndpointResultExtensions
{
    public static IResult ToHttpResult<T>(this IHandlerResponse<T> response)
    {
        if (response.IsFailure)
        {
            return Results.BadRequest(response.Message);
        }

        return Results.Ok(response.Payload);
    }

    public static IResult ToHttpResult(this IHandlerResponse response)
    {
        if (response.IsFailure)
        {
            return Results.BadRequest(response.Message);
        }

        return Results.Ok();
    }
}
