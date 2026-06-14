using OOPWeek5;
using System;
using System.Runtime.CompilerServices;

namespace OOPWeek5
{
    public class Student : People
    {
        private double cgpa;
        public Student(string name, string id, int age, double cgpa) : base(name, id, age)
        {
            this.cgpa = cgpa;
        }
    }
}