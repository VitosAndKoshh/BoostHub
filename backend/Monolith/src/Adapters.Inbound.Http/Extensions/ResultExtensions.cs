using Adapters.Inbound.Http.Contracts;
using Core.Abstractions.Results;
using MapsterMapper;
using Microsoft.AspNetCore.Http;

namespace Adapters.Inbound.Http.Extensions;

public static class ResultExtensions
{
    public static IResult ToResponse(
        this ResultBase resultBase,
        Action? successAction = null)
    {
        if (resultBase.IsFailure)
            return resultBase.ToErrorResponse();
        
        successAction?.Invoke();
        
        return Results.Ok();
    }
    
    public static IResult ToResponse<TResult>(
        this ResultBase<TResult> resultBase)
    {
        if (resultBase.IsFailure)
            return resultBase.ToErrorResponse();

        return Results.Ok(resultBase.Value);
    }
    
    public static IResult ToResponse<TResult, TResponse>(
        this ResultBase<TResult> resultBase,
        Func<TResult, TResponse> responseFactory)
    {
        if (resultBase.IsFailure)
            return resultBase.ToErrorResponse();

        var response = responseFactory(resultBase.Value!);

        return Results.Ok(response);
    }

    public static IResult ToResponse<TResult>(
        this ResultBase<TResult> resultBase,
        Action<TResult>? successAction = null)
    {
        if (resultBase.IsFailure)
            return resultBase.ToErrorResponse();

        var value = resultBase.Value!;
        successAction?.Invoke(value);
        
        return Results.Ok();
    }
    
    public static IResult ToResponse<TResult, TResponse>(
        this ResultBase<TResult> resultBase,
        IMapper mapper,
        Action<TResult>? successAction = null)
    {
        if (resultBase.IsFailure)
            return resultBase.ToErrorResponse();

        var value = resultBase.Value!;
        successAction?.Invoke(value);
        
        var response = mapper.Map<TResponse>(value);
        return Results.Ok(response);
    }

    private static IResult ToErrorResponse(this ResultBase resultBase)
    {
        var error = resultBase.Error!;

        var response = new ErrorResponse(
            Code: error.Code.Value,
            Message: error.Description,
            Errors:
            [
                new ErrorDetailResponse(
                    Code: error.Code.Value,
                    Message: error.Description)
            ]);

        return Results.Json(
            response,
            statusCode: (int)error.ToStatusCode());
    }
}