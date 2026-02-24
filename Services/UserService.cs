using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SmartLearnLMS.Services
{
    public class UserService
    {   
        static Dictionary<string,Users> usersList = new Dictionary<string, Users>();

        public static Users? currentUser { get; set; }


        //Validate Username entered during Registration Process
        public static string validateUserName(string uservalue)
        {
            bool validUsername = false;
            string username = uservalue;

            while (!validUsername)
            {
                //Username check for no special characters
                String regex = "[^a-zA-Z0-9]+";
                Regex rgx = new Regex(regex);

                //Find match between user entered string & regular expression

                MatchCollection matchdVals = rgx.Matches(uservalue);

                if (!usersList.ContainsKey(uservalue))
                {
                    if (uservalue.Length < 7)
                    {
                        Console.WriteLine("Invalid username.");
                        Console.WriteLine("Please enter username again. It should be more than 7 characters.");
                        uservalue = Console.ReadLine();
                    }
                    else if (matchdVals.Count > 0)
                    {
                        Console.WriteLine("Please enter a valid user name. Username can only contain alphabetical and numerical values.");
                        uservalue = Console.ReadLine();
                    }
                    else
                    {
                        Console.WriteLine($"Username {uservalue} Creation successful.");
                        username = uservalue;
                        validUsername = true;
                    }
                }
                else
                {
                    Console.WriteLine("\n User already exists. Try giving another username.\n");
                }
            }
            return username;
        }


        //Validate password entered during Registration Process
        public static string validatePassword(string userpassword)
        {
            bool validpassword = false;
            string password = userpassword;
            Console.WriteLine("Password validation taking place.");

            while (!validpassword)
            {
                String regexP = "[^a-zA-Z0-9]+";
                Regex rgxP = new Regex(regexP);

                //Find match between user entered string & regular expression

                MatchCollection matchdPass = rgxP.Matches(userpassword);

                String regexPNum = "[0-9]+";
                Regex rgxPnum = new Regex(regexPNum);

                MatchCollection matchdPassNum = rgxPnum.Matches(userpassword);

                if (matchdPass.Count == 0)
                {
                    Console.WriteLine("Please enter a valid password. Password must have atleast 1 special character values.");
                    userpassword = Console.ReadLine();
                }
                else if (matchdPassNum.Count == 0)
                {
                    Console.WriteLine("Please enter a valid password. Password must have atleast 1 numerical value.");
                    userpassword = Console.ReadLine();
                }
                else if (userpassword.Length < 7)
                {
                    Console.WriteLine("Password too short. Password must have greater than 7 characters.");
                    userpassword = Console.ReadLine();
                }
                else
                {
                    password = userpassword;
                    Console.WriteLine("Password valid");
                    validpassword = true;
                }
            }
            return password;
        }

        public static string validateEmailId(string email)
        {
            string? validEmail="";
            bool isValidEmail = false;
            Console.WriteLine("email Id validation taking place.");
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            Regex rgx = new Regex(emailPattern);

            while (!isValidEmail)
              {
                Console.WriteLine("\nI am inside while and outside if and isValidEmail is :" + isValidEmail);

                if ((!string.IsNullOrWhiteSpace(email)) && rgx.IsMatch(email))
                {
                    Console.WriteLine("\nI am inside email if condition and is Valid email is :" + isValidEmail);
                    isValidEmail = true;
                    validEmail = email;
                    break;
                }
                else
                {
                    Console.WriteLine($"\nEmail: {email} is invalid. Please enter email in right format.");
                    Console.WriteLine("\nI am inside else condition and is Valid email is :" + isValidEmail);
                    email = Console.ReadLine();
                }
            }
            return validEmail;
        }

        public static string returnUserRole(string urole)
        {
            string role = urole;
            switch (urole.ToUpper())
            {
                case "1":
                case "STUDENT":
                    role = urole;
                    Console.WriteLine("\n\n==== STUDENT Dashboard ====\n");
                    break;

                case "2":
                case "TEACHER":
                    role = urole;
                    Console.WriteLine("\n\n==== TEACHER Dashboard ====\n");
                    break;

                case "3":
                case "ADMIN":
                    role = urole;
                    Console.WriteLine("\n\n==== ADMIN Dashboard ====\n");
                    break;

                default:
                    Console.WriteLine("Please enter a valid input.");
                    break;
            }

            return role;
        }

        public static void saveUser(Users newuser)
        {
            usersList.Add(newuser.username, newuser);
            foreach (var item in usersList)
            {
                Console.WriteLine($"Key : {item.Key} ; Value: {item.Value}");
            }

        }
        public static bool validateLogin(string username, string password)
        {
            bool loginStatus = true;

            if (usersList.TryGetValue(username, out Users? user))
            {
                if (user.password == password)
                {
                    Console.WriteLine("Login successful.");
                    currentUser = user;
                }
                else
                {
                    Console.WriteLine("Invalid password. Try again.");
                    loginStatus = false;
                }
            }
            else
            {
                Console.WriteLine("Incorrect Username. Please try again.");
                loginStatus = false;
            }
            return loginStatus;
        }

        public static void onSuccessfulLogin(string username)
        {
            Console.WriteLine($"Welcome {username}");
            if (usersList.TryGetValue(username, out Users? user))
            {
                if (user.role.ToUpper() == "STUDENT")
                {
                    Console.WriteLine("\n Would you like to browse courses to enroll?. Press Yes/NO. \n");
                    Console.WriteLine("\n All my courses");
                    CourseService.browseAllCourses();
                    Console.WriteLine("\n Mark progress");
                    Console.WriteLine(" \n logout");
                }
                else if (user.role.ToUpper() == "TEACHER")
                {
                    Console.WriteLine("\n Browse all student details and courses. \n");
                    
                    CourseService.browseAllCourses();
                    Console.WriteLine("\n View Student details and course progress");
                    Console.WriteLine(" \n logout");
                }
                else if (user.role.ToUpper() == "ADMIN")
                {
                    Console.WriteLine("\n Manage students. \n");
                    Console.WriteLine("\n Manage courses. \n");
                    Console.WriteLine("\n Reports. \n");
                    Console.WriteLine(" \n logout");
                }
            }               
        }

        public static void logout()
        {
            currentUser = null;
            Console.WriteLine("You have successfully logged out.");
        }
    }
}
