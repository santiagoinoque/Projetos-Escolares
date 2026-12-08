using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperEscola
{
    public partial class TeacherForm : Form
    {
        private Teacher currentTeacher;

        public TeacherForm()
        {
            InitializeComponent();
            currentTeacher = Data.loggedUser as Teacher;
            if (currentTeacher != null) this.Text = "Professor: " + currentTeacher.Name;
        }

        private void txtNif_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; }
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; }
        private void textBox2_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true; }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            txtName.ReadOnly = false; txtEmail.ReadOnly = false; txtPhone.ReadOnly = false; txtHouse.ReadOnly = false;
            if (txtHouse2 != null) txtHouse2.ReadOnly = false; btnEdit.Visible = false; if (button1 != null) button1.Visible = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentTeacher == null) return;

            string nome = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string m = txtHouse.Text.Trim();
            if (txtHouse2 != null && !string.IsNullOrWhiteSpace(txtHouse2.Text)) m += " | " + txtHouse2.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome)) { MessageBox.Show("Nome vazio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!GeralValidation.Email(email, currentTeacher)) { MessageBox.Show("Email inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!GeralValidation.PhoneNumber(phone, currentTeacher)) { MessageBox.Show("Telefone inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            int p = 0;
            try
            {
                if (nome != currentTeacher.Name) { PendingChange.AdicionarPedidoAlteracao(currentTeacher.Number, currentTeacher.Nif, "Teacher", "Nome", currentTeacher.Name, nome); p++; }
                if (email != currentTeacher.Email) { PendingChange.AdicionarPedidoAlteracao(currentTeacher.Number, currentTeacher.Nif, "Teacher", "Email", currentTeacher.Email, email); p++; }
                if (phone != currentTeacher.PhoneNumber) { PendingChange.AdicionarPedidoAlteracao(currentTeacher.Number, currentTeacher.Nif, "Teacher", "Telefone", currentTeacher.PhoneNumber, phone); p++; }
                if (m != currentTeacher.Address) { PendingChange.AdicionarPedidoAlteracao(currentTeacher.Number, currentTeacher.Nif, "Teacher", "Morada", currentTeacher.Address, m); p++; }

                if (p > 0)
                {
                    MessageBox.Show($"{p} pedido(s) submetido(s) ao Administrador.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    lblStatus2.Text = "Estado do pedido: Pendente de aprovação";
                }
                else
                {
                    MessageBox.Show("Não foram detetadas alterações.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e) => txtEmail.ForeColor = GeralValidation.Email(txtEmail.Text, currentTeacher) ? Color.Green : Color.Red;
        private void txtPhone_TextChanged(object sender, EventArgs e) => txtPhone.ForeColor = GeralValidation.PhoneNumber(txtPhone.Text, currentTeacher) ? Color.Green : Color.Red;

        private void TeacherForm_Load(object sender, EventArgs e)
        {
            if (listViewClassesSubjects.Columns.Count == 0) { listViewClassesSubjects.View = View.Details; listViewClassesSubjects.Columns.Add("Turma", 120); listViewClassesSubjects.Columns.Add("Disciplina", 150); listViewClassesSubjects.Columns.Add("Ano", 60); listViewClassesSubjects.Columns.Add("Alunos", 70); }
            if (listView2.Columns.Count == 0) { listView2.View = View.Details; listView2.Columns.Add("N.º", 60); listView2.Columns.Add("Nome", 180); listView2.Columns.Add("Nota", 70); listView2.Columns.Add("Data", 90); }
            if (listView3.Columns.Count == 0) { listView3.View = View.Details; listView3.Columns.Add("N.º", 60); listView3.Columns.Add("Nome", 180); listView3.Columns.Add("Total Horas", 90); listView3.Columns.Add("Estado", 140); }
            if (listView4.Columns.Count == 0) { listView4.View = View.Details; listView4.Columns.Add("N.º", 60); listView4.Columns.Add("Nome", 180); listView4.Columns.Add("Média", 70); listView4.Columns.Add("Total Faltas", 90); }

            lstMessages.SelectedIndexChanged += lstMessages_SelectedIndexChanged;
            btnSeen.Click += btnSeen_Click;
            btnMessageSend.Click += btnMessageSend_Click;

            LoadTeacherAssignments();
            FillProfileData();
            LoadMessages();
            LoadStartInfo();
        }

        private void btnLogout_Click(object sender, EventArgs e) => this.Close();

        private void LoadStartInfo()
        {
            if (currentTeacher == null) return;

            List<Class> tClasses = currentTeacher.AssignedClasses.Union(currentTeacher.Assignments.Where(a => a.Class != null).Select(a => a.Class)).Distinct().ToList();
            string turmasStr = tClasses.Count > 0 ? string.Join(", ", tClasses.Select(c => c.Name)) : "Sem Turmas Atribuídas";
            string anosStr = tClasses.Count > 0 ? string.Join(", ", tClasses.Select(c => $"{c.Year}º").Distinct()) : "N/A";

            if (lblClasses != null) lblClasses.Text = "Turma: " + turmasStr;
            if (lblYears != null) lblYears.Text = "Ano: " + anosStr;

            int numNovas = Data.messagesList != null ? Data.messagesList.Count(m => m.Receiver?.Nif == currentTeacher.Nif && !m.IsRead) : 0;
            if (lblMesages != null)
            {
                lblMesages.Text = numNovas > 0 ? $"{numNovas} mensagem(ns) nova(s)." : "Sem mensagens novas.";
            }
        }

        private void LoadTeacherAssignments()
        {
            if (currentTeacher == null) return;
            List<Class> tClasses = currentTeacher.AssignedClasses.Union(currentTeacher.Assignments.Where(a => a.Class != null).Select(a => a.Class)).Distinct().ToList();
            List<string> tSubjects = currentTeacher.SubjectsTaught.Select(d => d.Subject).Union(currentTeacher.Assignments.Where(a => a.Subject != null).Select(a => a.Subject.Name)).Distinct().ToList();

            if (cbbTurma != null) { cbbTurma.DataSource = new List<Class>(tClasses); cbbTurma.DisplayMember = "Name"; }
            if (cbbClass != null) { cbbClass.DataSource = new List<Class>(tClasses); cbbClass.DisplayMember = "Name"; }
            if (cbbClassMed != null) { cbbClassMed.DataSource = new List<Class>(tClasses); cbbClassMed.DisplayMember = "Name"; }
            if (cbbDisciplina != null) cbbDisciplina.DataSource = new List<string>(tSubjects);
            if (cbbDiscipline != null) cbbDiscipline.DataSource = new List<string>(tSubjects);
            if (cbbSubjectMed != null) cbbSubjectMed.DataSource = new List<string>(tSubjects);

            listViewClassesSubjects.Items.Clear();
            foreach (Class c in tClasses) foreach (string disc in tSubjects) listViewClassesSubjects.Items.Add(new ListViewItem(new[] { c.Name, disc, $"{c.Year}º", c.Students.Count.ToString() }));

            cbbTurma.SelectedIndexChanged -= cbbTurma_SelectedIndexChanged; cbbTurma.SelectedIndexChanged += cbbTurma_SelectedIndexChanged;
            cbbDisciplina.SelectedIndexChanged -= cbbDisciplina_SelectedIndexChanged; cbbDisciplina.SelectedIndexChanged += cbbDisciplina_SelectedIndexChanged;
            cbbClass.SelectedIndexChanged -= cbbClass_SelectedIndexChanged; cbbClass.SelectedIndexChanged += cbbClass_SelectedIndexChanged;
            if (cbbClassMed != null) { cbbClassMed.SelectedIndexChanged -= cbbClassMed_SelectedIndexChanged; cbbClassMed.SelectedIndexChanged += cbbClassMed_SelectedIndexChanged; }

            PopulateStudentsForGrades(); UpdateStudentsComboBoxForGrades(); PopulateStudentsForAbsences(); UpdateStudentsComboBoxForAbsences(); PopulateStudentsForAverages();
        }

        private void FillProfileData()
        {
            if (currentTeacher == null) return;
            txtName.Text = currentTeacher.Name; txtNif.Text = currentTeacher.Nif; txtBirthDate.Text = currentTeacher.BirthDay.ToShortDateString();
            txtEmail.Text = currentTeacher.Email; txtPhone.Text = currentTeacher.PhoneNumber; txtHouse.Text = currentTeacher.Address;
            if (txtClassName != null) txtClassName.Text = "Docente";
        }

        private void cbbTurma_SelectedIndexChanged(object sender, EventArgs e) { PopulateStudentsForGrades(); UpdateStudentsComboBoxForGrades(); }
        private void cbbDisciplina_SelectedIndexChanged(object sender, EventArgs e) => PopulateStudentsForGrades();

        private void UpdateStudentsComboBoxForGrades()
        {
            Class c = cbbTurma.SelectedItem as Class;
            if (cbbGradeStudent == null || c == null) { if (cbbGradeStudent != null) cbbGradeStudent.DataSource = null; return; }
            cbbGradeStudent.DataSource = c.Students.ToList(); cbbGradeStudent.DisplayMember = "Name";
        }

        private void PopulateStudentsForGrades()
        {
            listView2.Items.Clear();
            Class c = cbbTurma.SelectedItem as Class;
            string s = cbbDisciplina.SelectedItem as string;
            if (c == null || s == null) return;

            foreach (Student stu in c.Students)
            {
                List<Evaluation> notasDoAluno = Data.evaluationsList
                    .Where(ev => ev.Student?.Nif == stu.Nif && ev.Subject.Equals(s, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(ev => ev.Date)
                    .ToList();

                if (notasDoAluno.Count > 0)
                {
                    foreach (Evaluation ev in notasDoAluno)
                    {
                        listView2.Items.Add(new ListViewItem(new[] {
                    stu.Number.ToString(),
                    stu.Name,
                    ev.Note.ToString("0.00"),
                    ev.Date.ToShortDateString()
                })
                        { Tag = stu });
                    }
                }
                else
                {
                    listView2.Items.Add(new ListViewItem(new[] { stu.Number.ToString(), stu.Name, "-", "-" }) { Tag = stu });
                }
            }
        }

        private void btnSave_Click_Grades(object sender, EventArgs e)
        {
            string subj = cbbDisciplina.SelectedItem as string; Student stu = cbbGradeStudent.SelectedItem as Student;
            if (string.IsNullOrEmpty(subj) || stu == null) { MessageBox.Show("Seleciona disciplina e aluno.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (decimal.TryParse(textBox2.Text.Replace('.', ','), out decimal grade) && grade >= 0 && grade <= 20)
            {
                Data.evaluationsList.Add(new Evaluation(DateTime.Now, currentTeacher, stu, subj, grade, "Avaliação Contínua"));
                PopulateStudentsForGrades(); PopulateStudentsForAverages(); MessageBox.Show("Nota registada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information); textBox2.Clear();
            }
            else MessageBox.Show("Nota inválida.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void cbbClass_SelectedIndexChanged(object sender, EventArgs e) { PopulateStudentsForAbsences(); UpdateStudentsComboBoxForAbsences(); }

        private void UpdateStudentsComboBoxForAbsences()
        {
            Class c = cbbClass.SelectedItem as Class;
            if (cbbStudent == null || c == null) { if (cbbStudent != null) cbbStudent.DataSource = null; return; }
            cbbStudent.DataSource = c.Students.ToList(); cbbStudent.DisplayMember = "Name";
        }

        private void PopulateStudentsForAbsences()
        {
            listView3.Items.Clear();
            Class c = cbbClass.SelectedItem as Class;
            if (c == null) return;
            foreach (Student stu in c.Students)
            {
                int tot = stu.Faltas.Sum(f => f.Hours), inj = stu.Faltas.Where(f => !f.IsJustified).Sum(f => f.Hours);
                listView3.Items.Add(new ListViewItem(new[] { stu.Number.ToString(), stu.Name, tot + "h", inj > 0 ? $"{inj}h Injustificadas" : "Regular" }) { Tag = stu });
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Student stu = cbbStudent.SelectedItem as Student; string subj = cbbDiscipline?.SelectedItem as string ?? cbbDisciplina.SelectedItem as string;
            if (stu == null || string.IsNullOrEmpty(subj)) { MessageBox.Show("Seleciona aluno e disciplina.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            Discipline d = Data.disciplinesList.FirstOrDefault(x => x.Subject.Equals(subj, StringComparison.OrdinalIgnoreCase)) ?? new Discipline(1, subj, 100);
            if(stu.Faltas.Any(f => f.Date.Date == dtpDate.Value.Date && f.Discipline.Subject == subj)) { MessageBox.Show("Falta já registada para este aluno nesta disciplina nesta data.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            stu.Faltas.Add(new Absence(d, dtpDate.Value, 1, false, "Falta à aula"));
            PopulateStudentsForAbsences(); PopulateStudentsForAverages(); MessageBox.Show("Falta registada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cbbClassMed_SelectedIndexChanged(object sender, EventArgs e) => PopulateStudentsForAverages();

        private void PopulateStudentsForAverages()
        {
            listView4.Items.Clear();
            Class c = cbbClassMed?.SelectedItem as Class;
            if (c == null) return;

            string subjectFilter = cbbSubjectMed?.SelectedItem as string;

            foreach (Student stu in c.Students)
            {
                decimal media = 0;

                if (!string.IsNullOrEmpty(subjectFilter))
                {
                    List<Evaluation> notas = Data.evaluationsList
                        .Where(ev => ev.Student?.Nif == stu.Nif && ev.Subject.Equals(subjectFilter, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    media = notas.Count > 0 ? notas.Average(ev => ev.Note) : 0;
                }
                else
                {
                    media = stu.CalcularMediaGeral();
                }

                listView4.Items.Add(new ListViewItem(new[] {
            stu.Number.ToString(),
            stu.Name,
            media > 0 ? media.ToString("0.00") : "N/A",
            stu.Faltas.Sum(f => f.Hours) + "h"
        }));
            }
        }

        private void cbbSubjectMed_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateStudentsForAverages();
        }

        private void LoadMessages()
        {
            lstMessages.Items.Clear();
            if (currentTeacher == null || Data.messagesList == null) return;

            List<SchoolMessage> minhasMensagens = Data.messagesList
                .Where(m => m.Receiver?.Nif == currentTeacher.Nif || m.Sender?.Nif == currentTeacher.Nif)
                .OrderByDescending(m => m.SentDate)
                .ToList();

            foreach (SchoolMessage msg in minhasMensagens)
            {
                string relacao = msg.Receiver?.Nif == currentTeacher.Nif ? $"De: {msg.Sender.Name}" : $"Para: {msg.Receiver.Name}";
                ListViewItem item = new ListViewItem(new[] {
                    relacao,
                    msg.Subject,
                    msg.SentDate.ToString("dd/MM/yyyy HH:mm"),
                    msg.IsRead ? "Lida" : "Nova"
                });
                item.Tag = msg;
                lstMessages.Items.Add(item);
            }

            LoadStartInfo();
        }

        private void lstMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMessages.SelectedItems.Count > 0)
            {
                SchoolMessage msg = lstMessages.SelectedItems[0].Tag as SchoolMessage;
                if (msg != null)
                {
                    lblFrom.Text = "De: " + msg.Sender.Name;
                    lblSentDate.Text = "Data: " + msg.SentDate.ToString("dd/MM/yyyy HH:mm");
                    lblMensage.Text = msg.Body;
                }
            }
        }

        private void btnSeen_Click(object sender, EventArgs e)
        {
            if (lstMessages.SelectedItems.Count > 0)
            {
                SchoolMessage msg = lstMessages.SelectedItems[0].Tag as SchoolMessage;
                if (msg != null && msg.Receiver?.Nif == currentTeacher.Nif)
                {
                    msg.IsRead = true;
                    LoadMessages();
                    MessageBox.Show("Mensagem marcada como lida.", "Informação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Selecione uma mensagem da lista.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnMessageSend_Click(object sender, EventArgs e)
        {
            MessageForm msgForm = new MessageForm();
            msgForm.ShowDialog();
            LoadMessages();
        }
    }
}