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
    public partial class AdminForm : Form
    {
        private Administrator currentAdmin;

        public AdminForm()
        {
            InitializeComponent();
            currentAdmin = Data.loggedUser as Administrator;
            if (currentAdmin != null) this.Text = "Administrador: " + currentAdmin.Name;
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            if (lvRequests.Columns.Count == 0)
            {
                lvRequests.View = View.Details; lvRequests.FullRowSelect = true;
                lvRequests.Columns.Add("Data", 110); lvRequests.Columns.Add("Tipo", 80);
                lvRequests.Columns.Add("NIF", 90); lvRequests.Columns.Add("Campo", 90);
                lvRequests.Columns.Add("Valor Antigo", 130); lvRequests.Columns.Add("Novo Valor", 130);
            }
            if (lvSearchResults.Columns.Count == 0)
            {
                lvSearchResults.View = View.Details; lvSearchResults.FullRowSelect = true;
                lvSearchResults.Columns.Add("ID", 70); lvSearchResults.Columns.Add("Nome", 150);
                lvSearchResults.Columns.Add("Tipo", 90); lvSearchResults.Columns.Add("Detalhes", 150);
            }
            AtualizarTudo();
            LoadSearchFilters();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Data.loggedUser = null;
            this.Close();
        }

        private void AtualizarTudo()
        {
            LoadEntitiesLists();
            LoadTeacherAssociationData();
            LoadClassCapacityData();
            LoadValidationRequests();
        }

        private void LoadEntitiesLists()
        {
            lstStudents.Items.Clear(); lstStudents.Items.AddRange(Data.studentsList.ToArray());
            lstTeachers.Items.Clear(); lstTeachers.Items.AddRange(Data.teachersList.ToArray());
            lstClass.Items.Clear(); lstClass.Items.AddRange(Data.classesList.ToArray());
        }

        private void lstStudents_SelectedIndexChanged_1(object sender, EventArgs e) { if (lstStudents.SelectedIndex != -1) { lstTeachers.ClearSelected(); lstClass.ClearSelected(); } }
        private void lstTeachers_SelectedIndexChanged(object sender, EventArgs e) { if (lstTeachers.SelectedIndex != -1) { lstStudents.ClearSelected(); lstClass.ClearSelected(); } }
        private void lstClass_SelectedIndexChanged(object sender, EventArgs e) { if (lstClass.SelectedIndex != -1) { lstStudents.ClearSelected(); lstTeachers.ClearSelected(); } }

        private void btnCreateUser_Click_1(object sender, EventArgs e) { if (new FormNewUser().ShowDialog() == DialogResult.OK) AtualizarTudo(); }
        private void btnCreateClass_Click(object sender, EventArgs e) { if (new FormNewClass().ShowDialog() == DialogResult.OK) AtualizarTudo(); }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (lstClass.SelectedItem is Class selectedClass) { if (new FormNewClass(selectedClass).ShowDialog() == DialogResult.OK) AtualizarTudo(); }
            else if (lstStudents.SelectedItem != null || lstTeachers.SelectedItem != null) MessageBox.Show("Edição via formulários dos utilizadores ou pedidos de alteração.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else MessageBox.Show("Seleciona um registo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (lstStudents.SelectedItem == null && lstTeachers.SelectedItem == null && lstClass.SelectedItem == null) return;
            if (MessageBox.Show("Eliminar selecionado?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (lstStudents.SelectedItem is Student s) { Data.studentsList.Remove(s); Data.classesList.ForEach(c => c.Students.Remove(s)); }
                else if (lstTeachers.SelectedItem is Teacher t) Data.teachersList.Remove(t);
                else if (lstClass.SelectedItem is Class c) { Data.classesList.Remove(c); Data.studentsList.Where(st => st.Class == c).ToList().ForEach(st => st.Class = null); }
                AtualizarTudo();
            }
        }

        private void LoadTeacherAssociationData()
        {
            cmbTeacher.Items.Clear(); cmbTeacher.Items.AddRange(Data.teachersList.ToArray());
            clbClass.Items.Clear(); clbClass.Items.AddRange(Data.classesList.ToArray());
            clbSubject.Items.Clear(); foreach (var d in Data.disciplinesList) clbSubject.Items.Add(d.Subject);
        }

        private void btnSaveTeacher_Click(object sender, EventArgs e)
        {
            if (!(cmbTeacher.SelectedItem is Teacher t)) return;
            int novas = 0;
            foreach (Class c in clbClass.CheckedItems)
            {
                if (!t.AssignedClasses.Contains(c)) t.AssignedClasses.Add(c);
                foreach (string subj in clbSubject.CheckedItems)
                {
                    Discipline d = Data.disciplinesList.FirstOrDefault(x => x.Subject == subj);
                    if (d != null && !t.SubjectsTaught.Contains(d)) t.SubjectsTaught.Add(d);
                    if (!t.Assignments.Any(a => a.Class == c && a.Subject?.Name == subj)) { t.Assignments.Add(new Assignment(c, d)); novas++; }
                }
            }
            MessageBox.Show($"Guardado! ({novas} novas associações)", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadClassCapacityData()
        {
            cmbClass.SelectedIndexChanged -= cmbClass_SelectedIndexChanged;
            cmbClass.Items.Clear(); cmbClass.Items.AddRange(Data.classesList.ToArray());
            cmbClass.SelectedIndexChanged += cmbClass_SelectedIndexChanged;
            if (cmbClass.Items.Count > 0 && cmbClass.SelectedIndex == -1) cmbClass.SelectedIndex = 0;
        }

        private void cmbClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbClass.SelectedItem is Class c) { lblCurrentCapacity.Text = $"Inscritos: {c.Students.Count} | Máx: {c.MaxCapacity}"; numCapacity.Value = c.MaxCapacity; }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (cmbClass.SelectedItem is Class c)
            {
                try { c.MaxCapacity = (int)numCapacity.Value; cmbClass_SelectedIndexChanged(null, null); MessageBox.Show("Atualizada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void LoadValidationRequests()
        {
            lvRequests.Items.Clear();
            foreach (var req in Data.PendingChanges.Where(p => p.Status == "Pendente").OrderByDescending(p => p.RequestDate))
            {
                ListViewItem i = new ListViewItem(req.RequestDate.ToString("dd/MM/yyyy HH:mm"));
                i.SubItems.Add(req.UserType); i.SubItems.Add(req.UserNIF); i.SubItems.Add(req.FieldName);
                i.SubItems.Add(req.OldValue); i.SubItems.Add(req.NewValue); i.Tag = req;
                lvRequests.Items.Add(i);
            }
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (lvRequests.SelectedItems.Count > 0 && lvRequests.SelectedItems[0].Tag is PendingChange p)
            {
                try { p.Aprovar(); AtualizarTudo(); MessageBox.Show("Aprovado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            if (lvRequests.SelectedItems.Count > 0 && lvRequests.SelectedItems[0].Tag is PendingChange p)
            {
                p.Rejeitar(); LoadValidationRequests(); MessageBox.Show("Rejeitado.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void LoadSearchFilters()
        {
            cmbFilter.Items.Clear(); cmbFilter.Items.AddRange(new[] { "Todos", "Alunos", "Professores", "Turmas", "Alunos c/ Média < 10", "Alunos c/ Faltas Injustificadas" });
            cmbFilter.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            lvSearchResults.Items.Clear();
            string search = txtSearch.Text.Trim().ToLower();
            string filter = cmbFilter.SelectedItem?.ToString();

            if (filter == "Todos" || filter == "Alunos")
                foreach (var s in Data.studentsList.Where(x => string.IsNullOrEmpty(search) || (x.Name?.ToLower().Contains(search) ?? false) || (x.Nif?.Contains(search) ?? false) || x.Number.ToString().Contains(search)))
                    lvSearchResults.Items.Add(new ListViewItem(new[] { s.Number.ToString(), s.Name, "Aluno", $"Turma: {s.Class?.Name ?? "N/A"}" }));

            if (filter == "Todos" || filter == "Professores")
                foreach (var t in Data.teachersList.Where(x => string.IsNullOrEmpty(search) || (x.Name?.ToLower().Contains(search) ?? false) || (x.Nif?.Contains(search) ?? false) || x.Number.ToString().Contains(search)))
                    lvSearchResults.Items.Add(new ListViewItem(new[] { t.Number.ToString(), t.Name, "Professor", $"Turmas: {t.AssignedClasses.Count}" }));

            if (filter == "Todos" || filter == "Turmas")
                foreach (var c in Data.classesList.Where(x => string.IsNullOrEmpty(search) || x.Name.ToLower().Contains(search)))
                    lvSearchResults.Items.Add(new ListViewItem(new[] { c.Year + "º", c.Name, "Turma", $"Alunos: {c.Students.Count}/{c.MaxCapacity}" }));

            if (filter == "Alunos c/ Média < 10")
                foreach (var s in SchoolQueries.GetStudentsWithNegativeAverage())
                    lvSearchResults.Items.Add(new ListViewItem(new[] { s.Number.ToString(), s.Name, "Média < 10", $"Média: {s.CalcularMediaGeral():0.0}" }));

            if (filter == "Alunos c/ Faltas Injustificadas")
                foreach (var s in SchoolQueries.GetStudentsWithUnjustifiedAbsences())
                    lvSearchResults.Items.Add(new ListViewItem(new[] { s.Number.ToString(), s.Name, "Faltas", $"{s.Faltas.Where(f => !f.IsJustified).Sum(f => f.Hours)}h Injust." }));
        }
    }
}