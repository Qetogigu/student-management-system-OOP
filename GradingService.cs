using System.Linq;
using StudentManagementSystem.Interfaces;
using StudentManagementSystem.Model;
using StudentManagementSystem.Exceptions;
namespace StudentManagementSystem.Services
{
    public class GradingService : IGradingService
    {
        public void AddGrade(Student student, int courseId, double score)
        {
            if (score < 0 || score > 100) throw new InvalidGradeException("Grade must be between 0and 100.");
            student.Grades.Add(new Grade { CourseId = courseId, Score = score });
        }
        public double CalculateAverage(Student student) => student.Grades.Any() ? student.Grades.Average(g => g.Score) : 0;
    }
}