using Client.Library;
using Client.Library.Repository;
using Client.Library.Repository.Contracts;
using Client.Notification.MiddlewareApi;
using Client.Notification.Models;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddHttpClient<IClientsServiceApi, ClientsServiceApi>(
//    client =>
//{
//    client.BaseAddress = new Uri("")
//});
//.AddPolicyHandler(GetRetryPolicy())
//.AddPolicyHandler(GetCircuitBreakerPolicy());
builder.Services.AddHttpClient<ClientsServiceApi>((serviceProvider, httpclient) =>
{
    var gitsettingOption = serviceProvider.GetRequiredService<IOptions<gitConnectionOptions>>().Value;
    httpclient.BaseAddress = new Uri("http://localhost:44321/");
}).ConfigurePrimaryHttpMessageHandler(() =>
{
    return new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    };
}).SetHandlerLifetime(Timeout.InfiniteTimeSpan)
.AddResilienceHandler("custom", pipe =>
    pipe.AddRetry(new HttpRetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        Delay = TimeSpan.FromMilliseconds(500)
    })
);


//builder.Services.AddPersistenceService(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
