using System;
using System.Collections.Generic;
using System.Text;
using SmartLearnLMS.Models;

namespace SmartLearnLMS.Services
{
    public static class CourseService
    {
        public static List<Course> coursesList = new List<Course>
        {
            new Course {courseId = 1, courseName= "C# Programming Fundamentals", coursePrice=100, courseDuration= 1000},
            new Course {courseId = 2, courseName= "Introduction to SQL Server", coursePrice=200, courseDuration= 2000},
            new Course {courseId = 3, courseName= "Web Development with ASP.NET Core", coursePrice=300, courseDuration= 3000},
            new Course {courseId = 4, courseName= "Advanced C# Techniques", coursePrice=400, courseDuration= 4000},
            new Course {courseId = 5, courseName= "Database Design Principles", coursePrice= 500, courseDuration= 5000},
            new Course {courseId = 6, courseName= "RESTful API Development", coursePrice= 600, courseDuration= 6000},
            new Course {courseId = 7, courseName= "Entity Framework Core", coursePrice= 700, courseDuration= 7000},
            new Course {courseId = 8, courseName= "Front-End Development with React", coursePrice= 800, courseDuration= 8000},
            new Course {courseId = 9, courseName= "Cloud Computing with Azure", coursePrice= 900, courseDuration= 9000},
            new Course {courseId = 10, courseName= "Software Testing and Quality Assurance", coursePrice= 1000, courseDuration= 10000},

        };

        public static void browseAllCourses()
        {
            for (int i = 0; i < coursesList.Count; i++)
            {
                Console.WriteLine(coursesList[i]);
            }
        }

        public static void searchCourse(string keyword)
        {
            int resultCount = 0;
            foreach (var course in coursesList)
            {
                if (course.courseName.ToUpper().Contains(keyword.ToUpper()))
                {
                    Console.WriteLine("\nThe courses found are : " + course.courseName);
                    resultCount++;
                }
            }
            if (resultCount > 0)
            {
                Console.WriteLine("\n We hope you liked the search and are satisfied with the material offered.\n");
            }
            else
            {
                Console.WriteLine("\n Couldn't find any courses basing on your search word. Try again with other search key.\n");
            }

        }
    }
}
