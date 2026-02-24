using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Services
{
    internal class StudentDashboard
    {
        public StudentDashboard(string username) 
        {
            Console.WriteLine("\n===== Welcome {Username}====\n");
            Console.WriteLine("\n Would you like to browse courses to enroll? " +
                "Press Yes/No to continue.");
            string reply = Console.ReadLine();
            if (reply != null && ("YES").Contains(reply.ToUpper()))
            {
                CourseService.browseAllCourses();
            }
            else if (reply != null && ("NO").Contains(reply.ToUpper()))
            {
                CourseService.checkEnrolledCourseProgress(username);
            }
            else
            {
                Console.WriteLine("Logout");
            }



        }
    }
}
