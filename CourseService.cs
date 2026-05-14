using System;
using System.Collections.Generic;
using System.Linq;
using StudentManagementSystem.Model;
using StudentManagementSystem.Exceptions;

namespace StudentManagementSystem.Services
{
    public class CourseService
    {
        private List<Course> _courses = new List<Course>();

        public void AddCourse(Course course)
        {
            _courses.Add(course);
        }

        public Course GetCourseById(int id)
        {
            var course = _courses.FirstOrDefault(c => c.CourseId == id);
            if (course == null)
            {
                throw new CourseNotFoundException($"Course with ID {id} was not found.");
            }
            return course;
        }

        public List<Course> GetAllCourses()
        {
            return _courses;
        }
    }
}