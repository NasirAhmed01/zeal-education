using Microsoft.EntityFrameworkCore;
using ZealEducationManager.Models;

namespace ZealEducationManager.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<FeePayment> FeePayments { get; set; }
        public DbSet<Fine> Fines { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<ExamResult> ExamResults { get; set; }
        public DbSet<Enquiry> Enquiries { get; set; }
        public DbSet<Attendance> Attendance { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.Role).HasMaxLength(20);
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasIndex(e => e.CourseCode).IsUnique();
                entity.Property(e => e.CourseFees).HasPrecision(10, 2);
            });

            modelBuilder.Entity<Faculty>(entity =>
            {
                entity.ToTable("Faculty");
                entity.HasIndex(e => e.FacultyCode).IsUnique();
                entity.Property(e => e.Salary).HasPrecision(10, 2);
                
                entity.HasOne(f => f.User)
                    .WithOne(u => u.Faculty)
                    .HasForeignKey<Faculty>(f => f.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Batch>(entity =>
            {
                entity.HasIndex(e => e.BatchCode).IsUnique();
                
                entity.HasOne(b => b.Course)
                    .WithMany(c => c.Batches)
                    .HasForeignKey(b => b.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(b => b.Faculty)
                    .WithMany(f => f.Batches)
                    .HasForeignKey(b => b.FacultyId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Candidate>(entity =>
            {
                entity.HasIndex(e => e.RegistrationNo).IsUnique();
                
                entity.HasOne(c => c.Batch)
                    .WithMany(b => b.Candidates)
                    .HasForeignKey(c => c.BatchId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(c => c.User)
                    .WithOne(u => u.Candidate)
                    .HasForeignKey<Candidate>(c => c.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<FeePayment>(entity =>
            {
                entity.Property(e => e.TotalFees).HasPrecision(10, 2);
                entity.Property(e => e.AmountPaid).HasPrecision(10, 2);
                entity.Property(e => e.BalanceAmount).HasPrecision(10, 2);
                entity.Property(e => e.Discount).HasPrecision(10, 2);
                
                entity.HasOne(fp => fp.Candidate)
                    .WithMany(c => c.FeePayments)
                    .HasForeignKey(fp => fp.CandidateId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Fine>(entity =>
            {
                entity.Property(e => e.FineAmount).HasPrecision(10, 2);
                
                entity.HasOne(f => f.Candidate)
                    .WithMany(c => c.Fines)
                    .HasForeignKey(f => f.CandidateId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Exam>(entity =>
            {
                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Exams)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Batch)
                    .WithMany(b => b.Exams)
                    .HasForeignKey(e => e.BatchId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ExamResult>(entity =>
            {
                entity.Property(e => e.MarksObtained).HasPrecision(5, 2);
                
                entity.HasOne(er => er.Exam)
                    .WithMany(e => e.ExamResults)
                    .HasForeignKey(er => er.ExamId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(er => er.Candidate)
                    .WithMany(c => c.ExamResults)
                    .HasForeignKey(er => er.CandidateId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Enquiry>(entity =>
            {
                entity.HasIndex(e => e.EnquiryNo).IsUnique();
                
                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enquiries)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(e => e.AssignedUser)
                    .WithMany()
                    .HasForeignKey(e => e.AssignedTo)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Seed data is handled by DbInitializer.cs instead
        }
    }
}
