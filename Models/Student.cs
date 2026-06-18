using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SmartLearnLMS.Models
{
    public class Student : Users
    {
        public Student() : base() { }

        public Student(string name, string username, string password, string emailID)
            : base(name, username, password, emailID, "STUDENT") { }

        public double ProgressPercentage { get; set; }
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public override void displayDashboard()
        {
            bool loginState = true;

            while (loginState)
            {
                ConsoleUiHelper.DrawHeader($"Welcome {username} to Student Dashboard");

                // Show brief active context metrics inline
                Console.WriteLine($"Overall Course Progress: {ProgressPercentage:F2}%");
                Console.WriteLine("───────────────────────────────────────────\n");

                Console.WriteLine("Menu options: ");
                Console.WriteLine("1. Browse Courses");
                Console.WriteLine("2. My Enrolled Courses");
                Console.WriteLine("3. Update Progress");
                Console.WriteLine("4. My Statistics");
                Console.WriteLine("5. Logout");
                Console.Write("\nEnter choice: ");

                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int input))
                {
                    switch (input)
                    {
                        case 1:
                            ConsoleUiHelper.DrawHeader("Browse Courses & Enroll");
                            CourseService.browseAllCourses();

                            Console.WriteLine("\nWould you like to enroll into a new course? (Y/N):");
                            string reply = Console.ReadLine();
                            if (reply?.ToUpper() == "YES" || reply?.ToUpper() == "Y")
                            {
                                Console.Write("\nEnter Course ID to enroll: ");
                                if (int.TryParse(Console.ReadLine(), out int courseid))
                                {
                                    EnrollmentService.EnrollStudent(this.Id, courseid);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid course id entered.");
                                }
                                Console.WriteLine("\nPress any key to return...");
                                Console.ReadKey();
                            }
                            break;

                        case 2:
                            ConsoleUiHelper.DrawHeader("My Enrolled Courses");
                            EnrollmentService.CheckEnrolledCoursesProgress(this.Id);
                            Console.WriteLine("\nPress any key to return to dashboard...");
                            Console.ReadKey();
                            break;

                        case 3:
                            ConsoleUiHelper.DrawHeader("Update Progress");
                            EnrollmentService.MarkCourseProgress(this.Id);
                            Console.WriteLine("\nPress any key to return to dashboard...");
                            Console.ReadKey();
                            break;

                        case 4:
                            ConsoleUiHelper.DrawHeader("My Statistics");
                            // Displays your specialized statistics metrics safely
                            StudentService.StudentDashboard(this.Id);
                            Console.WriteLine("\nPress any key to return to dashboard...");
                            Console.ReadKey();
                            break;

                        case 5:
                            UserHelper.logout();
                            loginState = false;
                            break;

                        default:
                            Console.WriteLine("\nPlease enter a number matching the available options.");
                            System.Threading.Thread.Sleep(1200);
                            break;
                    }
                }
            }
        }
    }
}
