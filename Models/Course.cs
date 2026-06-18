using SmartLearnLMS.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Text.Json.Serialization;


namespace SmartLearnLMS.Models
{
    
    // Add predefined list of courses

    public abstract class Course : IEnrollable, ISearchable, IRatable
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("Title")]
        public string CourseName { get; set; }

        public string Category { get; set; }

        public string CourseType { get; set; }

        // Foreign key
        public int InstructorId { get; set; }

        public int CurrentEnrollments { get; set; } = 0;

        public List<int> Ratings { get; set; } = new List<int>();

        public List<string> Reviews { get; set; } = new List<string> { };

        public int MaxSeats { get; set; } = 100;

        [MaxLength(500)] 
        public string Description { get; set; }
               
        // Navigation : Course - Instructor ; Course- Enrollments ; Course - Course Modules
        public Instructor Instructor { get; set; } 
        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // Hierarchical model
        public List<CourseModules> Modules { get; set; } = new List<CourseModules>();
        protected Course() 
        {
        }
        public override string ToString()
        {
            return $"\n Course ID :{CourseId}, Course Name : {CourseName} , Current Enrollments : {CurrentEnrollments}";
        }

        protected Course(int courseId, string courseName, string category, string courseType) : this()
        {
            CourseId = courseId; CourseName = courseName ; Category = category; CourseType = courseType;
        }
        public List<string> EnrolledUsernames { get; set; } = new List<string>();

        // Default logic that works for most courses
        public virtual bool canEnroll(Student student)
        {
            if (EnrolledUsernames.Count >= MaxSeats)
            {
                Console.WriteLine($"Error: Course '{CourseName}' is full.");
                return false;
            }
            if (EnrolledUsernames.Contains(student.username))
            {
                Console.WriteLine($"Error: Student {student.username} is already enrolled.");
                return false;
            }
            return true;
        }

        public virtual void Enroll(Student student)
        {
            if (canEnroll(student))
            {
                EnrolledUsernames.Add(student.username);
                Console.WriteLine($"Successfully enrolled {student.username} in {CourseName}.");
            }
        }

        public virtual void Drop(Student student)
        {
            if (EnrolledUsernames.Contains(student.username))
            {
                EnrolledUsernames.Remove(student.username);
                Console.WriteLine($"{student.username} has been dropped from {CourseName}.");
            }
        }
        public abstract int GetAvailableSeats(Student student);

        public abstract bool MatchesSearch(string searchWord);
        // Search in Title, Description, Category, InstructorName ---  (not case sensitive)
        public abstract string GetSearchSummary();

        public abstract void AddRating(int stars, string review);
        // Validate stars are 1-5
        // add to ratings list
        // add review to reviews list
        public abstract double GetAverageRating();
        // Calculate average of ratings list (return 0 if empty)

        public abstract int GetRatingCount();
        // Return total count of ratings

        

    }
}
