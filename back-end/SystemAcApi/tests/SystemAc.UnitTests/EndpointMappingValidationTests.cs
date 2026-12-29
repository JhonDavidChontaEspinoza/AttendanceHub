using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MinimalCqrs;
using SystemAcApi.Common.Endpoints;
using SystemAcApi.Infrastructure.Persistence;
using Xunit;

namespace SystemAc.UnitTests;

public class EndpointMappingValidationTests
{
    [Fact]
    public void AllEndpointsShouldBuildWithoutInferredBodyOrRouteErrors()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql("Host=localhost;Database=test;Username=test;Password=test"));
        builder.Services.AddMinimalCqrsFromAssemblyContaining<AppDbContext>();

        var app = builder.Build();
        app.MapEndpoints();

        var routeBuilder = (IEndpointRouteBuilder)app;
        foreach (var ds in routeBuilder.DataSources)
        {
            var endpoints = ds.Endpoints;
            Assert.NotEmpty(endpoints);
            foreach (var ep in endpoints)
            {
                // Force RequestDelegate generation for all endpoints to assert no binding exceptions
                _ = ep.RequestDelegate;
            }
        }
    }
}
