using HostelManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace HostelManagementSystem.Data
{
    public class HostelContext : DbContext
    {
        public HostelContext(DbContextOptions<HostelContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Hostel> Hostels { get; set; }
        public DbSet<Visitor> Visitors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Student
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Email).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Contact).HasMaxLength(15);

                entity.HasOne<Room>()
                      .WithMany()
                      .HasForeignKey(s => s.RoomId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Room
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(r => r.RoomId);
                entity.Property(r => r.RoomNumber).IsRequired().HasMaxLength(10);
                entity.Property(r => r.Type).HasMaxLength(20);
                entity.Property(r => r.Status).HasMaxLength(20);

                entity.HasOne<Hostel>()
                      .WithMany()
                      .HasForeignKey(r => r.HostelId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Booking
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(b => b.BookingId);
                entity.Property(b => b.BookingDate).IsRequired();

                entity.HasOne<Student>()
                      .WithMany()
                      .HasForeignKey(b => b.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Room>()
                      .WithMany()
                      .HasForeignKey(b => b.RoomId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Staff
            modelBuilder.Entity<Staff>(entity =>
            {
                entity.HasKey(s => s.StaffId);
                entity.Property(s => s.Name).IsRequired().HasMaxLength(100);
                entity.Property(s => s.Role).HasMaxLength(50);
                entity.Property(s => s.Contact).HasMaxLength(15);
            });

            // Payment
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.PaymentId);
                entity.Property(p => p.Amount).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(p => p.PaymentDate).IsRequired();
                entity.Property(p => p.Status).HasMaxLength(20);

                entity.HasOne<Student>()
                      .WithMany()
                      .HasForeignKey(p => p.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Hostel
            modelBuilder.Entity<Hostel>(entity =>
            {
                entity.HasKey(h => h.HostelId);
                entity.Property(h => h.Name).IsRequired().HasMaxLength(100);
                entity.Property(h => h.Location).HasMaxLength(200);
            });

            // Visitor
            modelBuilder.Entity<Visitor>(entity =>
            {
                entity.HasKey(v => v.VisitorId);
                entity.Property(v => v.Name).IsRequired().HasMaxLength(100);
                entity.Property(v => v.Purpose).HasMaxLength(200);

                entity.HasOne<Student>()
                      .WithMany()
                      .HasForeignKey(v => v.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
