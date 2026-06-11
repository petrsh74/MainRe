using StudentLibrary;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace AcademyGroupLibrary
{
    public class AcademyGroup : IEnumerable, IEnumerator
    {
        private ArrayList students;
        private int position = -1;

        public AcademyGroup() => students = new ArrayList();

        public void Add(Student student) => students.Add(student);

        public void Remove(string surname)
        {
            for (int i = students.Count - 1; i >= 0; i--)
                if (((Student)students[i]!).SurnameProp == surname)
                {
                    students.RemoveAt(i);
                    break;
                }
        }

        public void Edit(string surname, Student newData)
        {
            for (int i = 0; i < students.Count; i++)
                if (((Student)students[i]!).SurnameProp == surname)
                {
                    students[i] = newData;
                    break;
                }
        }

        public Student? Search(string surname)
        {
            foreach (Student s in students)
                if (s.SurnameProp == surname) return s;
            return null;
        }

        public void Print()
        {
            foreach (Student s in students)
            {
                s.Print();
                Console.WriteLine("-------------------");
            }
        }

        public void Save(string filePath)
        {
            using StreamWriter sw = new(filePath, false);
            foreach (Student s in students)
                sw.WriteLine($"{s.NameProp};{s.SurnameProp};{s.AgeProp};{s.PhoneProp};{s.GPA};{s.GroupNumberProp}");
        }

        public void Load(string filePath)
        {
            students.Clear();
            if (!File.Exists(filePath)) return;
            foreach (var line in File.ReadAllLines(filePath))
            {
                var p = line.Split(';');
                if (p.Length == 6)
                    students.Add(new Student(p[0], p[1], int.Parse(p[2]), p[3], double.Parse(p[4]), int.Parse(p[5])));
            }
        }

        private List<Student> ToList() => students.Cast<Student>().ToList();

        public void SaveXml(string filePath)
        {
            var serializer = new XmlSerializer(typeof(List<Student>));
            using var writer = XmlWriter.Create(filePath, new XmlWriterSettings { Indent = true });
            serializer.Serialize(writer, ToList());
        }

        public void LoadXml(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var serializer = new XmlSerializer(typeof(List<Student>));
            using FileStream fs = new(filePath, FileMode.Open);
            students = new ArrayList((List<Student>)serializer.Deserialize(fs)!);
        }

        public void SaveSoap(string filePath)
        {
            var serializer = new DataContractSerializer(typeof(List<Student>));
            using var writer = XmlWriter.Create(filePath, new XmlWriterSettings { Indent = true });
            serializer.WriteObject(writer, ToList());
        }

        public void LoadSoap(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var serializer = new DataContractSerializer(typeof(List<Student>));
            using var reader = XmlReader.Create(filePath);
            students = new ArrayList((List<Student>)serializer.ReadObject(reader)!);
        }

        public void SaveJson(string filePath)
        {
            var serializer = new DataContractJsonSerializer(typeof(List<Student>));
            using var ms = new MemoryStream();
            serializer.WriteObject(ms, ToList());
            File.WriteAllText(filePath, Encoding.UTF8.GetString(ms.ToArray()), Encoding.UTF8);
        }

        public void LoadJson(string filePath)
        {
            if (!File.Exists(filePath)) return;
            var bytes = Encoding.UTF8.GetBytes(File.ReadAllText(filePath));
            using var ms = new MemoryStream(bytes);
            var serializer = new DataContractJsonSerializer(typeof(List<Student>));
            students = new ArrayList((List<Student>)serializer.ReadObject(ms)!);
        }

        public IEnumerator GetEnumerator() { position = -1; return this; }
        public object Current => students[position]!;
        public bool MoveNext() { position++; return position < students.Count; }
        public void Reset() => position = -1;
    }
}
