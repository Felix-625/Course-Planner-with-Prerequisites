using System;
using System.Collections.Generic;
using System.Linq;

namespace CoursePlanner
{
    class Course
    {
        public string Code { get; }
        public string Name { get; }
        public List<string> Prerequisites { get; }
        public string TimeSlot { get; } // Example: "Mon 09-11"

        public Course(string code, string name, List<string> prerequisites, string timeSlot)
        {
            Code = code.ToUpper();
            Name = name;
            Prerequisites = prerequisites.Select(p => p.ToUpper()).ToList();
            TimeSlot = timeSlot;
        }

        // Check if prerequisites are met
        public bool CanEnroll(List<string> completedCourses, out string reason)
        {
            var missing = Prerequisites.Except(completedCourses.Select(c => c.ToUpper())).ToList();
            if (missing.Any())
            {
                reason = "Missing prerequisites: " + string.Join(", ", missing);
                return false;
            }
            reason = null;
            return true;
        }

        // Check if course has a conflict with already approved courses
        public bool HasConflict(List<Course> approvedCourses, out string reason)
        {
            if (approvedCourses.Any(c => c.TimeSlot.Equals(TimeSlot, StringComparison.OrdinalIgnoreCase)))
            {
                reason = $"Time conflict with {approvedCourses.First(c => c.TimeSlot == TimeSlot).Code}";
                return true;
            }
            reason = null;
            return false;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Course Planner with Prerequisites ");

            // Step 1: Build course catalog
            List<Course> catalog = new List<Course>
            {
                new Course("CS101", "Intro to Computing", new List<string>(), "Mon 09-11"),
                new Course("CS102", "Data Structures", new List<string>{"CS101"}, "Tue 09-11"),
                new Course("CS103", "Algorithms", new List<string>{"CS102"}, "Wed 09-11"),
                new Course("MATH101", "Calculus I", new List<string>(), "Mon 09-11"),
                new Course("MATH102", "Calculus II", new List<string>{"MATH101"}, "Thu 09-11")
            };

            // Step 2: Completed courses
            Console.Write("Enter completed courses (codes, space-separated): ");
            List<string> completed = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.ToUpper())
                .ToList();

            // Step 3: Requested courses
            Console.Write("Enter requested courses (codes, space-separated): ");
            List<string> requested = Console.ReadLine()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(c => c.ToUpper())
                .ToList();

            // Step 4: Check enrollment
            List<Course> approved = new List<Course>();

            Console.WriteLine("\n=== Enrollment Results ===");

            foreach (string reqCode in requested)
            {
                Course course = catalog.FirstOrDefault(c => c.Code == reqCode);
                if (course == null)
                {
                    Console.WriteLine($"{reqCode}: Rejected — Course not found in catalog.");
                    continue;
                }

                // Check prerequisites
                if (!course.CanEnroll(completed, out string prereqReason))
                {
                    Console.WriteLine($"{reqCode}: Rejected — {prereqReason}");
                    continue;
                }

                // Check schedule conflict
                if (course.HasConflict(approved, out string conflictReason))
                {
                    Console.WriteLine($"{reqCode}: Rejected — {conflictReason}");
                    continue;
                }

                // Approve
                approved.Add(course);
                Console.WriteLine($"{reqCode}: Approved");
            }

            // Step 5: Final approved list
            Console.WriteLine("\nApproved Courses:");
            foreach (var c in approved)
            {
                Console.WriteLine($"{c.Code} - {c.Name} ({c.TimeSlot})");
            }
        }
    }
}
