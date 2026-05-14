using System;
using System.Collections.Generic;
using StudentManagementSystem.Model;
using StudentManagementSystem.Services;
using StudentManagementSystem.Exceptions;

StudentService studentService = new StudentService();
CourseService courseService = new CourseService();
GradingService gradingService = new GradingService();



try
{

    Teacher Teacher = new Teacher { Id = 10, Name = "Mr. Rukhadze" };

    Student student = new Student { Id = 1, Name = "Keto" };
    Course mathCourse = new Course { CourseId = 502, CourseName = "calculus 2" };
    Course programmingCourse = new Course { CourseId = 503, CourseName = "OOP" };


    studentService.AddStudent(student);

    courseService.AddCourse(mathCourse);



    gradingService.AddGrade(student, programmingCourse.CourseId, 95.5);
    gradingService.AddGrade(student, mathCourse.CourseId, 103.0);


}
catch (InvalidGradeException ex)
{
    Console.WriteLine($"[GRADE ERROR]: {ex.Message}");
}
catch (StudentNotFoundException ex)
{
    Console.WriteLine($"[STUDENT ERROR]: {ex.Message}");
}
catch (CourseNotFoundException ex)
{
    Console.WriteLine($"[COURSE ERROR]: {ex.Message}");
}
