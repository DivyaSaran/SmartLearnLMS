using SmartLearnLMS.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design;
using System.Text;

namespace SmartLearnLMS.Models
{
    public class Instructor : Users
    {
        public Instructor() : base() { }
        public string department { get; set; } = "Computer Science";
        public Instructor(string name, string username, string password, string emailId) 
            : base(name, username, password, emailId, "INSTRUCTOR") { }

 
        //Navigation - One Instructor can have many courses
        public List<Course> Courses { get; set; } = new List<Course>();

        public override void displayDashboard()
        {
            bool loginState = true;
            Console.WriteLine($"\n===== Welcome to Instructor Dashboard {username}====\n");
            
            while (loginState)
            {
                Console.WriteLine("\n Press '1' to browse all courses. ");
                Console.WriteLine("\n Press '2' to view student enrollments.");
                Console.WriteLine("\n Press '3' to Create a new course. ");
                Console.WriteLine("\n Press '4' to Grade Assignments. ");
                Console.WriteLine("\n Press '5' to logout. ");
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
                            CourseService.createNewCourse();
                            break;
                        case 4:
                            Console.WriteLine("\n Grade Assignments. \n");
                            break;
                        case 5:
                            Console.WriteLine("\n Logging out.\n");
                            UserHelper.logout();
                            loginState= false;
                            break;
                        default:
                            Console.WriteLine("\n Please enter the correct number.");
                            break;

                    }
                }
            }
        }

        // Show enrollments for courses this instructor teaches
        public void viewStudEnrollmentsProgress()
        {
            // Use the Instructor's Users.Id (base class Id) as the FK used in DB for Instructor
            var enrollments = EnrollmentService.GetEnrollmentsForInstructor(this.Id);

            if (enrollments == null || enrollments.Count == 0)
            {
                Console.WriteLine("\n There are no enrollments to view at present.");
                return;
            }

            // Group by course for clearer output
            var grouped = new Dictionary<int, List<Enrollment>>();
            foreach (var e in enrollments)
            {
                if (!grouped.ContainsKey(e.CourseId)) grouped[e.CourseId] = new List<Enrollment>();
                grouped[e.CourseId].Add(e);
            }

            foreach (var kvp in grouped)
            {
                var first = kvp.Value.FirstOrDefault();
                var courseName = first?.Course?.CourseName ?? "Unknown Course";
                Console.WriteLine($"\nCourse: {courseName} (ID: {kvp.Key}) — Enrollments: {kvp.Value.Count}");

                foreach (var enrollment in kvp.Value)
                {
                    var stud = enrollment.Student;
                    var studentName = stud != null ? (string.IsNullOrWhiteSpace(stud.name) ? stud.username : stud.name) : (enrollment.Username ?? "Unknown");
                    Console.WriteLine($" • {studentName} | Progress: {enrollment.ProgressPercent}% | Status: {enrollment.Status} | Enrolled: {enrollment.EnrolledDate:d}");
                }
            }
        }        
    }
}


