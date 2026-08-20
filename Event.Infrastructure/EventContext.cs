using Event.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Event.Infrastructure;

public class EventContext : DbContext
{
    public EventContext(DbContextOptions<EventContext> options) : base(options) { }

    public DbSet<Event.Core.Entities.Event> Events => Set<Event.Core.Entities.Event>();
    public DbSet<EventTranslation> EventTranslations => Set<EventTranslation>();
    public DbSet<Applicant> Applicants => Set<Applicant>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite Unique Index chống đăng ký trùng
        modelBuilder.Entity<Applicant>()
            .HasIndex(a => new { a.EventId, a.MemberUuid })
            .IsUnique();
    }
}