using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartLearnLMS.Models
{
    public abstract class Users
    {
        [Key]
        public int Id { get; set; }

        public string name { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string userType { get; set; }
        public bool isActive { get; set; }

        [Column("CreatedDate")]
        public DateTime dateRegistered { get; set; }

        public DateTime lastLoginDate { get; set; }

        // Parameterless constructor is required by EF else through error during migration
        protected Users()
        {
            isActive = true;
            dateRegistered = DateTime.Now;
        }

        protected Users(string Name, string Username, string Password, string Email, string UserType)
            : this()
        {
            name = Name;
            username = Username;
            password = Password;
            email = Email;
            userType = UserType;
        }

        public abstract void displayDashboard();
        
    }
}
