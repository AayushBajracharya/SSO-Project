using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class SmsDbContext : DbContext
    {
        public SmsDbContext(DbContextOptions<SmsDbContext> options) : base(options) { }

        // ─── DbSets ───────────────────────────────────────────────────────────
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ─── Student ──────────────────────────────────────────────────────
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasIndex(s => s.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Students_Email");

                entity.Property(s => s.EnrolledAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(s => s.IsActive)
                    .HasDefaultValue(true);
            });

            // ─── Course ───────────────────────────────────────────────────────
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasIndex(c => c.CourseCode)
                    .IsUnique()
                    .HasDatabaseName("IX_Courses_CourseCode");
            });

            // ─── Enrollment ───────────────────────────────────────────────────
            modelBuilder.Entity<Enrollment>(entity =>
            {
                // A student can only enroll in a course once
                entity.HasIndex(e => new { e.StudentId, e.CourseId })
                    .IsUnique()
                    .HasDatabaseName("IX_Enrollments_StudentCourse");

                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Enrollments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ─── Attendance ───────────────────────────────────────────────────
            modelBuilder.Entity<Attendance>(entity =>
            {
                // One attendance record per student per course per day
                entity.HasIndex(a => new { a.StudentId, a.CourseId, a.Date })
                    .IsUnique()
                    .HasDatabaseName("IX_Attendance_StudentCourseDate");

                entity.HasOne(a => a.Student)
                    .WithMany(s => s.Attendances)
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.Course)
                    .WithMany(c => c.Attendances)
                    .HasForeignKey(a => a.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ─── Grade ────────────────────────────────────────────────────────────────
            modelBuilder.Entity<Grade>(entity =>
            {
                entity.Property(g => g.Mark)
                    .HasPrecision(5, 2);   

                entity.HasIndex(g => new { g.StudentId, g.CourseId })
                    .IsUnique()
                    .HasDatabaseName("IX_Grades_StudentCourse");

                entity.HasOne(g => g.Student)
                    .WithMany(s => s.Grades)
                    .HasForeignKey(g => g.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(g => g.Course)
                    .WithMany(c => c.Grades)
                    .HasForeignKey(g => g.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}