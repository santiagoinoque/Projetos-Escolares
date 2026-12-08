using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperEscola
{
    public static class Data
    {
        public static User loggedUser { get; set; }

        public static List<Administrator> administratorsList { get; } = new List<Administrator>();
        public static List<Student> studentsList { get; } = new List<Student>();
        public static List<Teacher> teachersList { get; } = new List<Teacher>();
        public static List<Course> coursesList { get; } = new List<Course>();
        public static List<Class> classesList { get; } = new List<Class>();
        public static List<Discipline> disciplinesList { get; } = new List<Discipline>();
        public static List<Evaluation> evaluationsList { get; } = new List<Evaluation>();
        public static List<PendingChange> PendingChanges { get; set; } = new List<PendingChange>();
        public static List<SchoolMessage> messagesList { get; } = new List<SchoolMessage>();

        public static Administrator defaultAdmin = new Administrator(1, "Administrador Geral", "272215368", "admin@escola.pt", "912345678", "Secretaria", new DateTime(1980, 1, 1));

        public static void AddMessage(SchoolMessage msg)
        {
            if (messagesList != null && msg != null)
            {
                messagesList.Add(msg);
            }
        }

        public static void InitializeData()
        {
            if (classesList.Count > 0 || disciplinesList.Count > 0) return;

            administratorsList.Add(defaultAdmin);

            Course courseTGPSI = new Course(1, "TGPSI");
            Course courseElectronic = new Course(2, "Eletrónica");
            coursesList.Add(courseTGPSI);
            coursesList.Add(courseElectronic);

            Discipline discMat = new Discipline(1, "Matemática", 120);
            Discipline discPort = new Discipline(2, "Português", 120);
            Discipline discIng = new Discipline(3, "Inglês", 100);
            Discipline discFq = new Discipline(4, "Físico-Química", 100);
            Discipline discEd = new Discipline(5, "Educação Física", 80);
            disciplinesList.AddRange(new[] { discMat, discPort, discIng, discFq, discEd });

            Class turma10 = new Class("Turma A", "10", courseTGPSI, 28);
            Class turma11 = new Class("Turma B", "11", courseTGPSI, 28);
            turma10.Disciplines.AddRange(new[] { discMat, discPort, discIng, discFq, discEd });
            turma11.Disciplines.AddRange(new[] { discMat, discPort, discIng, discFq, discEd });
            classesList.AddRange(new[] { turma10, turma11 });
            courseTGPSI.Classes.AddRange(new[] { turma10, turma11 });

            Teacher prof = new Teacher(1001, "António Silva", "234567899", "antonio@escola.pt", "961234567", "Lisboa", new DateTime(1980, 3, 15), 1500m);
            prof.SubjectsTaught.Add(discMat);
            prof.AssignedClasses.Add(turma10);
            teachersList.Add(prof);

            Student aluno = new Student(123456, "Francisco Agostinho", "256789126", "francisco@escola.pt", "912345679", "Lisboa", new DateTime(2006, 5, 20));
            aluno.Card?.Deposit(15.50m);
            aluno.Class = turma10;
            turma10.AddStudent(aluno);
            studentsList.Add(aluno);

            evaluationsList.Add(new Evaluation(DateTime.Now, prof, aluno, discMat.Name, 16.5m, "1º Período - Teste Escrito"));
            messagesList.Add(new SchoolMessage(prof, aluno, "Bem-vindo!", "Não esqueças o material.", DateTime.Now.AddDays(-1)));
        }
    }
}