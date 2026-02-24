using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SmartLearnLMS.Models
{
    public class Users
    {
        
        public string name { get; set; }
         public string username { get; set; }
         public string password { get; set; }

         public string email { get; set; }
         public string role { get; set; }

        public Users(string Name, string Username, string Password, string Email, string Role)
        {
            name = Name;
            username = Username;
            password = Password;
            email = Email;
            role = Role;

        }

        public override string ToString()
        {
            return $"(Name: {name}, Username: {username}, Password: {password}, Email: {email}, Role: {role})";
        }

    }
}
