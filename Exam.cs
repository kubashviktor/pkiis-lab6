using System;

namespace Lab6
{
    [Serializable]
    public class Exam
    {
        public string SubjectName { get; set; }
        public int Grade { get; set; }
        public DateTime ExamDate { get; set; }

        public Exam() 
        {
            SubjectName = "Невідомо";
            Grade = 0;
            ExamDate = DateTime.Now;
        }

        public Exam(string subjectName, int grade, DateTime examDate)
        {
            SubjectName = subjectName;
            Grade = grade;
            ExamDate = examDate;
        }

        public override string ToString()
        {
            return $"Предмет: {SubjectName}, Оцінка: {Grade}, Дата: {ExamDate.ToShortDateString()}";
        }
    }
}