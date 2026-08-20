using Event.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Event.API;

public class EventContextFactory : IDesignTimeDbContextFactory<EventContext>
{
    public EventContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<EventContext>();
        optionsBuilder.UseSqlite("Data Source=event.db", b => b.MigrationsAssembly("Event.Infrastructure"));

        return new EventContext(optionsBuilder.Options);
    }
}