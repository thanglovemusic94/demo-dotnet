using Event.API.Middlewares;
using Event.Infrastructure;
using Event.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<EventContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default"),
        b => b.MigrationsAssembly("Event.Infrastructure")));

builder.Services.AddScoped<IEventService, EventService>();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapControllers();

// Auto Migrate & Seed dữ liệu ban đầu
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventContext>();
    db.Database.EnsureCreated();
    if (!db.Events.Any())
    {
        var seedEvent = new Event.Core.Entities.Event
        {
            Id = 1,
            EventType = 2,
            Capacity = 2,
            Translations = new List<Event.Core.Entities.EventTranslation>
            {
                new() { LanguageCode = "ko", Title = "봄 럭키드로우" },
                new() { LanguageCode = "en", Title = "Spring Lucky Draw" }
            }
        };
        db.Events.Add(seedEvent);
        db.SaveChanges();
    }
}

app.Run();