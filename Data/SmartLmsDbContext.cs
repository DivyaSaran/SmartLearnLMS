using Microsoft.EntityFrameworkCore;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Data
{
    public class SmartLmsDbContext : DbContext
    {
        public DbSet<Users> Users { get; set; }
        public DbSet<Course> Course { get; set; }
        public DbSet<Enrollment> Enrollment { get; set; }
        public DbSet<CourseRatings> CourseRatings { get; set; }


        public DbSet<CourseModules> CourseModules { get; set; }
        public DbSet<Lessons> Lessons { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=localhost\SQLEXPRESS; Database=SmartLearn; Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {            

            modelBuilder.Entity<Course>()
                .HasDiscriminator<string>(c => c.CourseType)
                .HasValue<OnlineCourse>("ONLINE")
                .HasValue<HybridCourse>("HYBRID")
                .HasValue<InPersonCourse>("INPERSON");

            modelBuilder.Entity<Users>()
               .HasDiscriminator<string>(u => u.userType)
               .HasValue<Student>("STUDENT")
               .HasValue<Instructor>("INSTRUCTOR")
               .HasValue<Admin>("ADMIN");

            modelBuilder.Entity<Instructor>()
                .HasMany(i => i.Courses)
                .WithOne(c => c.Instructor)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasMany(s => s.Enrollments)
                .WithOne(c => c.Student)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Course>()
                .HasMany(c => c.Enrollments)
                .WithOne(e => e.Course)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Course>()
                .HasMany(c => c.Modules) 
                .WithOne(m => m.Course)
                .HasForeignKey(m => m.CourseID)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CourseModules>()
                .HasMany(m => m.Lessons)
                .WithOne(l => l.Module)
                .HasForeignKey(l => l.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);



            
            modelBuilder.Entity<Course>().ToTable("Courses");
            modelBuilder.Entity<Enrollment>().ToTable("Enrollments");
            modelBuilder.Entity<CourseRatings>().ToTable("CourseRatings");
            modelBuilder.Entity<CourseModules>().ToTable("CourseModules");
            modelBuilder.Entity<Lessons>().ToTable("Lessons");
            modelBuilder.Entity<Users>().ToTable("Users");
            
        }
    }
}
