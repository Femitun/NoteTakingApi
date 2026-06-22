using System;
using Microsoft.EntityFrameworkCore;
using NoteTakingAPI.Entities;

namespace NoteTakingAPI.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Note> Notes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<NoteShares> NoteShares { get; set; }
        public DbSet<NoteAttachments> NoteAttachments { get; set; }
        public DbSet<NoteImages> NoteImages { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure relationships and constraints if needed
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            modelBuilder.Entity<Note>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notes)
                .HasForeignKey(n => n.UserId);
            modelBuilder.Entity<Note>()
                .HasOne(n => n.Category)
                .WithMany(c => c.Notes)
                .HasForeignKey(n => n.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<Category>()
                .HasOne(c => c.User)
                .WithMany(u => u.Categories)
                .HasForeignKey(c => c.UserId);
            modelBuilder.Entity<NoteShares>()
                .HasOne(ns => ns.Note)
                .WithMany(n => n.NoteShares)
                .HasForeignKey(ns => ns.NoteId);
            modelBuilder.Entity<NoteShares>()
                .HasOne(ns => ns.TargetUser)
                .WithMany(u => u.SharedNotes)
                .HasForeignKey(ns => ns.TargetUserId);
            modelBuilder.Entity<NoteAttachments>()
                .HasOne(na => na.Note)
                .WithMany(n => n.NoteAttachments)
                .HasForeignKey(na => na.NoteId);
            modelBuilder.Entity<NoteImages>()
                .HasOne(ni => ni.Note)
                .WithMany(n => n.NoteImages)
                .HasForeignKey(ni => ni.NoteId);
        }
    }
}