using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Absence
    {
        public Discipline Discipline { get; set; }
        public DateTime Date { get; set; }
        public int Hours { get; set; }
        public bool IsJustified { get; set; }
        public string Reason { get; set; }

        public Absence(Discipline discipline, DateTime date, int hours, bool isJustified, string reason)
        {
            Discipline = discipline;
            Date = date;
            Hours = hours;
            IsJustified = isJustified;
            Reason = reason;
        }
    }
}
