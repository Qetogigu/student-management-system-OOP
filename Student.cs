using System;
using System.Collections.Generic;
using StudentManagementSystem.Interfaces;

namespace StudentManagementSystem.Model
{
    public class Student : Person, IPrintable
    {
        public List<Grade> Grades { get; set; } = new List<Grade>();

        public void PrintDetails()
        {
            Console.WriteLine($"[STUDENT] ID: {Id} | Name: {Name}");
        }
    }
}