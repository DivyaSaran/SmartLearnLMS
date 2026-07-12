using SmartLearnLMS.Data;
using SmartLearnLMS.Models;
using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Xml.Linq;

namespace SmartLearnLMS
{
    public class UserHelper
    {
        public static Dictionary<string, Users> usersList = new Dictionary<string, Users>(StringComparer.OrdinalIgnoreCase);
        public static Users? currentUser { get; set; }

        public static void login()
        {
            using (var db = new SmartLmsDbContext())
            {
                ConsoleUiHelper.DrawHeader("Account Login");
                Console.Write("Enter your username to login: ");
                string usernm = Console.ReadLine() ?? "";
                Console.Write("Enter your password to login: ");
                string passwrd = Console.ReadLine() ?? "";

                var user = db.Users.FirstOrDefault(u => u.username == usernm && u.password == passwrd);

                if (user != null)
                {
                    currentUser = user;
                    user.lastLoginDate = DateTime.Now;
                    db.SaveChanges();

                    // Hand off immediate terminal focus tracking execution right to the verified layout structure
                    currentUser.displayDashboard();
                }
                else
                {
                    Console.WriteLine("\n❌ Invalid credentials. Press any key to return to menu...");
                    Console.ReadKey();
                }
            }
        }

        public static void register()
        {
            ConsoleUiHelper.DrawHeader("Create An Account");
            Console.Write("Enter full name: ");
            string name = Console.ReadLine() ?? "";

            string validUsername = UserValidation.validateUserName();
            Console.Write("\nEnter password: ");
            string validPassword = UserValidation.validatePassword(Console.ReadLine() ?? "");
            string validEmail = UserValidation.validateEmailId();

            Console.WriteLine("\nSelect Role Profile:\n1. Student\n2. Instructor\n3. Admin");
            Console.Write("Enter choice number: ");
            string urole = Console.ReadLine() ?? "";

            string role = returnUserRole(urole);

            Users newUser = role switch
            {
                "STUDENT" => new Student(name, validUsername, validPassword, validEmail),
                "INSTRUCTOR" => new Instructor(name, validUsername, validPassword, validEmail),
                "ADMIN" => new Admin(name, validUsername, validPassword, validEmail),
                _ => null
            };

            if (newUser != null)
            {
                saveUser(newUser);
                Console.WriteLine("\nRegistration completed successfully. You can now log in using your credentials.");
            }
            else
            {
                Console.WriteLine("\nCould not resolve assigned access profile type. Registration canceled.");
            }
            Console.WriteLine("\nPress any key to return to main menu...");
            Console.ReadKey();
        }

        public static string returnUserRole(string urole)
        {
            return (urole.Trim()) switch
            {
                "1" => "STUDENT",
                "2" => "INSTRUCTOR",
                "3" => "ADMIN",
                _ => urole.ToUpper()
            };
        }

        public static Users? saveUser(Users newuser)
        {
            using (var db = new SmartLmsDbContext())
            {
                var entry = db.Users.Add(newuser);
                db.SaveChanges();
                return entry.Entity;
            }
        }

        public static void getUserStats()
        {
            using (var db = new SmartLmsDbContext())
            {
                // 1. Force materialization into memory first (.ToList()) 
                // This stops EF Core translation errors completely for the grouping below!
                var users = db.Users.ToList();

                // Fallback to memory list if DB is completely empty
                if (!users.Any() && usersList.Any())
                {
                    users = usersList.Values.ToList();
                }

                if (!users.Any())
                {
                    Console.WriteLine("No user data available to analyze.");
                    return;
                }

                Console.WriteLine("\n========== SYSTEM USER STATISTICS ==========");

                // 2. Perform GroupBy safely on the in-memory collection
                var roleCounts = users.GroupBy(u => u.userType)
                                      .Select(group => new { Role = group.Key ?? "Unknown", Count = group.Count() });

                Console.WriteLine("\n--- User Distribution ---");
                foreach (var item in roleCounts)
                {
                    Console.WriteLine($"{item.Role}: {item.Count} users");
                }

                // 3. Activity Status
                int activeCount = users.Count(u => u.isActive);
                double activePercentage = users.Count > 0 ? (double)activeCount / users.Count * 100 : 0;
                Console.WriteLine($"\nActive Users: {activeCount} ({activePercentage:F1}%)");

                // 4. Newest Registrations
                var recentUsers = users.OrderByDescending(u => u.dateRegistered).Take(3);
                Console.WriteLine("\n--- Recently Joined ---");
                foreach (var u in recentUsers)
                {
                    Console.WriteLine($"- {u.username} ({u.userType}) joined on {u.dateRegistered:d}");
                }

                // 5. Enrollment Stats (Keep as separate direct db query optimized for Top execution)
                var topLearner = db.Enrollment
                                   .GroupBy(e => e.StudentId)
                                   .Select(g => new { StudentId = g.Key, Count = g.Count() })
                                   .OrderByDescending(x => x.Count)
                                   .FirstOrDefault();

                if (topLearner != null)
                {
                    var topUser = db.Users.OfType<Student>().FirstOrDefault(s => s.Id == topLearner.StudentId);
                    if (topUser != null)
                    {
                        Console.WriteLine($"\nTop Learner: {topUser.username} (Enrolled in {topLearner.Count} courses)");
                    }
                }

                Console.WriteLine("============================================\n");
            }
        }

        public static void logout()
        {
            currentUser = null;
            Console.Clear();
            Console.WriteLine("\nProcessing sign-out details safely... Returning to Splash window context.");
            System.Threading.Thread.Sleep(1000);
        }
    }
}
