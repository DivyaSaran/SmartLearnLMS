using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartLearnLMS
{
    static class MainMenu
    {

        static List<String> choice = new()
            {
                "Login",
                "Register",
                "Browse courses",
                "Exit"
            };
        public static void displayMainMenu()
        {
            Console.WriteLine("Hello, Welcome to Smart Learn LMS !");
            Console.WriteLine("\n\nIf you are already a member, please login into your account.");
            Console.WriteLine("If you have not signed up yet, please register yourself with us.\n");
            Console.WriteLine("\n=== Main Menu ===\n");
            for (int i=0; i<choice.Count; i++)
            {
                Console.WriteLine(i+1 + "." + choice[i]);
            }                        
        }

        public static void userChoice()
        {            
            bool keepRunning = true;
            bool loginState = true;
            
            while (keepRunning)
            {
                Console.WriteLine("Enter your choice.\n\n");
                String? userChoice = Console.ReadLine();
                if ("BROWSE COURSES".Contains(userChoice.ToUpper()))
                {
                    userChoice = "BROWSE COURSES";
                }
                switch (userChoice.ToUpper())
                {
                    case "1":
                    case "LOGIN":
                        MainMenuHelper.login();
                        Console.WriteLine("Login()");

                        break;

                    case "2":
                    case "REGISTER":
                        Console.WriteLine("Register()");
                        MainMenuHelper.register();
                        break;

                    case "3":
                    case "BROWSE COURSES":

                        CourseService.browseAllCourses();
                        Console.WriteLine("\n If you are a guest, you can search for courses that interests you. Please select Y/N");
                        String? guestSearch = Console.ReadLine();

                        if (guestSearch != null && (guestSearch.ToUpper() == "Y" || guestSearch.ToUpper() == "YES"))
                        {
                            Console.WriteLine("\n Enter the course you wish to search for. \n");
                            String? wordSearch = Console.ReadLine();
                            CourseService.searchCourse(wordSearch);
                        }
                        break;

                    case "4":
                    case "EXIT":
                        Console.WriteLine("\n Thank you for using Smart Learn. \n");
                        keepRunning = false;
                        break;
                    default:
                        Console.WriteLine("Please enter a valid input.");
                        break;

                }

            }                
            
        }
    }
}
