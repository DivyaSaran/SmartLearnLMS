using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Services
{
    internal class EnrollmentService
    {
       
        public static List<Enrollment> enrollmentsList = new List<Enrollment>();  

        public static void enrollUser(string username, int courseID)
        {
            if (enrollmentsList.Any(item => item.username == username && item.courseID == courseID))
            {
                Console.WriteLine("\n You have already enrolled in this course. \n");
            }
            else
            {
                enrollmentsList.Add(new Enrollment(username, courseID));
                Console.WriteLine("\n Enrollment Successful. \n");
            }
        }

        public static void checkEnrolledCoursesProgress(string username)
        {
            Console.WriteLine("Enrolled courses and progress are: ");
            foreach (var enrollment in enrollmentsList)
            {
                Console.WriteLine(enrollment);                
            }
        }

        public static void markCourseProgress(string username)
        {
            Console.WriteLine("\n Browse the course you want to progress. \n");
            Console.WriteLine("\n Enter the course ID or coursename.\n ");
            string entry = Console.ReadLine();
            Enrollment courseEnrollment = null;
            if (entry != null && int.TryParse(entry, out int cId))
            {
                Console.WriteLine($"\n Entry was {entry} and is there a course id?? - {cId}");

                courseEnrollment = enrollmentsList.FirstOrDefault(en => en.courseID == cId);
                if(courseEnrollment != null)
                {
                    Console.WriteLine($"\n Current progress is : {courseEnrollment.courseProgress}." +
                        $"\n Enter the new progress percentage : ");
                    if(decimal.TryParse(Console.ReadLine(), out decimal newProgress))
                    {
                        Console.WriteLine("\n Progress Updated successfully.");
                    }
                }
                else
                {
                    Console.WriteLine("\n You have no courses enrolled with the current id.");
                }
            }
            else if (entry != null)
            {
                var courseNm = CourseService.coursesList.FirstOrDefault(en => en.courseName.Equals(entry, StringComparison.OrdinalIgnoreCase));
                if(courseNm != null)
                {
                    courseEnrollment = enrollmentsList.FirstOrDefault(cen => cen.username == username && cen.courseID == courseNm.courseId);
                    if (courseEnrollment != null)
                    {
                        Console.WriteLine($"\n Current progress is : {courseEnrollment.courseProgress}." +
                            $"\n Enter the new progress percentage : ");
                        if (decimal.TryParse(Console.ReadLine(), out decimal newProgress))
                        {
                            Console.WriteLine("\n Progress Updated successfully.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\n You have no courses enrolled with the current course name you entered.");
                    }
                }
                
            }
        }
    }


}
