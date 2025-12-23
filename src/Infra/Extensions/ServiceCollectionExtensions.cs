using AuthN.Application.Services;
using AuthN.Domain.Services;
using AuthN.Infra.Configs;
using AuthN.Infra.Repositories;
using MongoDB.Driver;

namespace AuthN.Infra.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMongoDb(this IServiceCollection services, IConfiguration configuration)
    {
        var mongoDbSettings = configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>();

        if (mongoDbSettings == null)
            throw new InvalidOperationException("MongoDbSettings is not found in the configuration");

        var mongoClient = new MongoClient(mongoDbSettings.ConnectionString);
        var mongoDatabase = mongoClient.GetDatabase(mongoDbSettings.DatabaseName);

        services.AddSingleton<IMongoDatabase>(mongoDatabase);

        return services;
    }

    public static IServiceCollection AddRabbitMQ(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitMQSettings = configuration.GetSection("RabbitMQ").Get<RabbitMQSettings>();

        if (rabbitMQSettings == null)
            throw new InvalidOperationException("RabbitMQSettings is not found in the configuration");

        services.AddSingleton(rabbitMQSettings);

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ILoginService, LoginService>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        return services;
    }
}
