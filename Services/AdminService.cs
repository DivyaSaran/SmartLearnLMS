using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SmartLearnLMS.Data;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Services
{
    public class AdminService
    {
        // Add a single user (Student/Instructor/Admin)
        public static bool AddUser(Users user)
        {
            if (user == null) return false;
            using var db = new SmartLmsDbContext();
            db.Users.Add(user);
            db.SaveChanges();
            Console.WriteLine($"User '{user.username}' added (role: {user.userType}).");
            return true;
        }

        // Add a course and optionally assign to an instructor
        public static bool AddCourse(Course course, int? instructorId = null)
        {
            if (course == null) return false;
            using var db = new SmartLmsDbContext();

            if (instructorId.HasValue)
            {
                var instructor = db.Users.OfType<Instructor>().FirstOrDefault(i => i.Id == instructorId.Value);
                if (instructor == null)
                {
                    Console.WriteLine($"Instructor {instructorId} not found.");
                    return false;
                }
                course.InstructorId = instructor.Id;
            }

            db.Course.Add(course);
            db.SaveChanges();
            Console.WriteLine($"Course '{course.CourseName}' added (ID: {course.CourseId}).");
            return true;
        }

        // Assign a course to a student (create an enrollment)
        public static bool AssignCourseToStudent(int studentId, int courseId)
        {
            using var db = new SmartLmsDbContext();

            var student = db.Users.OfType<Student>().FirstOrDefault(s => s.Id == studentId);
            if (student == null)
            {
                Console.WriteLine($"Student {studentId} not found.");
                return false;
            }

            var course = db.Course.FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                Console.WriteLine($"Course {courseId} not found.");
                return false;
            }

            var existing = db.Enrollment.FirstOrDefault(e => e.StudentId == studentId && e.CourseId == courseId);
            if (existing != null)
            {
                Console.WriteLine("Student already enrolled in the course.");
                return false;
            }

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrolledDate = DateTime.Now,
                ProgressPercent = 0,
                Status = "Active"
            };

            db.Enrollment.Add(enrollment);
            db.SaveChanges();

            Console.WriteLine($"Assigned course '{course.CourseName}' to student '{student.username}'.");
            return true;
        }

        // C#
        public static void AddCourse()
        {
            Console.Write("Title: ");
            var title = Console.ReadLine() ?? string.Empty;

            Console.Write("Description: ");
            var description = Console.ReadLine() ?? string.Empty;

            Console.Write("CourseType (ONLINE/HYBRID/INPERSON): ");
            var courseType = (Console.ReadLine() ?? "ONLINE").ToUpper();

            Console.Write("Course category / tag (optional): ");
            var category = Console.ReadLine() ?? string.Empty;

            Console.Write("Price: ");
            decimal.TryParse(Console.ReadLine(), out var price);

            Console.Write("Assign Instructor by Id (leave blank to use username): ");
            var instrIdInput = Console.ReadLine();

            Console.Write("Or enter Instructor username (leave blank to create new): ");
            var instrUsernameInput = Console.ReadLine();

            using var db = new SmartLmsDbContext();

            // Resolve or create Instructor
            Instructor instructor = null;
            if (int.TryParse(instrIdInput, out var instrId) && instrId > 0)
            {
                instructor = db.Users.OfType<Instructor>().FirstOrDefault(i => i.Id == instrId);
            }
            if (instructor == null && !string.IsNullOrWhiteSpace(instrUsernameInput))
            {
                instructor = db.Users.OfType<Instructor>().FirstOrDefault(i => i.username == instrUsernameInput);
            }

            if (instructor == null)
            {
                Console.Write("Instructor not found. Create new instructor? (Y/N): ");
                var create = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (create == "Y" || create == "YES")
                {
                    Console.Write("Instructor name: ");
                    var name = Console.ReadLine() ?? string.Empty;
                    Console.Write("Instructor username: ");
                    var username = Console.ReadLine() ?? string.Empty;
                    Console.Write("Instructor password: ");
                    var password = Console.ReadLine() ?? string.Empty;
                    Console.Write("Instructor email: ");
                    var email = Console.ReadLine() ?? string.Empty;

                    instructor = new Instructor(name, username, password, email);
                    db.Users.Add(instructor);
                    // Do not SaveChanges yet — will save with course below
                }
            }

            // Create the right derived Course instance
            Course course;
            switch (courseType)
            {
                case "HYBRID":
                    course = new HybridCourse();
                    break;
                case "INPERSON":
                    course = new InPersonCourse();
                    break;
                default:
                    course = new OnlineCourse();
                    break;
            }

            course.CourseName = title;
            course.Description = description;
            course.CourseType = courseType; // discriminator property
            course.Category = category;     // optional separate column/tag
            
            if (instructor != null)
            {
                // if instructor is newly added and not tracked Id will be assigned on SaveChanges
                course.Instructor = instructor;
                // optional: add to instructor.Courses collection if it's initialized
                if (instructor.Courses != null)
                {
                    instructor.Courses.Add(course);
                }
            }

            db.Course.Add(course);
            db.SaveChanges();

            Console.WriteLine($"Course '{course.CourseName}' created (Id={course.CourseId}) assigned to Instructor '{instructor?.username ?? "none"}'.");
        }
    }
}
