using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Evaluation
    {
        private decimal e_note;

        public DateTime Date { get; set; }
        public Teacher Teacher { get; set; }
        public Student Student { get; set; }
        public string Subject { get; set; }
        public string Moment { get; set; }
        public decimal Note
        {
            get => e_note;
            set
            {
                if (value < 0 || value > 20) throw new ArgumentOutOfRangeException(nameof(value), "A nota tem de estar entre 0 e 20.");
                e_note = value;
            }
        }

        public Evaluation(DateTime date, Teacher teacher, Student student, string subject, decimal note, string moment = "Avaliação Contínua")
        {
            Date = date;
            Teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
            Student = student ?? throw new ArgumentNullException(nameof(student));
            Subject = subject;
            Note = note;
            Moment = moment;
        }

        public override string ToString() => $"{Date:dd/MM/yyyy} - {Subject} [{Moment}]: {Note:0.0} val";
    }
}
