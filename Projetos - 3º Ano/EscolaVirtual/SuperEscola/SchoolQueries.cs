using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public static class SchoolQueries
    {
        public static List<T> GenericSearch<T>(IEnumerable<T> collection, Func<T, bool> predicate) => collection?.Where(predicate).ToList() ?? new List<T>();
        public static List<Student> FilterStudents(Func<Student, bool> predicate) => Data.studentsList.Where(predicate).ToList();
        public static List<Teacher> FilterTeachers(Func<Teacher, bool> predicate) => Data.teachersList.Where(predicate).ToList();

        public static List<T> SortElements<T, TKey>(IEnumerable<T> collection, Func<T, TKey> keySelector, bool ascending = true)
        {
            if (collection == null) return new List<T>();
            return ascending ? collection.OrderBy(keySelector).ToList() : collection.OrderByDescending(keySelector).ToList();
        }

        public static List<Student> SearchStudents(string termo)
        {
            if (string.IsNullOrWhiteSpace(termo)) return Data.studentsList.ToList();
            string t = termo.Trim().ToLower();
            return Data.studentsList.Where(s => (s.Name != null && s.Name.ToLower().Contains(t)) || (s.Nif != null && s.Nif.Contains(t))).ToList();
        }

        public static List<Student> GetStudentsByClass(string className) => Data.classesList.FirstOrDefault(c => c.Name.Equals(className, StringComparison.OrdinalIgnoreCase))?.Students.ToList() ?? new List<Student>();

        public static List<Discipline> GetDisciplinesByTeacher(int teacherNumber) => Data.teachersList.FirstOrDefault(t => t.Number == teacherNumber)?.SubjectsTaught.ToList() ?? new List<Discipline>();

        public static List<Teacher> GetTeachersByClassOrDiscipline(string className, string disciplineName)
        {
            return Data.teachersList.Where(t =>
                (!string.IsNullOrEmpty(className) && t.AssignedClasses.Any(c => c.Name.Equals(className, StringComparison.OrdinalIgnoreCase))) ||
                (!string.IsNullOrEmpty(disciplineName) && t.SubjectsTaught.Any(d => d.Subject.Equals(disciplineName, StringComparison.OrdinalIgnoreCase)))
            ).Distinct().ToList();
        }

        public static List<Student> GetStudentsWithNegativeAverage()
        {
            return Data.studentsList.Where(s => {
                var notas = Data.evaluationsList.Where(e => e.Student != null && e.Student.Nif == s.Nif).ToList();
                return notas.Any() && notas.Average(e => e.Note) < 10.0m;
            }).ToList();
        }

        public static List<Student> GetStudentsWithUnjustifiedAbsences() => Data.studentsList.Where(s => s.Absences != null && s.Absences.Any(a => !a.IsJustified)).ToList();

        public static List<Transaction> SearchCardTransactions(Student student, DateTime? date = null, string movementType = null)
        {
            if (student?.Card == null) return new List<Transaction>();
            return student.Card.Transactions.Where(t => (!date.HasValue || t.Date.Date == date.Value.Date) && (string.IsNullOrEmpty(movementType) || t.Type.Equals(movementType, StringComparison.OrdinalIgnoreCase))).OrderByDescending(t => t.Date).ToList();
        }
    }
}