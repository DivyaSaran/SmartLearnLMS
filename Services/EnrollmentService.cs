using SmartLearnLMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS.Services
{
    public class EnrollmentService
    {
        public static List<Enrollment> enrollmentsList = new List<Enrollment>();  

        public static void enrollUser(string username, int courseid)
        {
            if (courseid != null && CourseService.coursesList.Any(c => c.courseId == courseid))
            {

                if (enrollmentsList.Any(item => item.username == username && item.courseID == courseid))
                {
                    Console.WriteLine("\n You have already enrolled in this course. \n");
                }
                else
                {
                    enrollmentsList.Add(new Enrollment(username, courseid));
                    Console.WriteLine("\n Enrollment Successful. \n");
                }
            }
            else
            {
                Console.WriteLine("\n No course id found. please enter a valid course id.");
            }

        }

        public static void checkEnrolledCoursesProgress(string username)
        {
            Console.WriteLine("Enrolled courses and progress are: ");
            if (enrollmentsList.Count > 0) {
                foreach (var enrollment in enrollmentsList)
                {
                    Console.WriteLine(enrollment.ToString());
                }
            }
            else
            {
                Console.WriteLine(" \n No enrollments yet. " +
                    "Please browse courses and enroll in courses of your interest.");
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
                courseEnrollment = enrollmentsList.FirstOrDefault(en => en.courseID == cId);
                if(courseEnrollment != null)
                {
                    Console.WriteLine($"\n Current progress is : {courseEnrollment.courseProgress}." +
                        $"\n Enter the new progress percentage : ");
                    if(decimal.TryParse(Console.ReadLine(), out decimal newProgress))
                    {
                        courseEnrollment.courseProgress = newProgress;
                        Console.WriteLine("\n Progress Updated successfully.");
                    }
                }
                else
                {
                    Console.WriteLine($"\n You have no courses enrolled with the current id {cId}.");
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
