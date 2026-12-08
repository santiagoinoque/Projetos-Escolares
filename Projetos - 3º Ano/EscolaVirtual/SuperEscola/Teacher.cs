using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Teacher : User
    {
        private decimal t_salary;

        public List<Discipline> SubjectsTaught { get; } = new List<Discipline>();
        public List<Class> AssignedClasses { get; } = new List<Class>();
        public List<Assignment> Assignments { get; set; } = new List<Assignment>();

        public decimal Salary
        {
            get => t_salary;
            set
            {
                if (value < 0) throw new ArgumentException("O salário não pode ser negativo.");
                t_salary = value;
            }
        }

        public Teacher(int number, string name, string nif, string email, string phoneNumber, string address, DateTime birthDay, decimal salary = 0)
            : base(number, name, nif, email, phoneNumber, address, birthDay)
        {
            Salary = salary;
        }

        public bool CanTeach(string className, string disciplineName)
        {
            bool turmaAssociada = AssignedClasses.Any(c => c.Name.Equals(className, StringComparison.OrdinalIgnoreCase));
            bool disciplinaAssociada = SubjectsTaught.Any(d => d.Subject.Equals(disciplineName, StringComparison.OrdinalIgnoreCase));
            bool assignmentExiste = Assignments.Any(a => a.Class != null && a.Class.Name.Equals(className, StringComparison.OrdinalIgnoreCase) && a.Subject != null && a.Subject.Name.Equals(disciplineName, StringComparison.OrdinalIgnoreCase));
            return (turmaAssociada && disciplinaAssociada) || assignmentExiste;
        }

        public decimal CalcularMediaTurma(string className, string disciplineName)
        {
            var notas = Data.evaluationsList.Where(e => e.Teacher != null && e.Teacher.Nif == this.Nif && e.Subject.Equals(disciplineName, StringComparison.OrdinalIgnoreCase) && e.Student != null && e.Student.Class != null && e.Student.Class.Name.Equals(className, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!notas.Any()) return 0.0m;
            return Math.Round(notas.Average(e => e.Note), 2);
        }

        public override string ToString() => $"Prof. {Name} (No. {Number})";
    }
}
