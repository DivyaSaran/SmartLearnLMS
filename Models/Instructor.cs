using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;
using System.Text;
using System.Linq;

namespace SmartLearnLMS.Models
{
    public class Instructor : Users
    {
        // 1. Department property with default value
        public string Department { get; set; } = "Computer Science";

        // Navigation property to relate back to Courses table
        public List<Course> Courses { get; set; } = new List<Course>();

        public Instructor() : base() { }

        public Instructor(string name, string username, string password, string emailID)
            : base(name, username, password, emailID, "INSTRUCTOR") { }

        // 3. Implement GetUserType method (If your abstract base class demands it)
        public string GetUserType() => "Instructor";

        // 4. Override DisplayInfo (Assuming your base class or helpers use a generic info printer)
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {name} | Department: {Department} | Courses Teaching: {Courses?.Count ?? 0}");
        }

        // 2. Main Dashboard Loop with requested layout & options
        public override void displayDashboard()
        {
            bool loginState = true;

            while (loginState)
            {
                // Draw header box matching style constraints
                ConsoleUiHelper.DrawHeader("INSTRUCTOR DASHBOARD");

                // Active status lines underneath header box
                Console.WriteLine($"Welcome, Professor {username}!");
                Console.WriteLine($"Department: {Department}");
                Console.WriteLine($"Teaching {Courses?.Count ?? 0} course(s)\n");
                Console.WriteLine("───────────────────────────────────────────\n");

                // Menu items printed precisely as requested
                Console.WriteLine("[1] My Courses");
                Console.WriteLine("[2] Create Course Modules");
                Console.WriteLine("[3] View Student Roster");
                Console.WriteLine("[4] Grade Assignments");
                Console.WriteLine("[5] Logout");
                Console.Write("\nEnter choice: ");

                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int input))
                {
                    switch (input)
                    {
                        case 1:
                            ConsoleUiHelper.DrawHeader("My Courses");
                            // Fallback to safe printing if database collections aren't loaded yet
                            if (Courses == null || !Courses.Any())
                                Console.WriteLine("No active courses assigned currently.");
                            else
                                foreach (var c in Courses) Console.WriteLine($" - [{c.CourseId}] {c.CourseName}");

                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 2:
                            ConsoleUiHelper.DrawHeader("Create Course Modules");
                            Console.WriteLine("Module Builder Interface Placeholder.");
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 3:
                            ConsoleUiHelper.DrawHeader("Student Roster");
                            // Reusing your static service to inspect rosters dynamically
                            Console.Write("Enter Course ID to view roster: ");
                            if (int.TryParse(Console.ReadLine(), out int cId))
                            {
                                StudentService.ShowCourseWithStudents(cId);
                            }
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 4:
                            ConsoleUiHelper.DrawHeader("Grade Assignments");
                            Console.WriteLine("No assignments pending grading processing filters.");
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 5:
                            UserHelper.logout();
                            loginState = false;
                            break;

                        default:
                            Console.WriteLine("\nInvalid option value range selection.");
                            System.Threading.Thread.Sleep(1000);
                            break;
                    }
                }
            }
        }
    }
}