using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Lab6
{
    [Serializable]
    public class Student
    {
        public string Name { get; set; }
        public List<Exam> Exams { get; set; }

        public Student()
        {
            Name = "Невідомий студент";
            Exams = new List<Exam>();
        }

        public Student(string name)
        {
            Name = name;
            Exams = new List<Exam>();
        }

        public Student DeepCopy()
        {
            MemoryStream ms = null;
            try
            {
                ms = new MemoryStream();
                JsonSerializer.Serialize(ms, this);
                ms.Position = 0;
                return JsonSerializer.Deserialize<Student>(ms);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при глибокому копіюванні: {ex.Message}");
                return null;
            }
            finally
            {
                if (ms != null)
                {
                    ms.Close();
                }
            }
        }

        public bool Save(string filename)
        {
            FileStream fs = null;
            try
            {
                fs = new FileStream(filename, FileMode.Create);
                JsonSerializer.Serialize(fs, this);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при збереженні у файл: {ex.Message}");
                return false;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
            }
        }

        public bool Load(string filename)
        {
            FileStream fs = null;
            try
            {
                fs = new FileStream(filename, FileMode.Open);
                Student tempStudent = JsonSerializer.Deserialize<Student>(fs);
                
                if (tempStudent != null)
                {
                    this.Name = tempStudent.Name;
                    this.Exams = tempStudent.Exams;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при завантаженні з файлу: {ex.Message}");
                return false;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
            }
        }

        public static bool Save(string filename, Student obj)
        {
            FileStream fs = null;
            try
            {
                fs = new FileStream(filename, FileMode.Create);
                JsonSerializer.Serialize(fs, obj);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при статичному збереженні: {ex.Message}");
                return false;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
            }
        }

        public static bool Load(string filename, Student obj)
        {
            FileStream fs = null;
            try
            {
                fs = new FileStream(filename, FileMode.Open);
                Student tempStudent = JsonSerializer.Deserialize<Student>(fs);
                
                if (tempStudent != null && obj != null)
                {
                    obj.Name = tempStudent.Name;
                    obj.Exams = tempStudent.Exams;
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка при статичному завантаженні: {ex.Message}");
                return false;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
            }
        }

        public bool AddFromConsole()
        {
            Console.WriteLine("--- Додавання нового екзамену ---");
            Console.WriteLine("Формат введення: Назва предмету; Оцінка; Дата (у форматі РРРР-ММ-ДД)");
            Console.WriteLine("Дозволений розділювач: ';' (крапка з комою)");
            Console.Write("Введіть дані: ");

            string input = Console.ReadLine();

            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    throw new ArgumentException("Рядок не може бути порожнім.");
                }

                string[] parts = input.Split(';');

                if (parts.Length != 3)
                {
                    throw new FormatException("Невірна кількість параметрів. Очікується 3 параметри, розділені крапкою з комою.");
                }

                string subject = parts[0].Trim();
                int grade = int.Parse(parts[1].Trim());
                DateTime date = DateTime.Parse(parts[2].Trim());

                Exam newExam = new Exam(subject, grade, date);
                
                if (this.Exams == null)
                {
                    this.Exams = new List<Exam>();
                }
                
                this.Exams.Add(newExam);
                Console.WriteLine("Екзамен успішно додано!");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка вводу: {ex.Message}. Перевірте формат і спробуйте ще раз.");
                return false;
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Студент: {Name}");
            if (Exams.Count == 0)
            {
                Console.WriteLine("Список екзаменів порожній.");
            }
            else
            {
                Console.WriteLine("Екзамени:");
                foreach (var exam in Exams)
                {
                    Console.WriteLine($" - {exam}");
                }
            }
        }
    }
}