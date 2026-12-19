using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MiniSupermarket.API.Swagger;

public sealed class AccessOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;
        var rules = metadata.OfType<IAuthorizeData>().ToArray();
        if (rules.Length == 0 || metadata.OfType<IAllowAnonymous>().Any()) return;

        var roles = rules.Where(rule => !string.IsNullOrWhiteSpace(rule.Roles))
            .Select(rule => rule.Roles!.Split(',', StringSplitOptions.TrimEntries).AsEnumerable())
            .Aggregate((IEnumerable<string>?)null, (current, next) => current is null ? next : current.Intersect(next));
        if (roles is not null)
        {
            operation.Summary = $"Quyền truy cập — {string.Join(", ", roles)}";
        }

        operation.Security =
        [
            new OpenApiSecurityRequirement
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            }
        ];
        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Chưa đăng nhập hoặc phiên đăng nhập hết hạn." });
        operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Tài khoản không có quyền thực hiện thao tác." });
    }
}
