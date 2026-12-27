using FeeqsBlog.Domain.Articles;
using Microsoft.EntityFrameworkCore;

namespace FeeqsBlog.Infrastructure
{
    public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : DbContext(options)
    {
        public DbSet<Article> Articles => Set<Article>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Article>(entity =>
            {
                entity.Property(article => article.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.HasIndex(article => article.DatePublished);
                entity.HasIndex(article => article.IsPublished);
            });
        }
    }
}
