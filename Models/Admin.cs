using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace SmartLearnLMS.Models
{
    public class Admin : Users
    {
        public Admin() : base() { }
        public Admin(string name, string username, string password, string emailId)
            :base(name, username, password, emailId, "ADMIN"){ }
        public override void displayDashboard()
        {

        bool loginState = true;
        Console.WriteLine($"\n===== Welcome ADMIN {username}====\n");
            
            while (loginState)
            {
                Console.WriteLine("\n Press '1' to Browse all courses. ");
                Console.WriteLine("\n Press '2' to View and Manage all users.");
                Console.WriteLine("\n Press '3' to Create a new course. ");
                Console.WriteLine("\n Press '4' to Delete a course. ");
                Console.WriteLine("\n Press '5' to View System Reports and Stats. ");
                Console.WriteLine("\n Press '6' to System Settings. ");
                Console.WriteLine("\n Press '7' to logout. ");
                string userInput = Console.ReadLine();
                if (userInput != null && int.TryParse(userInput, out int input))
                {
                    switch (input)
                    {
                        case 1:
                            Console.WriteLine("\n Browsing all courses.\n");
                            CourseService.browseAllCourses();
                            break;
                        case 2:
                            Console.WriteLine(" \n Viewing all Users \n");
                            
                            break;
                        case 3:
                            Console.WriteLine("\n Creating a new course. \n");
                            CourseService.createNewCourse();
                            break;
                        case 4:
                            Console.WriteLine("\n Deleting a course. \n");
                            break;
                        case 5:
                            Console.WriteLine("\n Displaying Course Stats.\n");                            
                            break;
                        case 6:
                            Console.WriteLine("\n Displaying Student stats.\n");
                            break;
                        case 7:
                            Console.WriteLine("\n Logging out.\n");
                            UserHelper.logout();
                            loginState = false;
                            break;
                        default:
                            Console.WriteLine("\n Please enter the correct number.");
                            break;

                    }
                }
            }

        }

    }
}
