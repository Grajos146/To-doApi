using FluentValidation;

namespace ToDoList.Api.Validation;

public class ValidationFilter<T>(IValidator<T> validator) : IEndpointFilter
    where T : class
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var argumentToValidate = context.Arguments.OfType<T>().FirstOrDefault();

        if (argumentToValidate is null)
        {
            return Results.Problem(
                "Could not find an argument of type " + typeof(T).Name + " to validate.",
                statusCode: 400
            );
        }
        var argument = argumentToValidate;

        var validationResult = await validator.ValidateAsync(argument);

        if (!validationResult.IsValid)
        {
            return Results.ValidationProblem(validationResult.ToDictionary());
        }

        return await next(context);
    }
}
