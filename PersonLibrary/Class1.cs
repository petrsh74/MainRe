using System;

namespace PersonLibrary
{
    public class Person
    {
        protected string Name = string.Empty;
        protected string Surname = string.Empty;
        protected int Age;
        protected string Phone = string.Empty;

        public Person(string name, string surname, int age, string phone)
        {
            Name = name;
            Surname = surname;
            Age = age;
            Phone = phone;
        }

        public Person() { }

        public virtual void Print()
        {
            Console.WriteLine($"Ім'я: {Name}, Прізвище: {Surname}, Вік: {Age}, Телефон: {Phone}");
        }

        public string NameProp { get => Name; set => Name = value; }
        public string SurnameProp { get => Surname; set => Surname = value; }
        public int AgeProp { get => Age; set => Age = value; }
        public string PhoneProp { get => Phone; set => Phone = value; }
    }
}
