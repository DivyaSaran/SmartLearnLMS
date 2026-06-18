using System;
using System.Collections.Generic;
using System.Linq; // Added for .Average() and .Any()

namespace SmartLearnLMS.Models
{
    public class OnlineCourse : Course
    {
        public int VideoDurationMinutes { get; set; }
        public string StreamingUrl { get; set; }

        // Constructors required for EF Core and clean object instantiation
        public OnlineCourse() : base() { }

        public OnlineCourse(int courseId, string courseName, string category, string courseType, int videoDurationMinutes, string streamingUrl)
            : base(courseId, courseName, category, courseType)
        {
            VideoDurationMinutes = videoDurationMinutes;
            StreamingUrl = streamingUrl;
        }

        public override bool MatchesSearch(string searchWord)
        {
            if (string.IsNullOrWhiteSpace(searchWord)) return false;

            return (CourseName ?? "").Contains(searchWord, StringComparison.OrdinalIgnoreCase) ||
                   (Category ?? "").Contains(searchWord, StringComparison.OrdinalIgnoreCase);
        }

        public override string GetSearchSummary()
            => $"[{CourseId}] {CourseName} (Online) - Category: {Category ?? "Uncategorized"}";

        public override void AddRating(int stars, string review)
        {
            if (stars >= 1 && stars <= 5)
            {
                Ratings.Add(stars);
            }
            if (!string.IsNullOrWhiteSpace(review))
            {
                Reviews.Add(review);
            }
        }

        public override double GetAverageRating() => Ratings.Count > 0 ? Ratings.Average() : 0.0;

        public override int GetRatingCount() => Ratings.Count;

        public override void Enroll(Student student)
        {
            if (canEnroll(student))
            {
                EnrolledUsernames.Add(student.username);
                Console.WriteLine($"Successfully enrolled {student.username} in {CourseName}.");
            }
        }

        public override int GetAvailableSeats(Student student) => MaxSeats - EnrolledUsernames.Count;
    }
}