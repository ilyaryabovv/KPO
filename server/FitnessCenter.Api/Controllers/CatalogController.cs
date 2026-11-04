using FitnessCenter.Api.Services;

namespace FitnessCenter.Api.Controllers;

public static class CatalogController
{
    public static void MapCatalogEndpoints(this WebApplication app)
    {
        app.MapGet("/api/directions", async (CatalogService catalog) => Results.Ok(await catalog.Directions()));
        app.MapGet("/api/directions/{id}", (string id, CatalogService catalog) => catalog.Direction(id));
        app.MapGet("/api/trainers", async (CatalogService catalog) => Results.Ok(await catalog.Trainers()));
        app.MapGet("/api/trainers/{id}", (string id, CatalogService catalog) => catalog.Trainer(id));
    }
}
