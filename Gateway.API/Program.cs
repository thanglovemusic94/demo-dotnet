using Gateway.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
// Đọc EventApiBaseUrl từ appsettings và truyền vào BaseAddress
builder.Services.AddHttpClient<IEventApiClient, EventApiClient>(client =>
{
    var baseUrl = builder.Configuration["EventApiBaseUrl"] 
                  ?? throw new InvalidOperationException("EventApiBaseUrl config is missing!");
    
    client.BaseAddress = new Uri(baseUrl);
});

var app = builder.Build();

app.MapControllers();

app.Run();