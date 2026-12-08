using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Student : User
    {
        private string s_guardianContact;
        private Class s_class;
        private Card s_card;

        public List<Absence> Faltas { get; } = new List<Absence>();
        public List<Absence> Absences => Faltas;

        public string GuardianContact { get => s_guardianContact; set => s_guardianContact = value; }
        public Class Class { get => s_class; set => s_class = value; }
        public Card Card { get => s_card; set => s_card = value; }

        public Student(int number, string name, string nif, string email, string phoneNumber, string address, DateTime birthDay, string guardianContact = "")
            : base(number, name, nif, email, phoneNumber, address, birthDay)
        {
            GuardianContact = guardianContact;
            Card = new Card($"CARTAO-{number}", name, this, 0.00m);
        }

        public int TotalHorasFaltasPorDisciplina(Discipline disc, bool apenasInjustificadas = false)
        {
            if (disc == null) return 0;
            return Faltas.Where(f => f.Discipline != null && f.Discipline.ID == disc.ID && (!apenasInjustificadas || !f.IsJustified)).Sum(f => f.Hours);
        }

        public decimal CalcularMediaGeral()
        {
            var notas = Data.evaluationsList.Where(e => e.Student != null && e.Student.Nif == this.Nif).ToList();
            if (!notas.Any()) return 0.0m;
            return Math.Round(notas.Average(e => e.Note), 2);
        }

        public decimal CalcularMediaPorDisciplina(string nomeDisciplina)
        {
            var notas = Data.evaluationsList.Where(e => e.Student != null && e.Student.Nif == this.Nif && e.Subject.Equals(nomeDisciplina, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!notas.Any()) return 0.0m;
            return Math.Round(notas.Average(e => e.Note), 2);
        }

        public override string ToString() => $"{Number} - {Name} ({Class?.Name ?? "Sem Turma"})";
    }
}
