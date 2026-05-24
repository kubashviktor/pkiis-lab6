using System;

namespace Lab6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            string filename = "student_data.json";

            Student student1 = new Student("Іван Франко");
            student1.Exams.Add(new Exam("Математика", 95, new DateTime(2026, 5, 20)));
            
            Console.WriteLine("Поточні дані студента:");
            student1.PrintInfo();
            Console.WriteLine();

            student1.AddFromConsole();
            
            Console.WriteLine("\nДані після додавання:");
            student1.PrintInfo();
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("Тестування DeepCopy()...");
            Student studentCopy = student1.DeepCopy();
            
            student1.Name = "Тарас Шевченко";
            student1.Exams[0].SubjectName = "Фізика";
            
            Console.WriteLine("\nОригінал після змін:");
            student1.PrintInfo();
            Console.WriteLine("\nСтворена копія (має залишитись без змін):");
            studentCopy.PrintInfo();
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("Збереження копії у файл (методом екземпляру)...");
            studentCopy.Save(filename);

            Student studentLoaded = new Student("Порожній Студент");
            Console.WriteLine("Завантаження з файлу (методом екземпляру)...");
            studentLoaded.Load(filename);
            studentLoaded.PrintInfo();
            Console.WriteLine(new string('-', 40));

            string staticFilename = "student_static_data.json";
            Console.WriteLine("Статичне збереження об'єкту оригіналу у файл...");
            Student.Save(staticFilename, student1);

            Student staticLoadedStudent = new Student("Ще один порожній студент");
            Console.WriteLine("Статичне відновлення об'єкту з файлу...");
            Student.Load(staticFilename, staticLoadedStudent);
            staticLoadedStudent.PrintInfo();

            Console.ReadLine();
        }
    }
}