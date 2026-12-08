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
    public partial class FormNewUser : Form
    {
        public FormNewUser()
        {
            InitializeComponent();
            this.Text = "Criar Novo Utilizador";
            FormNewUser_btnSave.Visible = true;
            ConfigurarComboBoxes();
        }

        private void ConfigurarComboBoxes()
        {
            cbb_Entity.Items.Clear(); cbb_Entity.Items.Add("Aluno"); cbb_Entity.Items.Add("Professor");
            if (cbb_Entity.Items.Count > 0) cbb_Entity.SelectedIndex = 0;
            cbbClass.Items.Clear(); foreach (var t in Data.classesList) cbbClass.Items.Add(t.Name);
            if (cbbClass.Items.Count > 0) cbbClass.SelectedIndex = 0;
            AtualizarVisibilidadeTurma();
        }

        private void cbb_Entity_SelectedIndexChanged(object sender, EventArgs e) => AtualizarVisibilidadeTurma();
        private void cbb_Entity_TextChanged(object sender, EventArgs e) => AtualizarVisibilidadeTurma();

        private void AtualizarVisibilidadeTurma()
        {
            bool isAluno = cbb_Entity.SelectedItem?.ToString() == "Aluno";
            if (FormNewUser_lblClassData != null) FormNewUser_lblClassData.Visible = isAluno;
            cbbClass.Visible = isAluno; cbbClass.Enabled = isAluno;
        }

        private void ApenasNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        private void FormNewUser_btnSave_Click(object sender, EventArgs e)
        {
            string tipo = cbb_Entity.SelectedItem?.ToString();
            string nome = FormNewUser_txtName.Text.Trim();
            string nif = FormNewUser_txtNif.Text.Trim();
            string email = FormNewUser_txtEmail.Text.Trim();
            string tel = FormNewUser_txtPhone.Text.Trim();
            string l1 = FormNewUser_adres1?.Text.Trim() ?? "", l2 = FormNewUser_adress2?.Text.Trim() ?? "";
            string morada = string.IsNullOrWhiteSpace(l2) ? l1 : $"{l1}, {l2}";
            string turmaNome = cbbClass.SelectedItem?.ToString() ?? cbbClass.Text.Trim();

            if (string.IsNullOrWhiteSpace(tipo) || string.IsNullOrWhiteSpace(nome)) { MessageBox.Show("Entidade e Nome são obrigatórios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (tipo == "Aluno" && string.IsNullOrWhiteSpace(turmaNome)) { MessageBox.Show("Seleciona uma turma.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!GeralValidation.Nif(nif)) { MessageBox.Show("NIF inválido ou duplicado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!GeralValidation.Email(email)) { MessageBox.Show("Email inválido ou duplicado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!GeralValidation.PhoneNumber(tel)) { MessageBox.Show("Telefone inválido ou duplicado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            try
            {
                if (tipo == "Aluno")
                {
                    Class turma = Data.classesList.FirstOrDefault(c => c.Name.Equals(turmaNome, StringComparison.OrdinalIgnoreCase));
                    if (turma == null || turma.Students.Count >= turma.MaxCapacity) { MessageBox.Show("Turma inválida ou cheia.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                    int n = Data.studentsList.Count > 0 ? Data.studentsList.Max(s => s.Number) + 1 : 100001;
                    Student novo = new Student(n, nome, nif, email, tel, morada, dtp_BirthDate.Value.Date) { Class = turma };
                    turma.AddStudent(novo); Data.studentsList.Add(novo);
                    ApresentarSucesso(tipo, n, nif);
                }
                else
                {
                    int n = Data.teachersList.Count > 0 ? Data.teachersList.Max(t => t.Number) + 1 : 1001;
                    Data.teachersList.Add(new Teacher(n, nome, nif, email, tel, morada, dtp_BirthDate.Value.Date, 1500m));
                    ApresentarSucesso(tipo, n, nif);
                }
                this.DialogResult = DialogResult.OK; this.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ApresentarSucesso(string t, int num, string nif) => MessageBox.Show($"{t} registado!\nNúmero: {num}\nPassword: {(nif.Length >= 4 ? nif.Substring(nif.Length - 4) : nif)}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void FormNewUser_btnLogout_Click_1(object sender, EventArgs e) { this.DialogResult = DialogResult.Cancel; this.Close(); }
    }
}