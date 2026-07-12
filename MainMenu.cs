using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartLearnLMS
{
    static class MainMenu
    {
        static List<string> choices = new() { "Login", "Register", "Browse Courses", "Exit" };

        public static void displayMainMenu()
        {
            ConsoleUiHelper.DrawHeader("Smart Learn LMS");
            Console.WriteLine("Hello, Welcome to Smart Learn LMS!");
            Console.WriteLine("If you are already a member, please login into your account.");
            Console.WriteLine("If you have not signed up yet, please register yourself with us.\n");

            for (int i = 0; i < choices.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {choices[i]}");
            }
        }

        public static void userChoice()
        {
            bool keepRunning = true;

            while (keepRunning)
            {
                displayMainMenu();
                Console.Write("\nEnter choice option line number: ");
                string? userChoice = Console.ReadLine();
                var normalized = (userChoice ?? string.Empty).Trim().ToUpper();

                switch (normalized)
                {
                    case "1":
                    case "LOGIN":
                        UserHelper.login();
                        break;

                    case "2":
                    case "REGISTER":
                        UserHelper.register();
                        break;

                    case "3":
                    case "BROWSE COURSES":
                        ConsoleUiHelper.DrawHeader("Guest Course Directory Lookup");
                        Console.Write("Enter a keyword to search available catalogs: ");
                        string? wordSearch = Console.ReadLine();
                        CourseService.SearchCourses(wordSearch ?? "");
                        Console.WriteLine("\nPress any key to return to primary entry screen...");
                        Console.ReadKey();
                        break;

                    case "4":
                    case "EXIT":
                        Console.Clear();
                        Console.WriteLine("\nThank you for using Smart Learn LMS. Goodbye!");
                        keepRunning = false;
                        break;

                    default:
                        Console.WriteLine("Invalid entry point reference choice.");
                        System.Threading.Thread.Sleep(1000);
                        break;
                }
            }
        }
    }
}
