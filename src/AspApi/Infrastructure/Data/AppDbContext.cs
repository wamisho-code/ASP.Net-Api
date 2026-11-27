using AspApi.Model;
using Microsoft.EntityFrameworkCore;

namespace AspApi.Data;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }
    
    public DbSet<User> Users => Set<User>();
    public DbSet<Blog> BLogs => Set<Blog>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.FullName).IsRequired().HasMaxLength(200);
            e.Property(u => u.Email).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Role).HasConversion<string>()
                .HasMaxLength(20);
        });
        modelBuilder.Entity<Blog>(e =>
        {
            e.Property(b => b.Title).IsRequired().HasMaxLength(100);
            e.Property(b => b.Content).IsRequired().HasMaxLength(100000);
            e.Property(b => b.ImageUrl).IsRequired().HasMaxLength(500);
            e.HasOne(b => b.User)
                .WithMany(u => u.Blogs)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<Comment>(e =>
        {
            e.Property(c => c.Content)
                .IsRequired()
                .HasMaxLength(600);
            e.HasOne(c => c.Blog)
                .WithMany(b => b.Comments)
                .HasForeignKey(c => c.BlogId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .OnDelete(DeleteBehavior.Cascade)
                .HasForeignKey(c => c.UserId);
        });

    }
}