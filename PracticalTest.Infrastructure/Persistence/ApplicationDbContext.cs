using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using PracticalTest.Domain.Common;
using PracticalTest.Domain.Entities;
using PracticalTest.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<AppUser> Users => Set<AppUser>();
        public DbSet<Request> Requests => Set<Request>();
        public DbSet<Attachment> Attachments => Set<Attachment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(x => x.Name).HasMaxLength(50).IsRequired();
                entity.HasIndex(x => x.Name).IsUnique();
            });

            modelBuilder.Entity<AppUser>(entity =>
            {
                entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
                entity.Property(x => x.Email).HasMaxLength(150).IsRequired();
                entity.Property(x => x.PasswordHash).IsRequired();

                entity.HasIndex(x => x.Email).IsUnique();

                entity.HasOne(x => x.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(x => x.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Request>(entity =>
            {
                entity.Property(x => x.RequestNumber).HasMaxLength(30);
                entity.Property(x => x.RequestType).HasMaxLength(100).IsRequired();
                entity.Property(x => x.ServiceCategory).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Subject).HasMaxLength(200).IsRequired();
                entity.Property(x => x.Description).HasMaxLength(2000).IsRequired();

                entity.HasIndex(x => x.RequestNumber)
                      .IsUnique()
                      .HasFilter("[RequestNumber] IS NOT NULL");

                entity.HasIndex(x => new { x.Status, x.Priority, x.CreatedDateUtc });

                entity.HasOne(x => x.CreatedByUser)
                      .WithMany(u => u.CreatedRequests)
                      .HasForeignKey(x => x.CreatedByUserId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.AssignedToUser)
                      .WithMany(u => u.AssignedRequests)
                      .HasForeignKey(x => x.AssignedToUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Attachment>(entity =>
            {
                entity.Property(x => x.OriginalFileName).HasMaxLength(255).IsRequired();
                entity.Property(x => x.StoredFileName).HasMaxLength(255).IsRequired();
                entity.Property(x => x.FilePath).HasMaxLength(500).IsRequired();
                entity.Property(x => x.ContentType).HasMaxLength(150).IsRequired();

                entity.HasOne(x => x.Request)
                      .WithMany(r => r.Attachments)
                      .HasForeignKey(x => x.RequestId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.RequestId);
            });
        }
    }
}
