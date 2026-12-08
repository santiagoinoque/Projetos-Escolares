using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public class Assignment
    {
        public Class Class { get; set; }
        public Discipline Subject { get; set; }

        public Assignment(Class turma, Discipline subject)
        {
            Class = turma;
            Subject = subject;
        }
    }
}
