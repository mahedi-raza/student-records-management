using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using VPLAssistPlus.Models;

namespace VPLAssistPlus.Services
{
    public class DataService
    {
        private string filePath;
        private List<Student> students;

        // Constructor
        public DataService()
        {
            // Set file path in Data folder
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            // Create Data folder if it doesn't exist
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            filePath = Path.Combine(dataFolder, "students.json");
            students = new List<Student>();
        }

        // Load students from JSON file
        public List<Student> LoadStudents()
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    students = JsonConvert.DeserializeObject<List<Student>>(json) ?? new List<Student>();
                }
                else
                {
                    students = new List<Student>();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading students: " + ex.Message);
            }

            return students;
        }

        // Save students to JSON file
        public void SaveStudents(List<Student> studentList)
        {
            try
            {
                string json = JsonConvert.SerializeObject(studentList, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving students: " + ex.Message);
            }
        }

        // Get all students
        public List<Student> GetAllStudents()
        {
            return students;
        }

        // Add new student
        public void AddStudent(Student student)
        {
            students.Add(student);
            SaveStudents(students);
        }

        // Update existing student
        public void UpdateStudent(Student updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.ID == updatedStudent.ID);
            if (student != null)
            {
                student.Name = updatedStudent.Name;
                student.Email = updatedStudent.Email;
                student.Age = updatedStudent.Age;
                student.Marks = updatedStudent.Marks;
                student.Course = updatedStudent.Course;
                SaveStudents(students);
            }
        }

        // Delete student
        public void DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.ID == id);
            if (student != null)
            {
                students.Remove(student);
                SaveStudents(students);
            }
            else
            {
                throw new Exception($"Student with ID {id} not found");
            }
        }

        // Search students by name
        public List<Student> SearchByName(string name)
        {
            return students.Where(s => s.Name.ToLower().Contains(name.ToLower())).ToList();
        }

        // Get average marks
        public double GetAverageMarks()
        {
            if (students.Count == 0) return 0;
            return students.Average(s => s.Marks);
        }

        // Get top student
        public Student GetTopStudent()
        {
            return students.OrderByDescending(s => s.Marks).FirstOrDefault();
        }

        // Get next available ID
        public int GetNextID()
        {
            if (students.Count == 0) return 1;
            return students.Max(s => s.ID) + 1;
        }
    }
}