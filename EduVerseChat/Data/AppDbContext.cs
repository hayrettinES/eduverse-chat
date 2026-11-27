using Microsoft.EntityFrameworkCore;
using EduVerseChat.Models;

namespace EduVerseChat.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
    public DbSet<Heading> Headings => Set<Heading>();
    public DbSet<Card> Cards => Set<Card>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkspaceMember>()
            .HasOne(wm => wm.Workspace)
            .WithMany(w => w.Members)
            .HasForeignKey(wm => wm.WorkspaceId);

        modelBuilder.Entity<WorkspaceMember>()
            .HasOne(wm => wm.User)
            .WithMany(u => u.WorkspaceMembers)
            .HasForeignKey(wm => wm.UserId);

        modelBuilder.Entity<Workspace>()
            .HasOne(w => w.Owner)
            .WithMany()
            .HasForeignKey(w => w.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Heading>()
            .HasOne(h => h.Workspace)
            .WithMany(w => w.Headings)
            .HasForeignKey(h => h.WorkspaceId);

        modelBuilder.Entity<Card>()
            .HasOne(c => c.Heading)
            .WithMany(h => h.Cards)
            .HasForeignKey(c => c.HeadingId);

        modelBuilder.Entity<Card>()
            .HasOne(c => c.AssignedTo)
            .WithMany()
            .HasForeignKey(c => c.AssignedToUserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Workspace)
            .WithMany(w => w.Messages)
            .HasForeignKey(m => m.WorkspaceId);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.User)
            .WithMany(u => u.Messages)
            .HasForeignKey(m => m.UserId);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        modelBuilder.Entity<Workspace>()
            .HasIndex(w => w.InviteCode)
            .IsUnique();
    }
}
