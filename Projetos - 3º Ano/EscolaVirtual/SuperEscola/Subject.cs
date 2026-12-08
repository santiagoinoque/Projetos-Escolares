using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public static class Subject
    {
        public static List<string> GetSubjects() => new List<string> { "Matemática", "Português", "Física Química", "Inglês", "Programação", "Educação Física", "Mecatrónica", "Redes de Comunicação", "Eletrónica", "Direitos Jurídicos", "Arquitetura de Computador", "Sistemas Operativos", "Área de Integração", "Orientação Educativa" };
        public static bool IsValidSubject(string subjectName) => !string.IsNullOrWhiteSpace(subjectName) && GetSubjects().Any(s => s.Equals(subjectName.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
