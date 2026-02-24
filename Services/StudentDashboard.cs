using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Services
{
    public class StudentDashboard
    {
        public StudentDashboard(string username) 
        {
            bool loginState = true;
            Console.WriteLine($"\n===== Welcome {username}====\n");
                
                while (loginState)
                {
                    Console.WriteLine("\n Press '1' to browse all courses. ");
                    Console.WriteLine("\n Press '2' to check my enrollments.");
                    Console.WriteLine("\n Press '3' to Mark progress. ");
                    Console.WriteLine("\n Press '4' to logout. ");
                    string userInput = Console.ReadLine();

                    if (userInput != null && int.TryParse(userInput, out int input))
                    {
                        switch (input)
                        {
                            case 1:
                                Console.WriteLine("\n Browsing all courses.\n");
                                CourseService.browseAllCourses();
                                Console.WriteLine("\n Would you like to enroll into a new course? " +
                                "Press Yes/No to continue.");
                                string reply = Console.ReadLine();
                                if (reply != null && ("YES").Contains(reply.ToUpper()))
                                {
                                    Console.WriteLine("\n Please enter a course ID of your choice. ");
                                    int.TryParse( Console.ReadLine(),out int courseid);
                                    EnrollmentService.enrollUser(username, courseid);
                                }
                                break;
                            case 2:
                                Console.WriteLine(" \n Viewing my course enrollments. \n");
                                EnrollmentService.checkEnrolledCoursesProgress(username);
                                break;
                            case 3:
                                Console.WriteLine("\n Marking my progress. \n");
                                EnrollmentService.markCourseProgress(username);
                                break;
                            case 4:
                                Console.WriteLine("\n Logging out.\n");
                                UserService.logout();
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
