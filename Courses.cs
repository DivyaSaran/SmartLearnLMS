using System;
using System.Collections.Generic;
using System.Text;

namespace SmartLearnLMS
{
    public static class Courses
    {
        static string[] coursenames = ["C# Programming Fundamentals", 
                               "Introduction to SQL Server", 
                                "Web Development with ASP.NET Core",
            "Advanced C# Techniques",
            "Advanced C# Techniques",
            "Database Design Principles","" +
            "RESTful API Development",
            "Entity Framework Core",
            "Front-End Development with React", 
            "Cloud Computing with Azure", 
            "Software Testing and Quality Assurance"];

        public static void browseAllCourses()
        {
            for (int i=0;i<coursenames.Length; i++)
            {
                Console.WriteLine(coursenames[i]);
            }
        }

        public static void searchCourse(string keyword)
        {
            int resultCount = 0;
            foreach(var course in coursenames)
            {
                if (course.Contains(keyword))
                {
                    Console.WriteLine("\nThe courses found are : " + course);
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
