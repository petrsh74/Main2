using AcademyGroupLibrary;
using StudentLibrary;
using System;

namespace Main_proj
{
    class MainClass
    {
        static void Main()
        {
            AcademyGroup group = new AcademyGroup();
            group.Add(new Student("Ваня", "Ваньовський", 20, "123-456", 89.5, 101));
            group.Add(new Student("Петя", "Петревський", 19, "654-321", 92.3, 101));
            group.Add(new Student("Оля", "Олійник", 21, "111-222", 85.0, 102));

            foreach (Student s in group)
            {
                s.Print();
                Console.WriteLine("-------------------");
            }

            Console.WriteLine("\nПошук Петревський:");
            group.Search("Петревський")?.Print();

            Console.WriteLine("\nРедагування Ваньовський:");
            group.Edit("Ваньовський", new Student("Іван", "Ваньовський", 21, "999-000", 95.0, 101));

            Console.WriteLine("\nЗбереження CSV");
            group.Save("students.txt");

            Console.WriteLine("\nЗбереження XML");
            group.SaveXml("students.xml");

            Console.WriteLine("\nЗбереження SOAP");
            group.SaveSoap("students_soap.xml");

            Console.WriteLine("\nЗбереження JSON");
            group.SaveJson("students.json");

            Console.WriteLine("\nЗавантаження з CSV");
            group.Load("students.txt");
            group.Print();

            Console.WriteLine("\nЗавантаження з XML");
            group.LoadXml("students.xml");
            group.Print();

            Console.WriteLine("\nЗавантаження з SOAP");
            group.LoadSoap("students_soap.xml");
            group.Print();

            Console.WriteLine("\nЗавантаження з JSON");
            group.LoadJson("students.json");
            group.Print();

            Console.WriteLine("\nВидалення 'Олійник'");
            group.Remove("Олійник");
            Console.WriteLine("Після видалення:");
            group.Print();
        }
    }
}