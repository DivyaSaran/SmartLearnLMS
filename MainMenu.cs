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
                String userChoice = Console.ReadLine();
                if ("BROWSE COURSES".Contains(userChoice.ToUpper()))
                {
                    userChoice = "BROWSE COURSES";
                }

                if (userChoice == null || (!(userChoice.ToUpper() == "LOGIN" || userChoice.ToUpper() == "REGISTER" || userChoice.ToUpper() == "BROWSE COURSES" || userChoice.ToUpper() == "EXIT")))
                {
                    Console.WriteLine("Invalid Choice entered. Please enter a valid choice.");
                }
                else
                {
                    switch (userChoice.ToUpper())
                    {                        
                        case "LOGIN":
                            
                            Console.WriteLine("Login Features Coming Soon!");
                            while (loginState)
                            {
                                Console.WriteLine("I am just inside the WHILE LOOP");
                                Console.WriteLine("Enter your username to login: ");
                                string usernm = Console.ReadLine();
                                Console.WriteLine("Enter your password to login: ");
                                string passwrd = Console.ReadLine();
                                bool validLogin = Users.validateLogin(usernm, passwrd);
                                if(validLogin == true)
                                {
                                    loginState = false;
                                }
                            }
                            break;

                        case "REGISTER":
                            Console.WriteLine("\nRegister Features Coming Soon!\n");
                            Console.WriteLine("Enter full name: ");
                            string name = Console.ReadLine();

                            Console.WriteLine("\nEnter username: ");                            
                            string username = Console.ReadLine();
                            Users.validateUserName(username);

                            Console.WriteLine("\nEnter password: ");
                            string password = Console.ReadLine();
                            Users.validatePassword(password);

                            Console.WriteLine("\n Enter your role: \n 1.Student, 2. Instructor,3. Admin. ");
                            string role = Console.ReadLine();
                            
                            Console.WriteLine("\n\nRegistration successful.\n\n");
                                                        
                            break;

                        case "BROWSE COURSES":

                            Courses.browseAllCourses();
                            break;


                        case "EXIT":
                            Console.WriteLine("\n Thank you for using Smart Learn. \n");
                            keepRunning = false;
                            break;


                    }

                }


                
                    
                }
                
            
        }
    }
}
