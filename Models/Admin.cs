using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;


namespace SmartLearnLMS.Models
{
    public class Admin : Users
    {
        // 1. Core Properties
        public bool CanManageUsers { get; set; }
        public bool CanManageCourses { get; set; }
        public string AdminLevel { get; set; }

        // 2. Default values set via primary constructor configuration
        public Admin() : base()
        {
            CanManageUsers = true;
            CanManageCourses = true;
            AdminLevel = "Super";
        }

        public Admin(string name, string username, string password, string emailID)
            : base(name, username, password, emailID, "ADMIN")
        {
            CanManageUsers = true;
            CanManageCourses = true;
            AdminLevel = "Super";
        }

        // 4. Override DisplayInfo to show operational permissions
        public void DisplayInfo()
        {
            Console.WriteLine($"Admin: {username} | Level: {AdminLevel} | Permissions -> Users: {CanManageUsers}, Courses: {CanManageCourses}");
        }

        // 3. Main Admin Dashboard Loop
        public override void displayDashboard()
        {
            bool loginState = true;

            while (loginState)
            {
                ConsoleUiHelper.DrawHeader("ADMIN DASHBOARD");

                Console.WriteLine($"Welcome, Admin {username}!");
                Console.WriteLine($"Level: {AdminLevel}\n");
                Console.WriteLine("───────────────────────────────────────────\n");

                Console.WriteLine("[1] Manage Users");
                Console.WriteLine("[2] Add Courses");
                Console.WriteLine("[3] Manage Courses");
                Console.WriteLine("[4] System Settings");
                Console.WriteLine("[5] View System Reports");
                Console.WriteLine("[6] Logout");
                Console.Write("\nEnter choice: ");

                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int input))
                {
                    switch (input)
                    {
                        case 1:
                            ConsoleUiHelper.DrawHeader("Manage Users");
                            UserHelper.getUserStats();
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 2:
                            ConsoleUiHelper.DrawHeader("Add Courses");
                            CourseService.createNewCourse();
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 3:
                            ConsoleUiHelper.DrawHeader("Manage/Edit Courses");
                            CourseService.ManageAndEditCoursesInteractive();
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 4:
                            ConsoleUiHelper.DrawHeader("System Settings");
                            Console.WriteLine("Core Configurations are standard.");
                            Console.WriteLine("\nPress any key to return...");
                            Console.ReadKey();
                            break;

                        case 5:
                            ConsoleUiHelper.DrawHeader("Analytics Reports");
                            AnalyticsService.DisplayAnalyticsDashboard();
                            Console.WriteLine("\nPress any key to return to dashboard menu...");
                            Console.ReadKey();
                            break;                            

                        case 6:
                            UserHelper.logout();
                            loginState = false;
                            break;

                        default:
                            Console.WriteLine("\nInvalid menu number selection range reference.");
                            System.Threading.Thread.Sleep(1000);
                            break;
                    }
                }
            }
        }
    }
}