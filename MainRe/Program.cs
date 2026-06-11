using System;
using System.IO;
using System.Reflection;

namespace Main_proj
{
    class Program
    {
        static void Main()
        {
            string dllPathStudent = Path.Combine("DLL", "StudentLibrary.dll");
            string dllPathGroup = Path.Combine("DLL", "AcademyGroupLibrary.dll");

            Assembly studentAsm = Assembly.LoadFrom(dllPathStudent);
            Assembly groupAsm = Assembly.LoadFrom(dllPathGroup);

            Type studentType = studentAsm.GetType("StudentLibrary.Student")!;
            Type groupType = groupAsm.GetType("AcademyGroupLibrary.AcademyGroup")!;

            object group = Activator.CreateInstance(groupType)!;

            object s1 = Activator.CreateInstance(studentType, new object[] { "Ваня", "Ваньовський", 20, "123-456", 89.5, 101 })!;
            object s2 = Activator.CreateInstance(studentType, new object[] { "Петя", "Петревський", 19, "654-321", 92.3, 101 })!;
            object s3 = Activator.CreateInstance(studentType, new object[] { "Оля", "Олійник", 21, "111-222", 85.0, 102 })!;

            MethodInfo addMethod = groupType.GetMethod("Add")!;
            addMethod.Invoke(group, new object[] { s1 });
            addMethod.Invoke(group, new object[] { s2 });
            addMethod.Invoke(group, new object[] { s3 });

            MethodInfo printMethod = groupType.GetMethod("Print")!;
            printMethod.Invoke(group, null);

            MethodInfo searchMethod = groupType.GetMethod("Search")!;
            object? found = searchMethod.Invoke(group, new object[] { "Петревський" });
            if (found != null)
            {
                MethodInfo printStudent = studentType.GetMethod("Print")!;
                printStudent.Invoke(found, null);
            }

            MethodInfo editMethod = groupType.GetMethod("Edit")!;
            object newStudent = Activator.CreateInstance(studentType,
                new object[] { "Іван", "Ваньовський", 21, "999-000", 95.0, 101 })!;
            editMethod.Invoke(group, new object[] { "Ваньовський", newStudent });

            groupType.GetMethod("Save")!.Invoke(group, new object[] { "students.txt" });
            groupType.GetMethod("SaveXml")!.Invoke(group, new object[] { "students.xml" });
            groupType.GetMethod("SaveSoap")!.Invoke(group, new object[] { "students_soap.xml" });
            groupType.GetMethod("SaveJson")!.Invoke(group, new object[] { "students.json" });

            groupType.GetMethod("Load")!.Invoke(group, new object[] { "students.txt" });
            printMethod.Invoke(group, null);

            groupType.GetMethod("LoadXml")!.Invoke(group, new object[] { "students.xml" });
            printMethod.Invoke(group, null);

            groupType.GetMethod("LoadSoap")!.Invoke(group, new object[] { "students_soap.xml" });
            printMethod.Invoke(group, null);

            groupType.GetMethod("LoadJson")!.Invoke(group, new object[] { "students.json" });
            printMethod.Invoke(group, null);

            MethodInfo removeMethod = groupType.GetMethod("Remove")!;
            removeMethod.Invoke(group, new object[] { "Олійник" });
            Console.WriteLine("Після видалення:");
            printMethod.Invoke(group, null);
        }
    }
}
