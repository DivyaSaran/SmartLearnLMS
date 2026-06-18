using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartLearnLMS.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }
        public string? Username { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrolledDate { get; set; }
        public int ProgressPercent { get; set; }
        public string Status { get; set; } = "Active"; 

        // new: store when a course was completed
        public DateTime? CompletionDate { get; set; }

        // Navigation properties
        public Student? Student { get; set; } 
        public Course? Course { get; set; } 

        /* ????? Can we give User instead of Student in teh Navigation properties???????? */
        // Parameterless constructor required by EF at design time
        public Enrollment()
        {
            EnrolledDate = DateTime.Now;
            ProgressPercent = 0;
            Status = "Active";
        }

        public Enrollment(int studentId, int courseId) : this() 
        {
            this.StudentId = studentId;
            this.CourseId = courseId;
            
        }

        // overload used by EnrollmentService where username is passed
        public Enrollment(string? username, int courseId) : this()
        {
            this.Username = username;
            this.CourseId = courseId;
           
        }

        public override string ToString()
        {
            return $"(  User: {Username}, Course ID: {CourseId}, Date Of Enrollment: {EnrolledDate}, Course Progress: {ProgressPercent})";
        }

    }
}
