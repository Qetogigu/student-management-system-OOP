using StudentManagementSystem.Model;

namespace StudentManagementSystem.Interfaces
{
    public interface IGradingService
    {
        void AddGrade(Student student, int courseId, double score);
        double CalculateAverage(Student student);
    }
}