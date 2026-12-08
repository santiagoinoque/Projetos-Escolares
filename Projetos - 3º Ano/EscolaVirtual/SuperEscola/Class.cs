using Microsoft.SqlServer.Server;
using SuperEscola;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SuperEscola
{
    public class Class
    {
        private string y_year;
        private string y_name;
        private Course y_course;
        private int y_maxCapacity = 30;
        private static readonly string[] AllowedYears = { "10", "11", "12" };

        public List<Student> Students { get; } = new List<Student>();
        public List<Discipline> Disciplines { get; } = new List<Discipline>();

        public string Name
        {
            get => y_name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("O nome da turma não pode ser vazio.");
                y_name = value;
            }
        }
        public string Year
        {
            get => y_year;
            set
            {
                if (!AllowedYears.Contains(value)) throw new ArgumentException("Ano inválido. Apenas 10, 11 ou 12 ano.");
                y_year = value;
            }
        }
        public Course Course
        {
            get => y_course;
            set => y_course = value ?? throw new ArgumentNullException(nameof(value), "O curso não pode ser nulo.");
        }
        public int MaxCapacity
        {
            get => y_maxCapacity;
            set
            {
                if (value <= 0) throw new ArgumentException("A capacidade máxima deve ser superior a zero.");
                if (value < Students.Count) throw new InvalidOperationException("Capacidade não pode ser inferior ao número atual de alunos.");
                y_maxCapacity = value;
            }
        }

        public Class(string name, string year, Course course, int maxCapacity = 30)
        {
            Name = name;
            Year = year;
            Course = course;
            MaxCapacity = maxCapacity;
        }

        public void AddStudent(Student student)
        {
            if (student == null) throw new ArgumentNullException(nameof(student));
            if (Students.Count >= MaxCapacity) throw new InvalidOperationException($"Turma cheia ({MaxCapacity} alunos).");
            if (Students.Any(s => s.Nif == student.Nif)) throw new InvalidOperationException("Aluno já inscrito nesta turma.");
            Students.Add(student);
        }

        public override string ToString() => $"{Year}º {Name} ({Course?.Name ?? "Sem Curso"})";
    }
}