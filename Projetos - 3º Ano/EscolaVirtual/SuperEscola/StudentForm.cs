using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SuperEscola
{
    public partial class StudentForm : Form
    {
        private Student currentStudent;

        public StudentForm()
        {
            InitializeComponent();
            currentStudent = Data.loggedUser as Student;
            if (currentStudent != null) this.Text = "Aluno: " + currentStudent.Name;
        }

        private void txtDeposit_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true; }
        private void txtNif_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; }
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e) { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            txtName.ReadOnly = false; txtEmail.ReadOnly = false; txtPhone.ReadOnly = false; txtHouse.ReadOnly = false;
            if (txtHouse2 != null) txtHouse2.ReadOnly = false;
            btnEdit.Visible = false; btnSave.Visible = true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (currentStudent == null) return;
            string nome = txtName.Text.Trim(), email = txtEmail.Text.Trim(), phone = txtPhone.Text.Trim();
            string m = txtHouse.Text.Trim(); if (txtHouse2 != null && !string.IsNullOrWhiteSpace(txtHouse2.Text)) m += " | " + txtHouse2.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome)) { MessageBox.Show("Nome vazio.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!GeralValidation.Email(email, currentStudent)) { MessageBox.Show("Email inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            if (!GeralValidation.PhoneNumber(phone, currentStudent)) { MessageBox.Show("Telefone inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            int p = 0;
            try
            {
                if (nome != currentStudent.Name) { PendingChange.AdicionarPedidoAlteracao(currentStudent.Number, currentStudent.Nif, "Student", "Nome", currentStudent.Name, nome); p++; }
                if (email != currentStudent.Email) { PendingChange.AdicionarPedidoAlteracao(currentStudent.Number, currentStudent.Nif, "Student", "Email", currentStudent.Email, email); p++; }
                if (phone != currentStudent.PhoneNumber) { PendingChange.AdicionarPedidoAlteracao(currentStudent.Number, currentStudent.Nif, "Student", "Telefone", currentStudent.PhoneNumber, phone); p++; }
                if (m != currentStudent.Address) { PendingChange.AdicionarPedidoAlteracao(currentStudent.Number, currentStudent.Nif, "Student", "Morada", currentStudent.Address, m); p++; }

                txtName.ReadOnly = true; txtEmail.ReadOnly = true; txtPhone.ReadOnly = true; txtHouse.ReadOnly = true;
                if (txtHouse2 != null) txtHouse2.ReadOnly = true; txtClassName.ReadOnly = true;
                btnEdit.Visible = true; btnSave.Visible = false; FillDataFields();

                if (p > 0) MessageBox.Show($"{p} pedido(s) submetido(s) para aprovação.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e) => txtEmail.ForeColor = GeralValidation.Email(txtEmail.Text, currentStudent) ? Color.Green : Color.Red;
        private void txtPhone_TextChanged(object sender, EventArgs e) => txtPhone.ForeColor = GeralValidation.PhoneNumber(txtPhone.Text, currentStudent) ? Color.Green : Color.Red;

        private void StudentForm_Load(object sender, EventArgs e)
        {
            if (lstGrades.Columns.Count == 0) { lstGrades.View = View.Details; lstGrades.Columns.Add("Disciplina", 130); lstGrades.Columns.Add("Momento", 110); lstGrades.Columns.Add("Professor", 130); lstGrades.Columns.Add("Data", 85); lstGrades.Columns.Add("Nota", 60); }
            if (ltvHistoric.Columns.Count == 0) { ltvHistoric.View = View.Details; ltvHistoric.Columns.Add("Data", 100); ltvHistoric.Columns.Add("Tipo", 100); ltvHistoric.Columns.Add("Valor", 80); ltvHistoric.Columns.Add("Saldo", 100); }
            
            cbSubjectMissed.SelectedIndexChanged -= cbSubjectMissed_SelectedIndexChanged;
            cbSubjectMissed.SelectedIndexChanged += cbSubjectMissed_SelectedIndexChanged;
            cbStatus.SelectedIndexChanged -= cbStatus_SelectedIndexChanged;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;

            lstMessages.SelectedIndexChanged += lstMessages_SelectedIndexChanged;
            btnSeen.Click += btnSeen_Click;
            btnMessageSend.Click += btnMessageSend_Click;

            LoadInitialData(); LoadGrades(); FillDataFields(); LoadSubjects(); LoadSubjects2(); LoadStatus(); LoadCardData(); CarregarDadosAluno(); LoadMessages();
        }

        private void LoadInitialData()
        {
            if (currentStudent == null) return;
            Class c = currentStudent.Class ?? Data.classesList.FirstOrDefault(cl => cl.Students.Any(stu => stu.Number == currentStudent.Number));
            lblClass.Text = "Turma: " + (c != null ? c.Name : "Sem Turma");
            lblYear.Text = "Ano: " + (c != null ? $"{c.Year}º Ano" : "N/A");
            decimal m = currentStudent.CalcularMediaGeral();
            lblAverage.Text = m > 0 ? $"Média: {m:0.00} val" : "Média: S/ Avaliações";
            lblMissed.Text = $"Faltas: {currentStudent.Faltas.Sum(f => f.Hours)}h ({currentStudent.Faltas.Where(f => !f.IsJustified).Sum(f => f.Hours)}h injust.)";
        }

        private void FillDataFields()
        {
            if (currentStudent == null) return;
            txtName.Text = currentStudent.Name; txtNif.Text = currentStudent.Nif; txtBirthDate.Text = currentStudent.BirthDay.ToShortDateString();
            txtEmail.Text = currentStudent.Email; txtPhone.Text = currentStudent.PhoneNumber; txtHouse.Text = currentStudent.Address;
            txtClassName.Text = currentStudent.Class?.Name ?? "N/A";
        }

        private void LoadGrades()
        {
            lstGrades.Items.Clear();
            if (currentStudent == null) return;
            foreach (var e in Data.evaluationsList.Where(ev => ev.Student?.Nif == currentStudent.Nif).OrderByDescending(ev => ev.Date))
                lstGrades.Items.Add(new ListViewItem(new[] { e.Subject, e.Moment ?? "Avaliação", e.Teacher?.Name ?? "Desconhecido", e.Date.ToShortDateString(), e.Note.ToString("0.00") }));
        }

        private void LoadSubjects()
        {
            cbSubject.Items.Clear();
            if (currentStudent?.Class != null) foreach (var d in currentStudent.Class.Disciplines) cbSubject.Items.Add(d.Subject);
            if (cbSubject.Items.Count > 0 && cbSubject.SelectedIndex == -1) cbSubject.SelectedIndex = 0;
        }

        private void LoadSubjects2()
        {
            cbSubjectMissed.Items.Clear();
            cbSubjectMissed.Items.Add("Todas");

            if (currentStudent?.Class != null)
            {
                foreach (var d in currentStudent.Class.Disciplines)
                {
                    cbSubjectMissed.Items.Add(d.Subject);
                }
            }
            if (cbSubjectMissed.Items.Count > 0)
            {
                cbSubjectMissed.SelectedIndex = 0;
            }
        }

        private void LoadStatus()
        {
            cbStatus.Items.Clear();
            cbStatus.Items.Add("Todas");
            cbStatus.Items.Add("Justificada");
            cbStatus.Items.Add("Injustificada");

            if (cbStatus.Items.Count > 0)
            {
                cbStatus.SelectedIndex = 0;
            }
        }

        private void cbSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (currentStudent != null && cbSubject.SelectedItem != null && lblAverage != null)
            {
                decimal m = currentStudent.CalcularMediaPorDisciplina(cbSubject.SelectedItem.ToString());
                if (m > 0) lblAverage.Text = $"Média ({cbSubject.SelectedItem}): {m:0.00} val";
            }
        }

        private void LoadCardData()
        {
            if (currentStudent == null) return;
            if (currentStudent.Card == null) currentStudent.Card = new Card("CARD" + currentStudent.Number, currentStudent.Name, currentStudent, 0.00m);
            lblBalance.Text = currentStudent.Card.Balance.ToString("0.00") + "€";
            ltvHistoric.Items.Clear();
            foreach (var t in currentStudent.Card.Transactions.OrderByDescending(tr => tr.Date))
                ltvHistoric.Items.Add(new ListViewItem(new[] { t.Date.ToString("dd/MM/yyyy HH:mm"), t.Type, t.Amount.ToString("0.00") + "€", t.ResultingBalance.ToString("0.00") + "€" }));
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (currentStudent == null) return;
            if (!decimal.TryParse(txtDeposit.Text.Replace('.', ','), out decimal amt) || amt <= 0) { MessageBox.Show("Valor inválido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (currentStudent.Card == null) currentStudent.Card = new Card("CARD" + currentStudent.Number, currentStudent.Name, currentStudent, 0.00m);
            currentStudent.Card.Deposit(amt); txtDeposit.Clear(); LoadCardData();
            MessageBox.Show($"Depósito de {amt:0.00}€ efetuado!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e) => this.Close();

        private void CarregarDadosAluno()
        {
            if (currentStudent == null) return;

            lstGrades.Items.Clear();
            var notas = Data.evaluationsList
                .Where(e => e.Student?.Nif == currentStudent.Nif)
                .OrderByDescending(e => e.Date)
                .ToList();

            foreach (var n in notas)
            {
                lstGrades.Items.Add(new ListViewItem(new[] { n.Subject, n.Note.ToString("0.00"), "-", n.Date.ToShortDateString() }));
            }

            lstMissing.Items.Clear();
            foreach (var f in currentStudent.Faltas.OrderByDescending(x => x.Date))
            {
                lstMissing.Items.Add(new ListViewItem(new[] { f.Discipline.Subject, f.Date.ToShortDateString(), f.Hours.ToString() + "h", f.IsJustified ? "Justificada" : "Falta" }));
            }

            lstMissing.Items.Clear();

            string disciplinaSelecionada = cbSubjectMissed.SelectedItem?.ToString() ?? "Todas";
            string estadoSelecionado = cbStatus.SelectedItem?.ToString() ?? "Todas";

            var faltasQuery = currentStudent.Faltas.AsEnumerable();

            if (disciplinaSelecionada != "Todas")
            {
                faltasQuery = faltasQuery.Where(f => f.Discipline.Subject == disciplinaSelecionada);
            }

            if (estadoSelecionado == "Justificada")
            {
                faltasQuery = faltasQuery.Where(f => f.IsJustified);
            }
            else if (estadoSelecionado == "Injustificada")
            {
                faltasQuery = faltasQuery.Where(f => !f.IsJustified);
            }

            foreach (var f in faltasQuery.OrderByDescending(x => x.Date))
            {
                lstMissing.Items.Add(new ListViewItem(new[] {
        f.Discipline.Subject,
        f.Date.ToShortDateString(),
        f.Hours.ToString() + "h",
        f.IsJustified ? "Justificada" : "Injustificada"
    }));
            }
        }

        private void LoadMessages()
        {
            lstMessages.Items.Clear();
            if (currentStudent == null || Data.messagesList == null) return;

            var minhasMensagens = Data.messagesList
                .Where(m => m.Receiver?.Nif == currentStudent.Nif || m.Sender?.Nif == currentStudent.Nif)
                .OrderByDescending(m => m.SentDate)
                .ToList();

            foreach (var msg in minhasMensagens)
            {
                string infoRelacao = msg.Receiver?.Nif == currentStudent.Nif ? $"De: {msg.Sender.Name}" : $"Para: {msg.Receiver.Name}";
                var item = new ListViewItem(new[] {
                    infoRelacao,
                    msg.Subject,
                    msg.SentDate.ToString("dd/MM/yyyy HH:mm"),
                    msg.IsRead ? "Lida" : "Nova"
                });
                item.Tag = msg;
                lstMessages.Items.Add(item);
            }

            int numNovas = Data.messagesList.Count(m => m.Receiver?.Nif == currentStudent.Nif && !m.IsRead);
            if (lblMesages != null)
            {
                lblMesages.Text = numNovas > 0 ? $"{numNovas} mensagem(ns) nova(s)." : "Sem mensagens novas.";
            }
        }

        private void lstMessages_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMessages.SelectedItems.Count > 0)
            {
                var msg = lstMessages.SelectedItems[0].Tag as SchoolMessage;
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
                var msg = lstMessages.SelectedItems[0].Tag as SchoolMessage;
                if (msg != null && msg.Receiver?.Nif == currentStudent.Nif)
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

        private void cbSubjectMissed_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarDadosAluno();
        }

        private void cbEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarDadosAluno();
        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregarDadosAluno();
        }
    }
}