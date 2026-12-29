namespace UrlShortener.Api.Features.Queueing;

public static class QueueingLabEndpoints
{
    public static IServiceCollection AddQueueingLab(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<QueueingLabOptions>()
            .Bind(configuration.GetSection(QueueingLabOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<LimitedResource>();
        return services;
    }


    //Endpoints for the queueing lab.
    public static IEndpointRouteBuilder MapQueueingLab(this IEndpointRouteBuilder app)
    {
        var lab = app.MapGroup("/lab");

        // No shared resource: shows what the API can do on its own.
        lab.MapGet("/fast", () => TypedResults.Ok(new { status = "ok" }));



        // Every request must take one of the limited slots first.
        lab.MapGet("/limited", async (LimitedResource resource, CancellationToken cancellationToken) =>
            TypedResults.Ok(await resource.UseAsync(cancellationToken)));

        return app;
    }
}
