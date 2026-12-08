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
    public partial class LoginForm : Form
    {
        public LoginForm() => InitializeComponent();

        private void LoginForm_Load(object sender, EventArgs e) => Data.InitializeData();

        private void txtNum_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        private void txtPass_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            string num = txtNumber.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(num) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Preenche os dois campos!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((num == "000000" || num == "0" || num == "1") && (pass == "0000" || (Data.defaultAdmin.Nif != null && Data.defaultAdmin.Nif.EndsWith(pass))))
            {
                AbrirSessao(Data.defaultAdmin, () => new AdminForm());
                return;
            }

            Student foundStudent = Data.studentsList.FirstOrDefault(s => s.Number.ToString() == num && !string.IsNullOrEmpty(s.Nif) && s.Nif.Length >= 4 && s.Nif.Substring(s.Nif.Length - 4) == pass);
            if (foundStudent != null)
            {
                VerificarMensagensNaoLidas(foundStudent);
                AbrirSessao(foundStudent, () => new StudentForm());
                return;
            }

            Teacher foundTeacher = Data.teachersList.FirstOrDefault(t => t.Number.ToString() == num && !string.IsNullOrEmpty(t.Nif) && t.Nif.Length >= 4 && t.Nif.Substring(t.Nif.Length - 4) == pass);
            if (foundTeacher != null)
            {
                VerificarMensagensNaoLidas(foundTeacher);
                AbrirSessao(foundTeacher, () => new TeacherForm());
                return;
            }

            MessageBox.Show("Credenciais incorretas!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPassword.Clear();
            txtPassword.Focus();
        }

        private void AbrirSessao(User user, Func<Form> formCreator)
        {
            Data.loggedUser = user;
            this.Hide();
            using (Form mainForm = formCreator()) mainForm.ShowDialog();
            Data.loggedUser = null;
            txtPassword.Clear();
            txtNumber.Clear();
            this.Show();
            txtNumber.Focus();
        }

        private void VerificarMensagensNaoLidas(User user)
        {
            
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e) => Application.Exit();
    }
}