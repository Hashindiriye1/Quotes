using Microsoft.EntityFrameworkCore;
using QuotesApp.Domain.Entities;

namespace QuotesApp.Infrastructure.Data;

public class QuotesDbContext : DbContext
{
    public QuotesDbContext(DbContextOptions<QuotesDbContext> options) : base(options)
    {
    }

    public DbSet<Quote> Quotes { get; set; }
    public DbSet<Mood> Moods { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<QuoteCategory> QuoteCategories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Quote entity
        modelBuilder.Entity<Quote>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.Author).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CreatedAt).IsRequired();

            // Many-to-One relationship with Mood
            entity.HasOne(e => e.Mood)
                .WithMany(m => m.Quotes)
                .HasForeignKey(e => e.MoodId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configure Mood entity
        modelBuilder.Entity<Mood>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
        });

        // Configure Many-to-Many relationship between Quote and Category
        modelBuilder.Entity<QuoteCategory>(entity =>
        {
            entity.HasKey(e => new { e.QuoteId, e.CategoryId });

            entity.HasOne(e => e.Quote)
                .WithMany(q => q.QuoteCategories)
                .HasForeignKey(e => e.QuoteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.QuoteCategories)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
