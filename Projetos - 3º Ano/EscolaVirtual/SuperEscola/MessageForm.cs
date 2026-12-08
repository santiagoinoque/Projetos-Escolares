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
    public partial class MessageForm : Form
    {
        private User currentUser;
        private bool isSending = false;

        public MessageForm()
        {
            InitializeComponent();
            currentUser = Data.loggedUser;
            LoadRecipients();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadRecipients()
        {
            cbb_Entity.Items.Clear();
            List<User> recipients = new List<User>();

            if (currentUser is Teacher)
            {
                var teacher = currentUser as Teacher;
                var students = teacher.AssignedClasses.SelectMany(c => c.Students).Cast<User>().Distinct();
                recipients.AddRange(students);
            }
            else if (currentUser is Student)
            {
                var student = currentUser as Student;
                if (student.Class != null)
                {
                    var teachers = Data.teachersList.Where(t => t.AssignedClasses.Contains(student.Class) || t.Assignments.Any(a => a.Class == student.Class)).Cast<User>();
                    recipients.AddRange(teachers);
                }
            }

            cbb_Entity.DataSource = recipients;
            cbb_Entity.DisplayMember = "Name";
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            if (isSending) return;
            isSending = true;

            User receiver = cbb_Entity.SelectedItem as User;
            string subject = txtSubject.Text.Trim();
            string body = txtMessage.Text.Trim();

            if (receiver == null)
            {
                MessageBox.Show("Por favor, selecione um destinatário.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isSending = false;
                return;
            }

            if (string.IsNullOrEmpty(body))
            {
                MessageBox.Show("O corpo da mensagem não pode estar vazio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                isSending = false;
                return;
            }

            SchoolMessage newMessage = new SchoolMessage(currentUser, receiver, subject, body, DateTime.Now);

            Data.AddMessage(newMessage);

            MessageBox.Show("Mensagem enviada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}