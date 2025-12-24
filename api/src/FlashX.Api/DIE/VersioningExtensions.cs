public static class VersioningExtensions
{
    public static IServiceCollection AddVersioning(this IServiceCollection services)
    {
        // Add general API versioning functionality
        services
            .AddApiVersioning(options =>
            {
                // Return the api-supported-versions and api-deprecated-versions headers
                options.ReportApiVersions = true;
            })
            // Add the versioned API explorer, which adds the IApiVersionDescriptionProvider we require elsewhere (in Swagger)
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV"; // Format versions as v1 etc
                options.SubstituteApiVersionInUrl = true;
            });

        return services;
    }
}
