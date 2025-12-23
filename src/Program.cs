using AuthN.Api.Login;
using AuthN.Infra.Extensions;

namespace AuthN;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddMongoDb(builder.Configuration);
        //builder.Services.AddRabbitMQ(builder.Configuration);
        builder.Services.AddApplicationServices(); 
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.MapLoginEndpoints();
        app.MapGet("/", context =>
        {
            context.Response.Redirect("swagger");
            return Task.CompletedTask;
        });
        app.Run();
    }
}
