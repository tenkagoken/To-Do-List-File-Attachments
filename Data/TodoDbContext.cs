using Microsoft.EntityFrameworkCore;
using TodoAttachmentTask.Models;

namespace TodoAttachmentTask.Data;

public class TodoDbContext(DbContextOptions<TodoDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoItem>().ToTable("TodoItems", table =>
            table.HasCheckConstraint("CK_TodoItems_AttachmentPair",
                "([OriginalFileName] IS NULL AND [StoredFileName] IS NULL) OR ([OriginalFileName] IS NOT NULL AND [StoredFileName] IS NOT NULL)"));
        modelBuilder.Entity<TodoItem>().HasIndex(item => item.Deadline);
    }
}
