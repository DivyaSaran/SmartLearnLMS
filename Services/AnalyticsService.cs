using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SmartLearnLMS.Data;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Services
{
    public class AnalyticsService
    {
        /// <summary>
        /// Identifies at-risk students based on:
        /// - Progress < 30%
        /// - Enrolled for more than 2 weeks
        /// - Active enrollment status
        /// </summary>
        public static List<StudentAtRiskDto> GetStudentsAtRisk()
        {
            using var db = new SmartLmsDbContext();

            var twoWeeksAgo = DateTime.Now.AddDays(-14);
            var atRiskStudents = new List<StudentAtRiskDto>();

            var atRiskEnrollments = db.Enrollment
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Where(e => e.ProgressPercent < 30
                    && e.EnrolledDate <= twoWeeksAgo
                    && e.Status == "Active")
                .ToList();

            // Group by student to get all struggling courses
            var groupedByStudent = atRiskEnrollments
                .GroupBy(e => e.Student)
                .ToList();

            foreach (var studentGroup in groupedByStudent)
            {
                var student = studentGroup.Key;
                var strugglingCourses = studentGroup
                    .Select(e => new CourseProgressDto
                    {
                        CourseId = e.Course.CourseId,
                        CourseName = e.Course.CourseName,
                        Progress = e.ProgressPercent,
                        EnrolledDate = e.EnrolledDate,
                        WeeksEnrolled = (int)Math.Floor((DateTime.Now - e.EnrolledDate).TotalDays / 7)
                    })
                    .OrderBy(c => c.Progress)
                    .ToList();

                atRiskStudents.Add(new StudentAtRiskDto
                {
                    StudentId = student.Id,
                    StudentName = student.name,
                    StudentUsername = student.username,
                    EmailID = student.email,
                    AverageProgress = (int)Math.Round(studentGroup.Average(e => e.ProgressPercent)),
                    StrugglingsCoursesCount = strugglingCourses.Count,
                    StrugglingCourses = strugglingCourses,
                    MostStrugglingSince = studentGroup.Min(e => e.EnrolledDate)
                });
            }

            return atRiskStudents.OrderBy(s => s.AverageProgress).ToList();
        }

        /// <summary>
        /// Calculates completion rates for all courses.
        /// Formula: (Completed enrollments / Total enrollments) * 100
        /// Results are ordered by completion rate (ascending) to identify problematic courses
        /// </summary>
        public static List<CourseCompletionRateDto> GetCourseCompletionRates()
        {
            using var db = new SmartLmsDbContext();

            var completionRates = db.Course
                .Include(c => c.Enrollments)
                .AsEnumerable() // Bring to memory since we need type filtering
                .Select(course => new CourseCompletionRateDto
                {
                    CourseId = course.CourseId,
                    CourseName = course.CourseName,
                    Category = course.Category,
                    InstructorId = course.InstructorId,
                    TotalEnrollments = course.Enrollments.Count,
                    CompletedEnrollments = course.Enrollments
                        .Count(e => e.Status == "Completed" && e.CompletionDate.HasValue),
                    ActiveEnrollments = course.Enrollments
                        .Count(e => e.Status == "Active"),
                    DroppedEnrollments = course.Enrollments
                        .Count(e => e.Status == "Dropped"),
                    CompletionRatePercent = course.Enrollments.Count > 0
                        ? Math.Round((double)course.Enrollments
                            .Count(e => e.Status == "Completed" && e.CompletionDate.HasValue)
                            / course.Enrollments.Count * 100, 2)
                        : 0,
                    LastEnrollmentDate = course.Enrollments.Any()
                        ? course.Enrollments.Max(e => e.EnrolledDate)
                        : (DateTime?)null
                })
                .OrderBy(c => c.CompletionRatePercent) // Lowest rates first (problematic courses)
                .ThenBy(c => c.CourseName)
                .ToList();

            return completionRates;
        }

        /// <summary>
        /// Gets detailed analytics for a specific course including enrollment breakdown
        /// </summary>
        public static CourseDetailedAnalyticsDto GetCourseDetailedAnalytics(int courseId)
        {
            using var db = new SmartLmsDbContext();

            var course = db.Course
                .Include(c => c.Enrollments)
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.CourseId == courseId);

            if (course == null)
                return null;

            var enrollments = course.Enrollments.ToList();

            return new CourseDetailedAnalyticsDto
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                Category = course.Category,
                InstructorName = course.Instructor?.name ?? "Unknown",
                TotalEnrollments = enrollments.Count,
                MaxCapacity = course.MaxSeats,
                CompletingPercentage = enrollments.Count > 0
                    ? Math.Round((double)enrollments.Count(e => e.Status == "Completed") / enrollments.Count * 100, 2)
                    : 0,
                AverageProgress = enrollments.Any() ? Math.Round(enrollments.Average(e => e.ProgressPercent), 2) : 0,
                AtRiskStudents = enrollments.Count(e => e.ProgressPercent < 30 && e.Status == "Active"),
                ProgressDistribution = GetProgressDistribution(enrollments)
            };
        }

        /// <summary>
        /// Helper method to categorize student progress into buckets
        /// </summary>
        private static Dictionary<string, int> GetProgressDistribution(List<Enrollment> enrollments)
        {
            return new Dictionary<string, int>
            {
                { "0-10%", enrollments.Count(e => e.ProgressPercent >= 0 && e.ProgressPercent < 10) },
                { "10-20%", enrollments.Count(e => e.ProgressPercent >= 10 && e.ProgressPercent < 20) },
                { "20-30%", enrollments.Count(e => e.ProgressPercent >= 20 && e.ProgressPercent < 30) },
                { "30-50%", enrollments.Count(e => e.ProgressPercent >= 30 && e.ProgressPercent < 50) },
                { "50-70%", enrollments.Count(e => e.ProgressPercent >= 50 && e.ProgressPercent < 70) },
                { "70-90%", enrollments.Count(e => e.ProgressPercent >= 70 && e.ProgressPercent < 90) },
                { "90-100%", enrollments.Count(e => e.ProgressPercent >= 90 && e.ProgressPercent <= 100) }
            };
        }
    }

    // DTOs for analytics results
    public class StudentAtRiskDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentUsername { get; set; }
        public string EmailID { get; set; }
        public int AverageProgress { get; set; }
        public int StrugglingsCoursesCount { get; set; }
        public List<CourseProgressDto> StrugglingCourses { get; set; }
        public DateTime MostStrugglingSince { get; set; }

        public override string ToString()
        {
            return $"\n📊 Student: {StudentName} ({StudentUsername})" +
                   $"\n   Email: {EmailID}" +
                   $"\n   Average Progress: {AverageProgress}%" +
                   $"\n   Struggling Courses: {StrugglingsCoursesCount}" +
                   $"\n   At Risk Since: {MostStrugglingSince:MMM dd, yyyy}";
        }
    }

    public class CourseProgressDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Progress { get; set; }
        public DateTime EnrolledDate { get; set; }
        public int WeeksEnrolled { get; set; }

        public override string ToString()
        {
            return $"   - {CourseName}: {Progress}% (enrolled {WeeksEnrolled} weeks ago)";
        }
    }

    public class CourseCompletionRateDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Category { get; set; }
        public int InstructorId { get; set; }
        public int TotalEnrollments { get; set; }
        public int CompletedEnrollments { get; set; }
        public int ActiveEnrollments { get; set; }
        public int DroppedEnrollments { get; set; }
        public double CompletionRatePercent { get; set; }
        public DateTime? LastEnrollmentDate { get; set; }

        public override string ToString()
        {
            return $"\n📈 {CourseName} ({Category})" +
                   $"\n   Completion Rate: {CompletionRatePercent:F2}%" +
                   $"\n   Total Enrollments: {TotalEnrollments} | Completed: {CompletedEnrollments} | Active: {ActiveEnrollments} | Dropped: {DroppedEnrollments}";
        }
    }

    public class CourseDetailedAnalyticsDto
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public string Category { get; set; }
        public string InstructorName { get; set; }
        public int TotalEnrollments { get; set; }
        public int MaxCapacity { get; set; }
        public double CompletingPercentage { get; set; }
        public double AverageProgress { get; set; }
        public int AtRiskStudents { get; set; }
        public Dictionary<string, int> ProgressDistribution { get; set; }
    }
}