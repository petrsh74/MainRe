using PersonLibrary;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.Serialization;
using System.Xml.Linq;

namespace StudentLibrary
{
    [DataContract(Name = "Student", Namespace = "http://academy.group/types")]
    public class Student : Person, IComparable<Student>
    {
        protected double GradePointAverage;
        protected int GroupNumber;

        public Student() { }
        public Student(string name, string surname, int age, string phone,
                       double gpa, int groupNumber)
            : base(name, surname, age, phone)
        {
            GradePointAverage = gpa;
            GroupNumber = groupNumber;
        }

        public override void Print()
        {
            base.Print();
            Console.WriteLine($"Середній бал: {GradePointAverage}, Номер групи: {GroupNumber}");
        }

        [DataMember] public double GPA { get => GradePointAverage; set => GradePointAverage = value; }
        [DataMember] public int GroupNumberProp { get => GroupNumber; set => GroupNumber = value; }
        [DataMember] public string NameSer { get => Name; set => Name = value; }
        [DataMember] public string SurnameSer { get => Surname; set => Surname = value; }
        [DataMember] public int AgeSer { get => Age; set => Age = value; }
        [DataMember] public string PhoneSer { get => Phone; set => Phone = value; }

        public int CompareTo(Student? other)
        {
            if (other == null) return 1;
            return GPA.CompareTo(other.GPA);
        }

        public class StudentComparerBySurname : IComparer<Student>
        {
            public int Compare(Student? x, Student? y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return -1;
                if (y == null) return 1;
                return string.Compare(x.SurnameProp, y.SurnameProp, StringComparison.Ordinal);
            }
        }
    }
}
