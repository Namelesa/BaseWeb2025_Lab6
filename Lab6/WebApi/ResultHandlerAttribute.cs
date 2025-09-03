using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Lab6.WebApi;

public class ResultHandlerAttribute : ActionFilterAttribute
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Result is ObjectResult { Value: not null } objectResult)
        {
            var valueType = objectResult.Value.GetType();
            
            if (valueType.IsGenericType && valueType.Name.StartsWith("OperationResult"))
            {
                var successProp = valueType.GetProperty("Success");
                var messageProp = valueType.GetProperty("Message");
                var dataProp = valueType.GetProperty("Data");

                if (successProp != null && successProp.PropertyType == typeof(bool))
                {
                    var success = (bool)(successProp.GetValue(objectResult.Value) ?? false);
                    var message = messageProp?.GetValue(objectResult.Value)?.ToString();
                    var data = dataProp?.GetValue(objectResult.Value);

                    context.Result = success
                        ? new OkObjectResult(data ?? new { message })
                        : new BadRequestObjectResult(new { error = message });

                    return;
                }
            }
        }

        base.OnActionExecuted(context);
    }
}