using System;
using System.Collections.Generic;
using System.Text;

namespace _01_GenericStorageManager.Models
{
    internal class Student
    {
        public string FullName { get; set; }

        public Student(string fullName)
        {
            FullName = fullName;
        }
        public Student()
        {
            
        }
        public override string ToString()
        {
            return FullName;
        }
    }
}
