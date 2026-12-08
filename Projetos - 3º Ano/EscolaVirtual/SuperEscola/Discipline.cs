using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SuperEscola
{
    public class Discipline
    {
        private int d_id;
        private string d_subject;
        private int d_totalHours;

        public int ID
        {
            get => d_id;
            set
            {
                if (value <= 0) throw new ArgumentException("ID da disciplina tem de ser superior a zero.");
                d_id = value;
            }
        }
        public string Subject
        {
            get => d_subject;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nome da disciplina não pode estar vazio.");
                d_subject = value;
            }
        }
        public string Name { get => Subject; set => Subject = value; }
        public int TotalHours
        {
            get => d_totalHours;
            set
            {
                if (value <= 0) throw new ArgumentException("A carga horária tem de ser positiva.");
                d_totalHours = value;
            }
        }

        public Discipline(int id, string name, int totalHours)
        {
            ID = id;
            Subject = name;
            TotalHours = totalHours;
        }

        public override string ToString() => $"{Subject} ({TotalHours}h)";
    }
}