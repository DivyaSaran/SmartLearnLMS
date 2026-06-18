using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SmartLearnLMS.Data;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Services
{
    public class InstructorService
    {
        public record StudentProgressDto(int StudentId, string StudentName, int Progress, string Status, DateTime EnrolledDate);

        public record AtRiskCourseDto(int CourseId, string CourseName, int Progress, string Status, DateTime EnrolledDate);

        // Load all courses taught by instructor and show course stats + top 3 students
        public static void InstructorDashboard(int instructorId)
        {
            using var db = new SmartLmsDbContext();

            var courses = db.Course
                            .Where(c => c.InstructorId == instructorId)
                            .Include(c => c.Enrollments)
                                .ThenInclude(e => e.Student)
                            .ToList();

            if (!courses.Any())
            {
                Console.WriteLine($"No courses found for instructor id {instructorId}.");
                return;
            }

            Console.WriteLine($"\n===== Instructor {instructorId} Dashboard =====\n");

            foreach (var course in courses)
            {
                var enrollments = course.Enrollments ?? new List<Enrollment>();
                int enrollmentCount = enrollments.Count;
                int capacity = course.MaxSeats;
                double avgProgress = enrollmentCount > 0 ? enrollments.Average(e => e.ProgressPercent) : 0.0;

                Console.WriteLine($"\nCourse: {course.CourseName} (ID: {course.CourseId})");
                Console.WriteLine($" Enrollments: {enrollmentCount} / Capacity: {capacity}");
                Console.WriteLine($" Average student progress: {avgProgress:F2}%");

                var topStudents = enrollments
                                  .OrderByDescending(e => e.ProgressPercent)
                                  .ThenBy(e => e.EnrolledDate)
                                  .Take(3)
                                  .Select(e => new StudentProgressDto(
                                      e.Student?.Id ?? e.StudentId,
                                      e.Student != null ? (string.IsNullOrWhiteSpace(e.Student.name) ? e.Student.username : e.Student.name) : (e.Username ?? "Unknown"),
                                      e.ProgressPercent,
                                      e.Status,
                                      e.EnrolledDate))
                                  .ToList();

                if (!topStudents.Any())
                {
                    Console.WriteLine(" Top students: None");
                }
                else
                {
                    Console.WriteLine(" Top students:");
                    foreach (var s in topStudents)
                    {
                        Console.WriteLine($"  • {s.StudentName} | Progress: {s.Progress}% | Status: {s.Status} | Enrolled: {s.EnrolledDate:d}");
                    }
                }
            }
        }

        // Course analytics: enrollments, avg progress, completion/dropout rates, avg rating and progress distribution
        public static void GetCourseAnalytics(int courseId)
        {
            using var db = new SmartLmsDbContext();

            var course = db.Course
                           .Include(c => c.Enrollments)
                           .FirstOrDefault(c => c.CourseId == courseId);

            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return;
            }

            var enrollments = course.Enrollments ?? new List<Enrollment>();
            int total = enrollments.Count;
            double avgProgress = total > 0 ? enrollments.Average(e => e.ProgressPercent) : 0.0;
            int completedCount = enrollments.Count(e => string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase) || e.ProgressPercent >= 100);
            int droppedCount = enrollments.Count(e => string.Equals(e.Status, "Dropped", StringComparison.OrdinalIgnoreCase) ||
                                                      string.Equals(e.Status, "Withdrawn", StringComparison.OrdinalIgnoreCase));

            double completionRate = total > 0 ? (double)completedCount / total * 100.0 : 0.0;
            double dropoutRate = total > 0 ? (double)droppedCount / total * 100.0 : 0.0;

            var ratings = db.CourseRatings.Where(r => r.courseId == courseId).ToList();
            double avgRating = ratings.Any() ? ratings.Average(r => r.rating) : 0.0;

            // progress distribution buckets
            int bucket0_25 = enrollments.Count(e => e.ProgressPercent >= 0 && e.ProgressPercent < 25);
            int bucket25_75 = enrollments.Count(e => e.ProgressPercent >= 25 && e.ProgressPercent < 75);
            int bucket75_100 = enrollments.Count(e => e.ProgressPercent >= 75 && e.ProgressPercent <= 100);

            Console.WriteLine($"\n=== Analytics for Course: {course.CourseName} (ID: {course.CourseId}) ===");
            Console.WriteLine($" Total enrollments: {total}");
            Console.WriteLine($" Average progress: {avgProgress:F2}%");
            Console.WriteLine($" Completion rate: {completionRate:F2}%");
            Console.WriteLine($" Dropout rate: {dropoutRate:F2}%");
            Console.WriteLine($" Average rating: {avgRating:F2} ({ratings.Count} ratings)");
            Console.WriteLine(" Progress distribution:");
            Console.WriteLine($"  0-24%:   {bucket0_25}");
            Console.WriteLine($"  25-74%:  {bucket25_75}");
            Console.WriteLine($"  75-100%: {bucket75_100}");
        }

        // Return top N students in a course ranked by progress
        public static List<StudentProgressDto> GetTopStudentsInCourse(int courseId, int topN)
        {
            using var db = new SmartLmsDbContext();

            var top = db.Enrollment
                        .Where(e => e.CourseId == courseId)
                        .Include(e => e.Student)
                        .OrderByDescending(e => e.ProgressPercent)
                        .ThenBy(e => e.EnrolledDate)
                        .Take(topN)
                        .AsEnumerable()
                        .Select(e => new StudentProgressDto(
                            e.Student?.Id ?? e.StudentId,
                            e.Student != null ? (string.IsNullOrWhiteSpace(e.Student.name) ? e.Student.username : e.Student.name) : (e.Username ?? "Unknown"),
                            e.ProgressPercent,
                            e.Status,
                            e.EnrolledDate))
                        .ToList();

            return top;
        }

        // Find students across all instructor's courses who are at risk and group by student
        public static Dictionary<int, List<AtRiskCourseDto>> GetStudentsAtRisk(int instructorId, int thresholdPercent = 30, int enrolledDaysAgo = 14)
        {
            using var db = new SmartLmsDbContext();

            var cutoff = DateTime.Now.AddDays(-enrolledDaysAgo);

            var courses = db.Course
                            .Where(c => c.InstructorId == instructorId)
                            .Select(c => new { c.CourseId, c.CourseName })
                            .ToList();

            var courseIds = courses.Select(c => c.CourseId).ToList();

            var atRiskEnrollments = db.Enrollment
                                     .Where(e => courseIds.Contains(e.CourseId)
                                                 && e.ProgressPercent < thresholdPercent
                                                 && !(string.Equals(e.Status, "Completed", StringComparison.OrdinalIgnoreCase))
                                                 && e.EnrolledDate <= cutoff)
                                     .Include(e => e.Student)
                                     .ToList();

            var grouped = atRiskEnrollments
                          .GroupBy(e => e.StudentId)
                          .ToDictionary(
                              g => g.Key,
                              g => g.Select(e => new AtRiskCourseDto(e.CourseId,
                                                                     courses.FirstOrDefault(c => c.CourseId == e.CourseId)?.CourseName ?? "Unknown",
                                                                     e.ProgressPercent,
                                                                     e.Status,
                                                                     e.EnrolledDate))
                                    .ToList());

            return grouped;
        }
    }
}
