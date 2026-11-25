using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using AB.UsersGroups.Model.Entity.Models;

#nullable disable

namespace AB.UsersGroups.Model.Entity.Context
{
    public partial class usersgroupsContext : DbContext
    {
        public usersgroupsContext()
        {
        }

        public usersgroupsContext(DbContextOptions<usersgroupsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ugp_groups> ugp_groups { get; set; }
        public virtual DbSet<ugp_groups2groups> ugp_groups2groups { get; set; }
        public virtual DbSet<ugp_users> ugp_users { get; set; }
        public virtual DbSet<ugp_users2groups> ugp_users2groups { get; set; }
        public virtual DbSet<ugp_usersextraattributes> ugp_usersextraattributes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["usersgroupsConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ugp_groups>(entity =>
            {
                entity.HasKey(e => e.groups_id);

                entity.HasIndex(e => e.groups_name)
                #if NETFRAMEWORK
                    .HasName("IDX_ugp_groups_name")
                #else
                    .HasDatabaseName("IDX_ugp_groups_name")
                #endif
                    
                    .IsUnique();

                entity.Property(e => e.groups_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_groups2groups>(entity =>
            {
                entity.HasKey(e => new { e.groups_id, e.groups_id_members });

                entity.Property(e => e.groups2groups_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.groups)
                    .WithMany(p => p.ugp_groups2groupsgroups)
                    .HasForeignKey(d => d.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_groups2groups_ugp_groups");

                entity.HasOne(d => d.groups_id_membersNavigation)
                    .WithMany(p => p.ugp_groups2groupsgroups_id_membersNavigation)
                    .HasForeignKey(d => d.groups_id_members)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_groups2groups_ugp_groups1");
            });

            modelBuilder.Entity<ugp_users>(entity =>
            {
                entity.HasKey(e => e.users_id);

                entity.HasIndex(e => e.users_username)
                #if NETFRAMEWORK
                    .HasName("IDX_ugp_users_usersname")
                #else
                    .HasDatabaseName("IDX_ugp_users_usersname")
                #endif
                    
                    .IsUnique();

                entity.Property(e => e.users_displayname)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.users_username)
                    .IsRequired()
                    .HasMaxLength(64)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_users2groups>(entity =>
            {
                entity.HasKey(e => new { e.users_id, e.groups_id });

                entity.Property(e => e.users2groups_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.groups)
                    .WithMany(p => p.ugp_users2groups)
                    .HasForeignKey(d => d.groups_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_users2groups_ugp_groups");

                entity.HasOne(d => d.users)
                    .WithMany(p => p.ugp_users2groups)
                    .HasForeignKey(d => d.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_users2groups_ugp_users");
            });

            modelBuilder.Entity<ugp_usersextraattributes>(entity =>
            {
                entity.HasKey(e => e.usersextraattributes_id);

                entity.Property(e => e.usersextraattributes_key)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.Property(e => e.usersextraattributes_value)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.users)
                    .WithMany(p => p.ugp_usersextraattributes)
                    .HasForeignKey(d => d.users_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_usersextraattributes_ugp_users");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
