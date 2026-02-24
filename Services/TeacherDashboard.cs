using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Services
{
    public class TeacherDashboard
    {
        public TeacherDashboard(string username)
        {
            bool loginState = true;
            Console.WriteLine($"\n===== Welcome {username}====\n");
            
            while (loginState)
            {
                Console.WriteLine("\n Press '1' to browse all courses. ");
                Console.WriteLine("\n Press '2' to view student enrollments.");
                Console.WriteLine("\n Press '3' to Create a new course. ");
                Console.WriteLine("\n Press '4' to logout. ");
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
                            Console.WriteLine(" \n Viewing student enrollments. \n");
                            viewStudEnrollmentsProgress();
                            break;
                        case 3:
                            Console.WriteLine("\n Creating a new course. \n");
                            createNewCourse();
                            break;
                        case 4:
                            Console.WriteLine("\n Logging out.\n");
                            UserService.logout();
                            loginState= false;
                            break;
                        default:
                            Console.WriteLine("\n Please enter the correct number.");
                            break;

                    }
                }
            }
        }

        public void viewStudEnrollmentsProgress()
        {
            if (EnrollmentService.enrollmentsList.Any())
            {
                foreach (var enrollment in EnrollmentService.enrollmentsList)
                {
                    var course= CourseService.coursesList.FirstOrDefault(c => c.courseId == enrollment.courseID);
                    var user = UserService.usersList.FirstOrDefault(u => u.Key == enrollment.username);
                    Console.WriteLine($"\n The user is {user.Value.name} and has enrolled in " +
                        $"{course.courseName} and has progressed by {enrollment.courseProgress} .");
                }
            }
            else
            {
                Console.WriteLine("\n There are no enrollments to view at present.");
            }
        }

        public void createNewCourse()
        {
            Console.WriteLine("Enter Course ID:");
            int.TryParse( Console.ReadLine(), out int courseid);
            Console.WriteLine("Enter Course Name:");
            var coursename = Console.ReadLine();
            Console.WriteLine("Enter Course Category:");
            var coursecategory = Console.ReadLine();
            Console.WriteLine("Enter Course Price:");
            decimal.TryParse(Console.ReadLine(), out decimal courseprice);
            Console.WriteLine("Enter Course Duration in minutes:");
            double.TryParse(Console.ReadLine(),out double courseduration);
            CourseService.coursesList.Add(new Course {courseId = courseid, courseName = coursename, 
                courseCategory = coursecategory, coursePrice = courseprice, courseDuration = courseduration});

            Console.WriteLine("\n The new course has been successfully created.");
        }
    }
}


