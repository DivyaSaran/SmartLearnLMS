using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SmartLearnLMS.Data;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Services
{
    public class EnrollmentService
    {
        public record MonthlyEnrollmentDto(int Year, int Month, int Count);

        public static bool EnrollStudent(int studentId, int courseId)
        {
            using var db = new SmartLmsDbContext();

            var student = db.Users.OfType<Student>().FirstOrDefault(s => s.Id == studentId);
            if (student == null)
            {
                Console.WriteLine($"Student with id {studentId} not found.");
                return false;
            }

            var course = db.Course.Include(c => c.Enrollments).FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                Console.WriteLine($"Course with id {courseId} not found.");
                return false;
            }

            var existing = db.Enrollment.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId
                                                            && !e.Status.Equals("Dropped", StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                Console.WriteLine("Student is already enrolled in this course.");
                return false;
            }

            if (course.CurrentEnrollments >= course.MaxSeats)
            {
                Console.WriteLine($"Course '{course.CourseName}' is full (capacity {course.MaxSeats}).");
                return false;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                Username = student.username, // Maintain consistency between DB models and legacy strings
                EnrolledDate = DateTime.Now,
                ProgressPercent = 0,
                Status = "Active"
            };

            db.Enrollment.Add(enrollment);
            course.CurrentEnrollments += 1;
            db.SaveChanges();

            Console.WriteLine($"Student '{student.username}' successfully enrolled into course '{course.CourseName}'.");
            return true;
        }

        public static bool DropCourse(int studentId, int courseId)
        {
            using var db = new SmartLmsDbContext();

            var enrollment = db.Enrollment.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId
                                                            && !e.Status.Equals("Dropped", StringComparison.OrdinalIgnoreCase));
            if (enrollment == null)
            {
                Console.WriteLine("Enrollment not found or already dropped.");
                return false;
            }

            enrollment.Status = "Dropped";

            var course = db.Course.FirstOrDefault(c => c.CourseId == courseId);
            if (course != null)
            {
                course.CurrentEnrollments = Math.Max(0, course.CurrentEnrollments - 1);
            }

            db.SaveChanges();
            Console.WriteLine($"Enrollment for student id {studentId} in course id {courseId} marked as Dropped.");
            return true;
        }

        public static bool MarkAsCompleted(int enrollmentId)
        {
            using var db = new SmartLmsDbContext();

            var enrollment = db.Enrollment.Include(e => e.Student).FirstOrDefault(e => e.EnrollmentId == enrollmentId);
            if (enrollment == null)
            {
                Console.WriteLine($"Enrollment {enrollmentId} not found.");
                return false;
            }

            enrollment.Status = "Completed";
            enrollment.ProgressPercent = 100;
            enrollment.CompletionDate = DateTime.Now;
            db.SaveChanges();

            var studentId = enrollment.StudentId;
            var studentEnrollments = db.Enrollment.Where(e => e.StudentId == studentId && !e.Status.Equals("Dropped", StringComparison.OrdinalIgnoreCase)).ToList();
            double average = studentEnrollments.Any() ? studentEnrollments.Average(e => e.ProgressPercent) : 0.0;

            var student = db.Users.OfType<Student>().FirstOrDefault(s => s.Id == studentId);
            if (student != null)
            {
                student.ProgressPercentage = average;
                db.SaveChanges();
            }

            Console.WriteLine($"Enrollment {enrollmentId} marked as Completed. Student overall progress updated to {average:F2}%.");
            return true;
        }

        public static List<MonthlyEnrollmentDto> GetEnrollmentTrends(int? year = null)
        {
            using var db = new SmartLmsDbContext();
            var query = db.Enrollment.AsQueryable();

            if (year.HasValue)
            {
                query = query.Where(e => e.EnrolledDate.Year == year.Value);
            }

            return query.GroupBy(e => new { e.EnrolledDate.Year, e.EnrolledDate.Month })
                        .Select(g => new MonthlyEnrollmentDto(g.Key.Year, g.Key.Month, g.Count()))
                        .OrderBy(d => d.Year).ThenBy(d => d.Month)
                        .ToList();
        }

        public static List<Enrollment> GetEnrollmentsForStudent(int studentId)
        {
            using var db = new SmartLmsDbContext();
            return db.Enrollment
                     .Where(e => e.StudentId == studentId)
                     .Include(e => e.Course).ThenInclude(c => c.Instructor)
                     .Include(e => e.Student)
                     .OrderByDescending(e => e.EnrolledDate)
                     .ToList();
        }

        public static List<Enrollment> GetEnrollmentsForInstructor(int instructorId)
        {
            using var db = new SmartLmsDbContext();
            return db.Enrollment
                     .Include(e => e.Course).ThenInclude(c => c.Instructor)
                     .Include(e => e.Student)
                     .Where(e => e.Course != null && e.Course.InstructorId == instructorId)
                     .OrderBy(e => e.CourseId)
                     .ThenByDescending(e => e.EnrolledDate)
                     .ToList();
        }

        public static void CheckEnrolledCoursesProgress(int studentId)
        {
            var enrollments = GetEnrollmentsForStudent(studentId);
            if (enrollments == null || !enrollments.Any())
            {
                Console.WriteLine("\nNo enrollments yet. Please browse courses and enroll in courses of your interest.");
                return;
            }

            Console.WriteLine("\nEnrolled courses and progress:");
            foreach (var e in enrollments)
            {
                var instrName = e.Course?.Instructor != null
                    ? (string.IsNullOrWhiteSpace(e.Course.Instructor.name) ? e.Course.Instructor.username : e.Course.Instructor.name)
                    : "Unknown";
                Console.WriteLine($"Course: {e.Course?.CourseName ?? "Unknown"} | Progress: {e.ProgressPercent}% | Status: {e.Status} | Instructor: {instrName}");
            }
        }

        public static void MarkCourseProgress(int studentId)
        {
            var enrollments = GetEnrollmentsForStudent(studentId);
            if (enrollments == null || !enrollments.Any())
            {
                Console.WriteLine("\nYou have no enrolled courses.");
                return;
            }

            Console.WriteLine("\nYour enrolled courses:");
            foreach (var e in enrollments)
            {
                Console.WriteLine($"ID: {e.CourseId} - {e.Course?.CourseName ?? "Unknown"} | Progress: {e.ProgressPercent}% | Status: {e.Status}");
            }

            Console.WriteLine("\nEnter the course ID you want to mark progress for: ");
            if (!int.TryParse(Console.ReadLine(), out int courseId))
            {
                Console.WriteLine("Invalid course id.");
                return;
            }

            using var db = new SmartLmsDbContext();
            var enrollment = db.Enrollment.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId
                                                            && !e.Status.Equals("Dropped", StringComparison.OrdinalIgnoreCase));
            if (enrollment == null)
            {
                Console.WriteLine("You are not enrolled in that course.");
                return;
            }

            Console.WriteLine($"\nCurrent progress is: {enrollment.ProgressPercent}.\nEnter the new progress percentage: ");
            if (int.TryParse(Console.ReadLine(), out int newProgress))
            {
                enrollment.ProgressPercent = Math.Clamp(newProgress, 0, 100);
                if (enrollment.ProgressPercent >= 100)
                {
                    enrollment.Status = "Completed";
                    enrollment.CompletionDate = DateTime.Now;
                }

                db.SaveChanges();

                var studentEnrollments = db.Enrollment.Where(e => e.StudentId == studentId && !e.Status.Equals("Dropped", StringComparison.OrdinalIgnoreCase)).ToList();
                double average = studentEnrollments.Any() ? studentEnrollments.Average(e => e.ProgressPercent) : 0.0;

                var student = db.Users.OfType<Student>().FirstOrDefault(s => s.Id == studentId);
                if (student != null)
                {
                    student.ProgressPercentage = average;
                    db.SaveChanges();
                }

                Console.WriteLine("\nProgress updated successfully.");
            }
            else
            {
                Console.WriteLine("Invalid progress value.");
            }
        }
    }
}