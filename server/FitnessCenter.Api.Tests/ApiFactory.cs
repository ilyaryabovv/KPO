using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using MongoDB.Driver;

namespace FitnessCenter.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = "fitness-tests-" + Guid.NewGuid().ToString("N");
    private readonly string _connectionString =
        Environment.GetEnvironmentVariable("Mongo__ConnectionString")
        ?? "mongodb://127.0.0.1:27017";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Mongo:ConnectionString", _connectionString);
        builder.UseSetting("Mongo:Database", _databaseName);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                new MongoClient(_connectionString).DropDatabase(_databaseName);
            }
            catch
            {
                // Test host may already be torn down; ignore cleanup failures.
            }
        }

        base.Dispose(disposing);
    }
}
