using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SmartLearnLMS
{
    public static class Users
    {

        static string name;
        static string username;
        static string password;
        static string email;
        static string[] role = ["1.Student, \n 2.Instructor \n 3.Admin \n"];

        static Dictionary<string, string> loginCreds = new() {            
            ["DivyaSw"]= "D1vya$&Q",
            ["Qwerty"]= "Q!w2e3r$T",
            ["Qwertup"]="Qwer%&0"
            };


        //Validate Username entered during Registration Process
        public static void validateUserName(string uservalue)
        {
            bool validUsername = false;

            
            while (!validUsername)
            {
                //Username check for no special characters
                String regex = "[^a-zA-Z0-9]+";
                Regex rgx = new Regex(regex);

                //Find match between user entered string & regular expression

                MatchCollection matchdVals = rgx.Matches(uservalue);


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
                    validUsername = true;

                }

            }
        }


        //Validate password entered during Registration Process
        public static void validatePassword(string userpassword)
        {
            bool validpassword = false;
            Console.WriteLine("Password validation taking place.");
            
            while (!validpassword)
            {

                String regexP = "[^a-zA-Z0-9]+";
                Regex rgxP = new Regex(regexP);

                //Find match between user entered string & regular expression

                MatchCollection matchdPass = rgxP.Matches(userpassword);

                String regexPNum = "[0-9]+";
                Regex rgxPnum = new Regex(regexPNum);

                //Find match between user entered string & regular expression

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
                    Console.WriteLine("Password valid");
                    validpassword = true;
                    
                }

            }

        }

        public static void validateEmailId()
        {
            Console.WriteLine("email Id validation taking place.");

        }

        /*public static void validateUserRole(string urole)
        {
            for (int i=1; i<role.Length; i++)
            {
                if (!role[i].Equals(urole) )
                {
                    Console.WriteLine("Invalid role");
                }
            }

        }*/

        public static bool validateLogin(string username, string password)
        {
            bool loginStatus = true;

            if (loginCreds.TryGetValue(username, out string? valuePass))
            {
                if (valuePass == password)
                {
                    Console.WriteLine("Login successful. Please browse courses offered for you.");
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










    }
}
