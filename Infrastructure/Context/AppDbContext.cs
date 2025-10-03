
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text.Json;

namespace Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<User> Users => Set<User>();
        public DbSet<OrderHeader> OrderHeaders => Set<OrderHeader>();
        public DbSet<OrderLine> OrderLines => Set<OrderLine>();
        public DbSet<ErrorLog> ErrorLogs => Set<ErrorLog>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        private readonly ICurrentUserRepository _currentUserRespository;

        public AppDbContext(
        DbContextOptions<AppDbContext> options,
        ICurrentUserRepository currentUserRepository)
        : base(options)
            {
                _currentUserRespository = currentUserRepository;
            }

        protected override void OnModelCreating(ModelBuilder b)
        {
            // Customer
            b.Entity<Customer>().HasIndex(c => c.Email).IsUnique();

            // Item
            b.Entity<Item>().HasIndex(i => i.Sku).IsUnique();

            // OrderHeader - OrderLine (1:n)
            b.Entity<OrderHeader>()
                .HasOne(h => h.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(h => h.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            b.Entity<OrderHeader>()
      .HasMany(h => h.Lines)
      .WithOne(l => l.OrderHeader)
      .HasForeignKey(l => l.OrderHeaderId)
      .OnDelete(DeleteBehavior.Cascade);

            // OrderLine - Item (n:1)
            b.Entity<OrderLine>()
                .HasOne(l => l.Item)
                .WithMany()
                .HasForeignKey(l => l.ItemId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var auditEntries = OnBeforeSaveChanges();
            var result = await base.SaveChangesAsync(cancellationToken);
            await OnAfterSaveChanges(auditEntries);
            return result;
        }

        private List<AuditEntry> OnBeforeSaveChanges()
        {
            ChangeTracker.DetectChanges();
            var auditEntries = new List<AuditEntry>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog ||
                    entry.State == EntityState.Detached ||
                    entry.State == EntityState.Unchanged)
                    continue;


                var auditEntry = new AuditEntry(entry)
                {
                    TableName = entry.Entity.GetType().Name,
                    Action = entry.State.ToString()
                };


                foreach (var prop in entry.Properties)
                {
                    var propName = prop.Metadata.Name;
                    if (prop.IsTemporary)
                    {
                        auditEntry.TemporaryProperties.Add(prop);
                        continue;
                    }

                    switch (entry.State)
                    {
                        case EntityState.Added:
                            auditEntry.NewValues[propName] = prop.CurrentValue;
                            break;
                        case EntityState.Deleted:
                            auditEntry.OldValues[propName] = prop.OriginalValue;
                            break;
                        case EntityState.Modified:
                            if (prop.IsModified)
                            {
                                auditEntry.OldValues[propName] = prop.OriginalValue;
                                auditEntry.NewValues[propName] = prop.CurrentValue;
                            }
                            break;
                    }
                }

                auditEntries.Add(auditEntry);
            }

            foreach (var auditEntry in auditEntries.Where(a => !a.HasTemporaryProperties))
            {
                string? userId = null;

                if (auditEntry.NewValues.TryGetValue("UserId", out var userIdValue))
                {
                    userId = userIdValue?.ToString();
                }
                AuditLogs.Add(auditEntry.ToAuditLog(
                    userId,
                    _currentUserRespository.UserName
                ));
            }

            return auditEntries.Where(a => a.HasTemporaryProperties).ToList();
        }

        private Task OnAfterSaveChanges(List<AuditEntry> auditEntries)
        {
            if (auditEntries == null || auditEntries.Count == 0)
                return Task.CompletedTask;

            foreach (var auditEntry in auditEntries)
            {
                string? userId = null;
                string? userName = null;

                if (auditEntry.NewValues.TryGetValue("UserId", out var userIdValue))
                {
                    userId = userIdValue?.ToString();
                }
                foreach (var prop in auditEntry.TemporaryProperties)
                {
                    string propName = prop.Metadata.Name;
                    auditEntry.NewValues[propName] = prop.CurrentValue;
                }

                AuditLogs.Add(auditEntry.ToAuditLog(
                    userId,
                   userName
                ));
            }

            return SaveChangesAsync();
        }
    }
}
