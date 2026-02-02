using Client.Library;
using Client.Library.Entities;
using Client.Library.GlobalExceptionmiddleware;
using Client.Library.Repository;
using Client.Library.Repository.Contracts;
using Client.SignalRServer.MiddlewareExtensions;
using Client.SignalRServer.Realtime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Identity.Client;
using System.Net;
using System.Text.Json;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();
//builder.Services.AddReverseProxy()
//.LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlolaExceptionhandler>();

builder.Services.AddRateLimiter(options =>
{ 
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("fixed", httpContext =>
    RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress.ToString(),
        //httpContext.User.Identity?.Name.ToSreing()
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromSeconds(5)
        }));
});
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddSignalR();
var connectionString = builder.Configuration.GetConnectionString("Database");
builder.Services.AddDbContext<ClientDatabaseContext>(options => options.UseSqlServer(connectionString), ServiceLifetime.Singleton);
builder.Services.AddSingleton<IClientRepository, ClientRepository>();


builder.Services.AddSingleton<UpdateFeedsHub>();
builder.Services.AddSingleton<SubscribeClientTableDependency>();


builder.Services.AddCors(o =>
{
    o.AddPolicy("myCorsPolicy", policy =>
    {
        policy.WithOrigins("https://localhost:44393").AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors("myCorsPolicy");
}

app.UseCors("myCorsPolicy");
app.UseHttpsRedirection();

app.MapGet("/api/GetClientsByDate", async (IClientRepository repository) =>
{
    //var guid = DateTime.UtcNow;
    //string key = $"date_id:{guid}";
    //var CachedValue = await cache.GetOrCreateAsync(key);

    //if (CachedValue is null)
    //{
        var CachedValue = await repository.GetClientsDatesGraph();
    //}

    return CachedValue is null
        ? Results.NotFound($"No clients available on this day.")
        : Results.Ok(CachedValue);
})
.WithName("GetClientsByDate").RequireRateLimiting("fixed"); ;
app.MapGet("api/GetClientsByLoc", async (IClientRepository repository) =>
{
    //var guid = Guid.NewGuid();
    //string key = $"location_id:{guid}";
    //var CachedValue = await cache.GetStringAsync(key, (entry) => {
    //    DefaultExtensions;
    //});
    //if (CachedValue is null) {
        var result = await repository.GetClientsLocationGraph();
   // }

    //var resultList = JsonSerializer.Deserialize<List<Users>>(result);

    //await cache.SetStringAsync(key, JsonSerializer.Serialize<List<Users>>(CachedValue));
    return result is null
        ? Results.NotFound($"No clients available on this day.")
        : Results.Ok(result);
})
.WithName("GetClientsByLoc").RequireRateLimiting("fixed"); ;

app.MapGet("/api/GetClients", async (IClientRepository repository) =>
{
    var result = await repository.GetClients();

    return result is null
        ? Results.NotFound($"No clients available on this day.")
        : Results.Ok(result);
})
.WithName("GetClients").RequireRateLimiting("fixed");
app.MapPost("/api/CreateClient", async (Users client, IClientRepository repository) =>
{
     await repository.AddAsync(client);

    //return result is null
        //? Results.NotFound($"No clients available on this day.")
         Results.Ok();
})
.WithName("CreateClient");

app.UseRateLimiter();
app.UseSqlTableDependency<SubscribeClientTableDependency>(connectionString);
app.MapHub<UpdateFeedsHub>("/clients-feeds");
app.UseExceptionHandler();
//app.MapReverseProxy();
//app.MapHealthChecks("health");
app.Run();