using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartLearnLMS.Data;
using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SmartLearnLMS.Services
{

    /// <summary>
    /// Delete the existing migrations folder, carete again and update it
    /// 
    /// </summary>
    public class StudentService
    {
        // Regoster a student 
        public Student RegisterStudent(string name, string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("username required", nameof(username));
            username = username.ToLowerInvariant();

            var student = new Student(name, username, password, email);

            using (var db = new SmartLmsDbContext())
            {
                // check if student is existing by username or email
                if (db.Users.Any(u => u.username == username || u.email == email))
                    throw new InvalidOperationException("A user with same username or email already exists.");

                db.Users.Add(student);
                db.SaveChanges();
            }

            return student;
        }

        public bool LoginStudent(string username, string password)
        {
            using (var db = new SmartLmsDbContext())
            {
                var user = db.Users.OfType<Student>().FirstOrDefault(u => u.username == username.ToLowerInvariant());
                if (user == null) return false;
                if (user.password != password) return false;
                user.lastLoginDate = DateTime.Now;
                db.SaveChanges();
                return true;
            }
        }

        public List<Student> GetAllStudents()
        {
            using (var db = new SmartLmsDbContext())
            {
                return db.Users.OfType<Student>().ToList();
            }
        }

        public Student FindStudentById(int id)
        {
            using (var db = new SmartLmsDbContext())
            {
                return db.Users.OfType<Student>().FirstOrDefault(s => s.Id == id);
            }
        }

        public static void AddStudentEFCore(string name,string username, string email)
        {
            using (var db = new SmartLmsDbContext())
            {
                var newStudent = new Student(name, username,"hashpass",email)
                {                      
                    ProgressPercentage = 0                    
                };

                db.Users.Add(newStudent); 
                db.SaveChanges(); 
                Console.WriteLine($"✓ Student {username} added with ID: {newStudent.Id}");
            }
        }

        public static void DeleteStudent(int studentId) 
        { 
            using (var db = new SmartLmsDbContext()) 
            { 
                var student = db.Users.OfType<Student>().FirstOrDefault(s => s.Id == studentId); 
                if (student != null) { 
                    db.Users.Remove(student); 
                    db.SaveChanges(); 
                    Console.WriteLine("✓ Student deleted!"); 
                }
            }
        }

        public static void ShowStudentWithCourses(int studentId)
        {
            using (var db = new SmartLmsDbContext())
            {
                var student = db.Users
                    .OfType<Student>()
                    .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)   // include the Course navigation
                    .FirstOrDefault(s => s.Id == studentId); // materialize after Include

                if (student != null)
                {
                    Console.WriteLine($"\n {student.username}'s Courses:"); 
                    Console.WriteLine("─────────────────────────────────"); 
                    foreach (var enrollment in student.Enrollments) 
                    {
                        Console.WriteLine($" {enrollment.Course.CourseName}"); 
                        Console.WriteLine($" Progress: {enrollment.ProgressPercent}%"); 
                        Console.WriteLine($" Status: {enrollment.Status}"); 
                    }
                }
            }
        }

        public static void ShowCourseWithStudents(int courseId) 
        {
            using (var db = new SmartLmsDbContext()) 
            {
                var course = db.Course
                    .Include(c => c.Enrollments)
                        .ThenInclude(e => e.Student)
                    .FirstOrDefault(c => c.CourseId == courseId);

                if (course == null) return;

                Console.WriteLine($"\n Students in {course.CourseName}:"); 
                
                foreach (var enrollment in course.Enrollments) 
                {
                    // use the actual username property name
                    Console.WriteLine($" • {enrollment.Student.username} - {enrollment.ProgressPercent}% complete"); 
                }
            }
        }

        public static void StudentDashboard(int studentId)
        {
            using (var db = new SmartLmsDbContext())
            {
                var student = db.Users
                                .OfType<Student>()
                                .Include(s => s.Enrollments)
                                    .ThenInclude(e => e.Course)
                                        .ThenInclude(c => c.Instructor)
                                .FirstOrDefault(s => s.Id == studentId);

                if (student == null)
                {
                    Console.WriteLine($"Student with ID {studentId} not found.");
                    return;
                }

                var enrollments = student.Enrollments ?? new List<Enrollment>();

                Console.WriteLine($"\n===== Dashboard for {student.username} =====");
                Console.WriteLine("Enrolled Courses:");
                Console.WriteLine("─────────────────────────────────");

                if (!enrollments.Any())
                {
                    Console.WriteLine(" No enrolled courses found.");
                }
                else
                {
                    foreach (var enrollment in enrollments)
                    {
                        var course = enrollment.Course;
                        var instructor = course?.Instructor;
                        var instructorName = instructor != null
                            ? (string.IsNullOrWhiteSpace(instructor.name) ? instructor.username : instructor.name)
                            : "Unknown Instructor";

                        Console.WriteLine($" • {course?.CourseName ?? "Unknown Course"}");
                        Console.WriteLine($"    Progress: {enrollment.ProgressPercent}%");
                        Console.WriteLine($"    Status:   {enrollment.Status}");
                        Console.WriteLine($"    Instructor: {instructorName}");
                    }

                    int totalCourses = enrollments.Count;
                    int completedCourses = enrollments.Count(e =>
                        string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase) || e.ProgressPercent >= 100);
                    double averageProgress = enrollments.Any()
                        ? enrollments.Average(e => (double)e.ProgressPercent)
                        : 0.0;

                    Console.WriteLine("\nSummary:");
                    Console.WriteLine($" Total courses:    {totalCourses}");
                    Console.WriteLine($" Completed:        {completedCourses}");
                    Console.WriteLine($" Average progress: {averageProgress:F2}%");
                }
            }
        }

        // Returns completed enrollments (includes course + completion date)
        public static List<Enrollment> GetStudentCompletedCourses(int studentId)
        {
            using (var db = new SmartLmsDbContext())
            {
                return db.Enrollment
                         .Include(e => e.Course)
                         .Where(e => e.StudentId == studentId &&
                                     string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase))
                         .OrderByDescending(e => e.CompletionDate ?? DateTime.MinValue)
                         .ToList();
            }
        }

        // Update progress for a specific enrollment; set Completed + CompletionDate when progress reaches 100%
        public static bool UpdateCourseProgress(int studentId, int courseId, double newProgress)
        {
            using (var db = new SmartLmsDbContext())
            {
                var enrollment = db.Enrollment
                                   .Include(e => e.Course)
                                   .FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);

                if (enrollment == null) return false;

                var clamped = Math.Clamp((int)Math.Round(newProgress), 0, 100);
                enrollment.ProgressPercent = clamped;

                if (clamped >= 100)
                {
                    enrollment.Status = "Completed";
                    enrollment.CompletionDate = DateTime.Now;
                }

                db.SaveChanges();
                return true;
            }
        }

        // Returns enrollments where student is at-risk: active, progress < 30%, enrolled > 2 weeks ago
        public static List<Enrollment> GetStudentAtRiskCourses(int studentId)
        {
            using (var db = new SmartLmsDbContext())
            {
                var cutoff = DateTime.Now.AddDays(-14);

                return db.Enrollment
                         .Include(e => e.Course)
                         .Where(e => e.StudentId == studentId
                                     && !string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase)
                                     && e.ProgressPercent < 30
                                     && e.EnrolledDate <= cutoff)
                         .ToList();
            }
        }

    }
}
