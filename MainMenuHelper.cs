using SmartLearnLMS.Models;
using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Xml.Linq;

namespace SmartLearnLMS
{
    public class MainMenuHelper
    {
        static bool keepRunning = true;
        static bool loginState = true;

        
        public static void login()
        {
            Console.WriteLine("Login Features Coming Soon!");
            while (loginState)
            {
                Console.WriteLine("Enter your username to login: ");
                string usernm = Console.ReadLine();
                Console.WriteLine("Enter your password to login: ");
                string passwrd = Console.ReadLine();
                bool validLogin = UserService.validateLogin(usernm, passwrd);
                Console.WriteLine(validLogin);
                if (validLogin == true)
                {
                    UserService.onSuccessfulLogin(usernm);
                    loginState = false;
                }
            }
        }

        public static void register()
        {

            Console.WriteLine("\nRegister Features Coming Soon!\n");
            Console.WriteLine("Enter full name: ");
            string name = Console.ReadLine();

            Console.WriteLine("\nEnter username: ");
            //string username = Console.ReadLine();
            string validUsername = UserService.validateUserName(Console.ReadLine());

            Console.WriteLine("\nEnter password: ");
            //string password = Console.ReadLine();
            string validPassword = UserService.validatePassword(Console.ReadLine());

            Console.WriteLine("\nEnter email ID: ");
            string email = Console.ReadLine();
            string validEmail = UserService.validateEmailId(email);

            Console.WriteLine("\n Enter your role: \n 1.Student, 2. Instructor,3. Admin. ");
            string urole = Console.ReadLine();
            
            if (urole != null && urole != ".")
            {
                string role = UserService.returnUserRole(urole);
                Users? user = new Users(name, validUsername, validPassword, validEmail, role);
                UserService.saveUser(user);
            }
            Console.WriteLine("\n\nRegistration successful.\n\n");                                                  
        }
    }
}
