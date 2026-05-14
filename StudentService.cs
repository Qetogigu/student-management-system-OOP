using System.Collections.Generic;
using System.Linq;
using StudentManagementSystem.Model;
using StudentManagementSystem.Exceptions;
namespace StudentManagementSystem.Services
{
    public class StudentService
    {
        private List<Student> _students = new List<Student>();
        public void AddStudent(Student s) => _students.Add(s);
        public Student GetStudent(int id) => _students.FirstOrDefault(s => s.Id == id) ?? throw new StudentNotFoundException("Student not found.");

        internal List<Student> GetAllStudents()
        {
            return _students;
        }
    }
}
        
