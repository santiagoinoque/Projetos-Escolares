using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SuperEscola
{
    public class Course
    {
        private int cs_id;
        private string cs_name;

        public List<Class> Classes { get; } = new List<Class>();

        public int ID
        {
            get => cs_id;
            set
            {
                if (value <= 0) throw new ArgumentException("ID do curso tem de ser superior a zero");
                cs_id = value;
            }
        }
        public string Name
        {
            get => cs_name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Nome do curso não pode estar vazio");
                cs_name = value;
            }
        }

        public Course(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public override string ToString() => Name;
    }
}
