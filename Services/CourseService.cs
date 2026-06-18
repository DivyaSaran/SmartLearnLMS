using Microsoft.EntityFrameworkCore;
using SmartLearnLMS.Data;
using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartLearnLMS.Services
{
    public static class CourseService
    {
        public static List<Course> coursesList = new List<Course>();

        public static void browseAllCourses()
        {
            var dbCourses = GetAllCoursesFromDb();
            if (dbCourses.Any())
            {
                foreach (var course in dbCourses)
                {
                    Console.WriteLine(course.ToString());
                }
                return;
            }

            foreach (var course in coursesList)
            {
                Console.WriteLine(course.ToString());
            }
        }

        public static List<Course> GetAllCoursesFromDb()
        {
            using var db = new SmartLmsDbContext();
            return db.Course.Include(c => c.Instructor).ToList();
        }

        public static void createNewCourse()
        {
            using var db = new SmartLmsDbContext();

            Console.WriteLine("Select Course Type:\n1. Online\n2. Hybrid\n3. In-Person");
            var typeInput = Console.ReadLine();

            Console.WriteLine("Enter Course Name:");
            var coursename = Console.ReadLine();
            Console.WriteLine("Enter Course Category:");
            var coursecategory = Console.ReadLine();
            Console.WriteLine("Enter Course Description:");
            var description = Console.ReadLine();
            Console.WriteLine("Enter Instructor ID:");
            if (!int.TryParse(Console.ReadLine(), out int instructorId))
            {
                Console.WriteLine("Invalid Instructor ID. Aborting creation.");
                return;
            }

            Course newCourse = typeInput switch
            {
                "2" => new HybridCourse { CourseName = coursename, Category = coursecategory, Description = description, InstructorId = instructorId },
                "3" => new InPersonCourse { CourseName = coursename, Category = coursecategory, Description = description, InstructorId = instructorId },
                _ => new OnlineCourse { CourseName = coursename, Category = coursecategory, Description = description, InstructorId = instructorId }
            };

            db.Course.Add(newCourse);
            db.SaveChanges();

            Console.WriteLine($"Course '{newCourse.CourseName}' successfully created with ID {newCourse.CourseId}.");
        }

        public static Course? GetCourseById(int id)
        {
            using var db = new SmartLmsDbContext();
            return db.Course
                     .Include(c => c.Instructor)
                     .Include(c => c.Modules).ThenInclude(m => m.Lessons)
                     .Include(c => c.Enrollments).ThenInclude(e => e.Student)
                     .FirstOrDefault(c => c.CourseId == id);
        }

        public static void BrowseAndEnrollInteractive(int studentId)
        {
            while (true)
            {
                Console.WriteLine("\n--- Courses ---");
                browseAllCourses();

                Console.WriteLine("\nEnter Course Id to view details (or 'Q' to quit):");
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Equals("Q", StringComparison.OrdinalIgnoreCase)) break;

                if (!int.TryParse(input, out int courseId))
                {
                    Console.WriteLine("Invalid entry. Please enter a valid numerical ID.");
                    continue;
                }

                var course = GetCourseById(courseId);
                if (course == null)
                {
                    Console.WriteLine("Course not found.");
                    continue;
                }

                Console.WriteLine($"\nTitle: {course.CourseName}\nDescription: {course.Description}\nCategory: {course.Category}");
                Console.WriteLine("Press 'E' to enroll, or any other key to go back.");
                var interactionInput = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(interactionInput) && interactionInput.Equals("E", StringComparison.OrdinalIgnoreCase))
                {
                    // Triggers your target Enrollment logic
                    EnrollmentService.EnrollStudent(studentId, courseId);
                }
            }
        }

        // DTO used by analytics / popular list
        public record CourseSummaryDto(int CourseId, string CourseName, string InstructorName, string Category, int EnrollmentCount, double AverageRating);

        // SearchCourses: filter by keyword (title/description) and optional category / difficulty.
        // 'difficulty' is not a first-class property in the model; treat it as an optional token searched in Description.
        public static List<Course> SearchCourses(string keyword, string? category = null, string? difficulty = null)
        {
            using var db = new SmartLmsDbContext();

            var q = db.Course
                      .Include(c => c.Instructor)
                      .Include(c => c.Enrollments)
                      .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim();
                q = q.Where(c => (c.CourseName != null && EF.Functions.Like(c.CourseName, $"%{k}%"))
                              || (c.Description != null && EF.Functions.Like(c.Description, $"%{k}%")));
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                var cat = category.Trim();
                q = q.Where(c => c.Category != null && c.Category.Equals(cat, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(difficulty))
            {
                var diff = difficulty.Trim();
                // fallback: search difficulty token inside Description
                q = q.Where(c => c.Description != null && EF.Functions.Like(c.Description, $"%{diff}%"));
            }

            return q.ToList();
        }

        // Return top N courses by enrollment count, include instructor and average rating
        public static List<CourseSummaryDto> GetPopularCourses(int topN)
        {
            using var db = new SmartLmsDbContext();

            var query = db.Course
                          .Include(c => c.Instructor)
                          .Include(c => c.Enrollments)
                          .Select(c => new
                          {
                              Course = c,
                              EnrollmentCount = c.Enrollments.Count
                          })
                          .OrderByDescending(x => x.EnrollmentCount)
                          .Take(topN)
                          .ToList();

            var result = query.Select(x =>
            {
                var avgRating = db.CourseRatings.Where(r => r.courseId == x.Course.CourseId).Any()
                              ? db.CourseRatings.Where(r => r.courseId == x.Course.CourseId).Average(r => r.rating)
                              : (x.Course.Ratings != null && x.Course.Ratings.Any() ? x.Course.Ratings.Average() : 0.0);

                var instructorName = x.Course.Instructor != null
                                     ? (string.IsNullOrWhiteSpace(x.Course.Instructor.name) ? x.Course.Instructor.username : x.Course.Instructor.name)
                                     : "Unassigned";

                return new CourseSummaryDto(
                    x.Course.CourseId,
                    x.Course.CourseName,
                    instructorName,
                    x.Course.Category,
                    x.EnrollmentCount,
                    avgRating
                );
            }).ToList();

            return result;
        }

        // Load course with instructor, modules, lessons, enrollments, students, and ratings
        public static Course? GetCourseWithFullDetails(int courseId)
        {
            using var db = new SmartLmsDbContext();

            var course = db.Course
                           .Include(c => c.Instructor)
                           .Include(c => c.Modules)
                                .ThenInclude(m => m.Lessons)
                           .Include(c => c.Enrollments)
                                .ThenInclude(e => e.Student)
                           .FirstOrDefault(c => c.CourseId == courseId);

            if (course == null) return null;

            // load ratings separately
            var ratings = db.CourseRatings.Where(r => r.courseId == courseId).ToList();

            // Display structure (console output)
            Console.WriteLine($"\nCourse: {course.CourseName} (ID: {course.CourseId})");
            Console.WriteLine($" Category: {course.Category}");
            Console.WriteLine($" Instructor: {(course.Instructor != null ? course.Instructor.username : "Unassigned")}");
            Console.WriteLine($" Description: {course.Description}");
            Console.WriteLine($"\nModules ({course.Modules.Count}):");
            foreach (var module in course.Modules.OrderBy(m => m.OrderIndex))
            {
                Console.WriteLine($" - Module: {module.Title} (Duration: {module.DurationHours}h)");
                foreach (var lesson in module.Lessons.OrderBy(l => l.OrderIndex))
                {
                    Console.WriteLine($"    * Lesson: {lesson.Title} (Duration: {lesson.DurationHours}h)");
                }
            }

            Console.WriteLine($"\nEnrollments ({course.Enrollments.Count}):");
            foreach (var e in course.Enrollments)
            {
                var studentName = e.Student != null ? (string.IsNullOrWhiteSpace(e.Student.name) ? e.Student.username : e.Student.name) : (e.Username ?? "Unknown");
                Console.WriteLine($" - {studentName} | Progress: {e.ProgressPercent}% | Status: {e.Status} | Enrolled: {e.EnrolledDate:d}");
            }

            Console.WriteLine($"\nRatings ({ratings.Count}):");
            foreach (var r in ratings)
            {
                Console.WriteLine($" - StudentId:{r.studentId} | Rating:{r.rating} | Date:{r.ratedDate:d} | Review:{r.review}");
            }

            return course;
        }

        // Recommend courses student is NOT enrolled in; prefer categories student has taken; order by avg rating desc
        public static List<Course> GetRecommendedCourses(int studentId, int maxResults = 10)
        {
            using var db = new SmartLmsDbContext();

            // categories the student has interacted with (enrolled or completed)
            var studentCourseCategories = db.Enrollment
                                            .Where(e => e.StudentId == studentId)
                                            .Join(db.Course,
                                                  e => e.CourseId,
                                                  c => c.CourseId,
                                                  (e, c) => c.Category)
                                            .Where(cat => cat != null)
                                            .Distinct()
                                            .ToList();

            // courses student is already enrolled in
            var enrolledCourseIds = db.Enrollment.Where(e => e.StudentId == studentId).Select(e => e.CourseId).ToList();

            var candidates = db.Course
                               .Include(c => c.Instructor)
                               .Include(c => c.Enrollments)
                               .AsQueryable();

            // exclude already enrolled
            candidates = candidates.Where(c => !enrolledCourseIds.Contains(c.CourseId));

            // if student has categories, prefer those
            if (studentCourseCategories.Any())
            {
                candidates = candidates.Where(c => studentCourseCategories.Contains(c.Category));
            }

            var courseList = candidates
                             .ToList()
                             .Select(c =>
                             {
                                 var avgRating = db.CourseRatings.Where(r => r.courseId == c.CourseId).Any()
                                               ? db.CourseRatings.Where(r => r.courseId == c.CourseId).Average(r => r.rating)
                                               : (c.Ratings != null && c.Ratings.Any() ? c.Ratings.Average() : 0.0);

                                 return new
                                 {
                                     Course = c,
                                     AvgRating = avgRating
                                 };
                             })
                             .OrderByDescending(x => x.AvgRating)
                             .ThenByDescending(x => x.Course.Enrollments.Count)
                             .Take(maxResults)
                             .Select(x => x.Course)
                             .ToList();

            return courseList;
        }
    }
}
