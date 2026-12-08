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
    public partial class FormNewClass : Form
    {
        private Class turmaParaEditar = null;

        public FormNewClass() { InitializeComponent(); this.Text = "Criar Nova Turma"; ConfigurarComboBoxes(); }
        public FormNewClass(Class turmaAtual)
        {
            InitializeComponent(); ConfigurarComboBoxes();
            turmaParaEditar = turmaAtual;
            this.Text = "Editar Turma"; btnCreate.Text = "Guardar Alterações";
            txtName.Text = turmaParaEditar.Name;
            string a = $"{turmaParaEditar.Year}º Ano";
            if (cbbYear.Items.Contains(a)) cbbYear.SelectedItem = a; else cbbYear.Text = a;
            if (turmaParaEditar.Course != null) cbbcourse.SelectedItem = turmaParaEditar.Course.Name;
        }

        private void ConfigurarComboBoxes()
        {
            if (cbbYear.Items.Count == 0) cbbYear.Items.AddRange(new[] { "10º Ano", "11º Ano", "12º Ano" });
            cbbcourse.Items.Clear(); foreach (var c in Data.coursesList) cbbcourse.Items.Add(c.Name);
            if (cbbYear.Items.Count > 0 && cbbYear.SelectedIndex == -1) cbbYear.SelectedIndex = 0;
            if (cbbcourse.Items.Count > 0 && cbbcourse.SelectedIndex == -1) cbbcourse.SelectedIndex = 0;
        }

        private void btnCancel_Click(object sender, EventArgs e) { this.DialogResult = DialogResult.Cancel; this.Close(); }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string nome = txtName.Text.Trim();
            string ano = cbbYear.SelectedItem?.ToString() ?? cbbYear.Text.Trim();
            string curso = cbbcourse.SelectedItem?.ToString() ?? cbbcourse.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(ano) || string.IsNullOrWhiteSpace(curso)) { MessageBox.Show("Preenche todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if ((turmaParaEditar == null || !turmaParaEditar.Name.Equals(nome, StringComparison.OrdinalIgnoreCase)) && Data.classesList.Any(c => c.Name.Equals(nome, StringComparison.OrdinalIgnoreCase))) { MessageBox.Show("Turma já existe!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            try
            {
                Course cObj = Data.coursesList.FirstOrDefault(c => c.Name.Equals(curso, StringComparison.OrdinalIgnoreCase));
                if (cObj == null) { MessageBox.Show("Curso não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
                string numAno = ano.Split('º')[0].Trim();

                if (turmaParaEditar == null)
                {
                    Class nova = new Class(nome, numAno, cObj, 28);
                    foreach (var d in Data.disciplinesList) nova.Disciplines.Add(d);
                    Data.classesList.Add(nova);
                    if (!cObj.Classes.Contains(nova)) cObj.Classes.Add(nova);
                    MessageBox.Show("Turma criada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    if (turmaParaEditar.Course != null && turmaParaEditar.Course != cObj) turmaParaEditar.Course.Classes.Remove(turmaParaEditar);
                    turmaParaEditar.Name = nome; turmaParaEditar.Year = numAno; turmaParaEditar.Course = cObj;
                    if (!cObj.Classes.Contains(turmaParaEditar)) cObj.Classes.Add(turmaParaEditar);
                    MessageBox.Show("Turma atualizada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.DialogResult = DialogResult.OK; this.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}