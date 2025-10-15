using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGradingTask
{
    public class Student
    {
        public string Name { get; set; }
        public List<int> Scores { get; set; } = new List<int>();
        public void AddScore(int score)
        {
            Scores.Add(score);
        }
        public double GetAverage()
        {
            if (Scores.Count == 0) return 0;
            double total = 0;
            foreach (int i in Scores)
            {
                total += i;
            }
            return total / Scores.Count;
        }

        public string GetGrade()
        {
            double average = GetAverage();
            if (average >= 70)
                return "A";
            else if (average >= 50)
                return "B";
            else
                return "C";
        }
    }
    public class Program
    {
        static void Main(string[] args)
        {
            Student Pupil1 = new Student();
            Pupil1.Name = "Tioluwani";
            Pupil1.AddScore(90);
            Pupil1.AddScore(90);
            Pupil1.AddScore(90);

            Student Pupil2 = new Student();
            Pupil2.Name = "Ore";
            Pupil2.AddScore(30);
            Pupil2.AddScore(45);
            Pupil2.AddScore(51);

            Student Pupil3 = new Student();
            Pupil3.Name = "Anna";
            Pupil3.AddScore(70);
            Pupil3.AddScore(57);
            Pupil3.AddScore(66);

            Student Pupil4 = new Student();
            Pupil4.Name = "Habby";
            Pupil4.AddScore(82);
            Pupil4.AddScore(76);
            Pupil4.AddScore(31);

            Student Pupil5 = new Student();
            Pupil5.Name = "Tiimie";
            Pupil5.AddScore(58);
            Pupil5.AddScore(45);
            Pupil5.AddScore(36);

            Console.WriteLine("Name: " + Pupil1.Name);
            Console.WriteLine("Average: " + Pupil1.GetAverage());
            Console.WriteLine("Grade: " + Pupil1.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + Pupil2.Name);
            Console.WriteLine("Average: " + Pupil2.GetAverage());
            Console.WriteLine("Grade: " + Pupil2.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + Pupil3.Name);
            Console.WriteLine("Average: " + Pupil3.GetAverage());
            Console.WriteLine("Grade: " + Pupil3.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + Pupil4.Name);
            Console.WriteLine("Average: " + Pupil4.GetAverage());
            Console.WriteLine("Grade: " + Pupil4.GetGrade());
            Console.WriteLine();

            Console.WriteLine("Name: " + Pupil5.Name);
            Console.WriteLine("Average: " + Pupil5.GetAverage());
            Console.WriteLine("Grade: " + Pupil5.GetGrade());
        }
    }
}