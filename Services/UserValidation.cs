using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SmartLearnLMS;

namespace SmartLearnLMS.Services
{
    public class UserValidation
    {   
        public static bool validateLogin(string username, string password)
        {
            bool loginStatus = true;

            if (UserHelper.usersList.TryGetValue(username, out Users? user))
            {
                if (user.password == password)
                {
                    Console.WriteLine("\n Login successful.");
                    UserHelper.currentUser = user;
                }
                else
                {
                    Console.WriteLine("\n Invalid password. Try again.");
                    loginStatus = false;
                }
            }
            else
            {
                Console.WriteLine("\n Incorrect Username. Please try again.");
                loginStatus = false;
            }
            return loginStatus;
        }

        public static void onSuccessfulLogin(string username)
        {
            Console.WriteLine($"\n Welcome {username}");

            // If current user is a Student, show the student dashboard (loads enrollments, courses, instructors)
            if (UserHelper.currentUser is Student student)
            {
                // Use the StudentService dashboard that leverages navigation properties / Include()
                Services.StudentService.StudentDashboard(student.Id);
            }
            else
            {
                // Fallback to polymorphic dashboard for other user types
                UserHelper.currentUser?.displayDashboard();
            }
        }

        public static string validateUserName()
        {
            bool validUsername = false;
            Console.WriteLine("\n Please enter username.");
            string username = Console.ReadLine();

            while (!validUsername)
            {
                //Username check for no special characters
                String regex = "[^a-zA-Z0-9]+";
                Regex rgx = new Regex(regex);

                //Find match between user entered string & regular expression

                MatchCollection matchdVals = rgx.Matches(username);

                if (!UserHelper.usersList.ContainsKey(username))
                {
                    if (username.Length < 7)
                    {
                        Console.WriteLine("Invalid username.");
                        Console.WriteLine("Please enter username again. It should be more than 7 characters.");
                        username = Console.ReadLine();                        
                    }
                    else if (matchdVals.Count > 0)
                    {
                        Console.WriteLine("Please enter a valid user name. Username can only contain alphabetical and numerical values.");
                        username = Console.ReadLine();
                    }
                    else
                    {
                        Console.WriteLine($"Username {username} Creation successful.");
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
                    Console.WriteLine("Password created successfully.");
                    validpassword = true;
                }
            }
            return password;
        }

        public static string validateEmailId()
        {
            Console.WriteLine("\n Enter email Id : ");
            string email = Console.ReadLine();
            bool isValidEmail = false;
            Console.WriteLine("email Id validation taking place.");
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            Regex rgx = new Regex(emailPattern);

            while (!isValidEmail)
            {
                if ((!string.IsNullOrWhiteSpace(email)) && rgx.IsMatch(email))
                {
                    isValidEmail = true;
                    break;
                }
                else
                {
                    Console.WriteLine($"\nEmail: {email} is invalid. Please enter email in right format.");
                    email = Console.ReadLine();
                }
            }
            return email;
        }

    }
}
