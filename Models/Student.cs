using System;

namespace VPLAssistPlus.Models
{
    public class Student
    {
        // Properties with encapsulation
        public int ID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public double Marks { get; set; }
        public string Course { get; set; }

        // Default Constructor
        public Student()
        {
            ID = 0;
            Name = string.Empty;
            Email = string.Empty;
            Age = 0;
            Marks = 0.0;
            Course = string.Empty;
        }

        // Parameterized Constructor
        public Student(int id, string name, string email, int age, double marks, string course)
        {
            ID = id;
            Name = name;
            Email = email;
            Age = age;
            Marks = marks;
            Course = course;
        }

        // Method to get grade based on marks
        public string GetGrade()
        {
            if (Marks > 100 || Marks < 0) return "Invalid"; // Handle edge cases
            if (Marks >= 88) return "A";
            if (Marks >= 81) return "B+";
            if (Marks >= 74) return "B";
            if (Marks >= 67) return "C+";
            if (Marks >= 60) return "C";

            return "F"; // Everything below 60
        }

        // Override ToString for easy display
        public override string ToString()
        {
            return $"{ID} - {Name} ({Course}) - {Marks}%";
        }
    }
}