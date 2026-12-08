namespace SuperEscola
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabControlAdmin = new System.Windows.Forms.TabControl();
            this.tpEntities = new System.Windows.Forms.TabPage();
            this.lblClass = new System.Windows.Forms.Label();
            this.lstClass = new System.Windows.Forms.ListBox();
            this.lblTeachers = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lstTeachers = new System.Windows.Forms.ListBox();
            this.btnCreateClass = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.lstStudents = new System.Windows.Forms.ListBox();
            this.btnCreateUser = new System.Windows.Forms.Button();
            this.tpTeachers = new System.Windows.Forms.TabPage();
            this.lblClassAss = new System.Windows.Forms.Label();
            this.lblSubject = new System.Windows.Forms.Label();
            this.clbClass = new System.Windows.Forms.CheckedListBox();
            this.clbSubject = new System.Windows.Forms.CheckedListBox();
            this.btnSaveTeacher = new System.Windows.Forms.Button();
            this.cmbTeacher = new System.Windows.Forms.ComboBox();
            this.lblTeacher = new System.Windows.Forms.Label();
            this.tpClasses = new System.Windows.Forms.TabPage();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.numCapacity = new System.Windows.Forms.NumericUpDown();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblCurrentCapacity = new System.Windows.Forms.Label();
            this.lblCapacity = new System.Windows.Forms.Label();
            this.lblSelectClass = new System.Windows.Forms.Label();
            this.tpValidateData = new System.Windows.Forms.TabPage();
            this.btnReject = new System.Windows.Forms.Button();
            this.btnApprove = new System.Windows.Forms.Button();
            this.lblPendingRequests = new System.Windows.Forms.Label();
            this.lvRequests = new System.Windows.Forms.ListView();
            this.colRequestID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colRequester = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colChange = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colOldValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNewValue = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpSearch = new System.Windows.Forms.TabPage();
            this.lvSearchResults = new System.Windows.Forms.ListView();
            this.colSearchID = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSearchType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnSearch = new System.Windows.Forms.Button();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblFilter = new System.Windows.Forms.Label();
            this.lblSearch = new System.Windows.Forms.Label();
            this.tabControlAdmin.SuspendLayout();
            this.tpEntities.SuspendLayout();
            this.tpTeachers.SuspendLayout();
            this.tpClasses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).BeginInit();
            this.tpValidateData.SuspendLayout();
            this.tpSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(439, 344);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(56, 19);
            this.btnLogout.TabIndex = 30;
            this.btnLogout.Text = "Sair";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tabControlAdmin
            // 
            this.tabControlAdmin.Controls.Add(this.tpEntities);
            this.tabControlAdmin.Controls.Add(this.tpTeachers);
            this.tabControlAdmin.Controls.Add(this.tpClasses);
            this.tabControlAdmin.Controls.Add(this.tpValidateData);
            this.tabControlAdmin.Controls.Add(this.tpSearch);
            this.tabControlAdmin.Location = new System.Drawing.Point(3, 1);
            this.tabControlAdmin.Margin = new System.Windows.Forms.Padding(2);
            this.tabControlAdmin.Name = "tabControlAdmin";
            this.tabControlAdmin.SelectedIndex = 0;
            this.tabControlAdmin.Size = new System.Drawing.Size(493, 342);
            this.tabControlAdmin.TabIndex = 29;
            // 
            // tpEntities
            // 
            this.tpEntities.Controls.Add(this.lblClass);
            this.tpEntities.Controls.Add(this.lstClass);
            this.tpEntities.Controls.Add(this.lblTeachers);
            this.tpEntities.Controls.Add(this.label2);
            this.tpEntities.Controls.Add(this.lstTeachers);
            this.tpEntities.Controls.Add(this.btnCreateClass);
            this.tpEntities.Controls.Add(this.btnExit);
            this.tpEntities.Controls.Add(this.btnDelete);
            this.tpEntities.Controls.Add(this.btnEdit);
            this.tpEntities.Controls.Add(this.lstStudents);
            this.tpEntities.Controls.Add(this.btnCreateUser);
            this.tpEntities.Location = new System.Drawing.Point(4, 22);
            this.tpEntities.Margin = new System.Windows.Forms.Padding(2);
            this.tpEntities.Name = "tpEntities";
            this.tpEntities.Padding = new System.Windows.Forms.Padding(2);
            this.tpEntities.Size = new System.Drawing.Size(485, 316);
            this.tpEntities.TabIndex = 0;
            this.tpEntities.Text = "Entidade";
            this.tpEntities.UseVisualStyleBackColor = true;
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Location = new System.Drawing.Point(348, 77);
            this.lblClass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(42, 13);
            this.lblClass.TabIndex = 33;
            this.lblClass.Text = "Turmas";
            // 
            // lstClass
            // 
            this.lstClass.FormattingEnabled = true;
            this.lstClass.Location = new System.Drawing.Point(320, 92);
            this.lstClass.Margin = new System.Windows.Forms.Padding(2);
            this.lstClass.Name = "lstClass";
            this.lstClass.Size = new System.Drawing.Size(161, 199);
            this.lstClass.TabIndex = 32;
            this.lstClass.SelectedIndexChanged += new System.EventHandler(this.lstClass_SelectedIndexChanged);
            // 
            // lblTeachers
            // 
            this.lblTeachers.AutoSize = true;
            this.lblTeachers.Location = new System.Drawing.Point(176, 77);
            this.lblTeachers.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTeachers.Name = "lblTeachers";
            this.lblTeachers.Size = new System.Drawing.Size(62, 13);
            this.lblTeachers.TabIndex = 31;
            this.lblTeachers.Text = "Professores";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 77);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "Alunos";
            // 
            // lstTeachers
            // 
            this.lstTeachers.FormattingEnabled = true;
            this.lstTeachers.Location = new System.Drawing.Point(162, 92);
            this.lstTeachers.Margin = new System.Windows.Forms.Padding(2);
            this.lstTeachers.Name = "lstTeachers";
            this.lstTeachers.Size = new System.Drawing.Size(161, 199);
            this.lstTeachers.TabIndex = 29;
            this.lstTeachers.SelectedIndexChanged += new System.EventHandler(this.lstTeachers_SelectedIndexChanged);
            // 
            // btnCreateClass
            // 
            this.btnCreateClass.Location = new System.Drawing.Point(255, 29);
            this.btnCreateClass.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateClass.Name = "btnCreateClass";
            this.btnCreateClass.Size = new System.Drawing.Size(88, 22);
            this.btnCreateClass.TabIndex = 28;
            this.btnCreateClass.Text = "Criar Turma";
            this.btnCreateClass.UseVisualStyleBackColor = true;
            this.btnCreateClass.Click += new System.EventHandler(this.btnCreateClass_Click);
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(428, 327);
            this.btnExit.Margin = new System.Windows.Forms.Padding(2);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(56, 19);
            this.btnExit.TabIndex = 26;
            this.btnExit.Text = "Sair";
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(256, 293);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(56, 19);
            this.btnDelete.TabIndex = 25;
            this.btnDelete.Text = "Eliminar";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(173, 293);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(56, 19);
            this.btnEdit.TabIndex = 24;
            this.btnEdit.Text = "Editar";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click_1);
            // 
            // lstStudents
            // 
            this.lstStudents.FormattingEnabled = true;
            this.lstStudents.Location = new System.Drawing.Point(2, 92);
            this.lstStudents.Margin = new System.Windows.Forms.Padding(2);
            this.lstStudents.Name = "lstStudents";
            this.lstStudents.Size = new System.Drawing.Size(161, 199);
            this.lstStudents.TabIndex = 23;
            this.lstStudents.SelectedIndexChanged += new System.EventHandler(this.lstStudents_SelectedIndexChanged_1);
            // 
            // btnCreateUser
            // 
            this.btnCreateUser.Location = new System.Drawing.Point(142, 29);
            this.btnCreateUser.Margin = new System.Windows.Forms.Padding(2);
            this.btnCreateUser.Name = "btnCreateUser";
            this.btnCreateUser.Size = new System.Drawing.Size(88, 22);
            this.btnCreateUser.TabIndex = 21;
            this.btnCreateUser.Text = "Criar Utilizador";
            this.btnCreateUser.UseVisualStyleBackColor = true;
            this.btnCreateUser.Click += new System.EventHandler(this.btnCreateUser_Click_1);
            // 
            // tpTeachers
            // 
            this.tpTeachers.Controls.Add(this.lblClassAss);
            this.tpTeachers.Controls.Add(this.lblSubject);
            this.tpTeachers.Controls.Add(this.clbClass);
            this.tpTeachers.Controls.Add(this.clbSubject);
            this.tpTeachers.Controls.Add(this.btnSaveTeacher);
            this.tpTeachers.Controls.Add(this.cmbTeacher);
            this.tpTeachers.Controls.Add(this.lblTeacher);
            this.tpTeachers.Location = new System.Drawing.Point(4, 22);
            this.tpTeachers.Margin = new System.Windows.Forms.Padding(2);
            this.tpTeachers.Name = "tpTeachers";
            this.tpTeachers.Padding = new System.Windows.Forms.Padding(2);
            this.tpTeachers.Size = new System.Drawing.Size(485, 316);
            this.tpTeachers.TabIndex = 1;
            this.tpTeachers.Text = "Associar Professor";
            this.tpTeachers.UseVisualStyleBackColor = true;
            // 
            // lblClassAss
            // 
            this.lblClassAss.AutoSize = true;
            this.lblClassAss.Location = new System.Drawing.Point(4, 59);
            this.lblClassAss.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClassAss.Name = "lblClassAss";
            this.lblClassAss.Size = new System.Drawing.Size(37, 13);
            this.lblClassAss.TabIndex = 10;
            this.lblClassAss.Text = "Turma";
            // 
            // lblSubject
            // 
            this.lblSubject.AutoSize = true;
            this.lblSubject.Location = new System.Drawing.Point(288, 59);
            this.lblSubject.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubject.Name = "lblSubject";
            this.lblSubject.Size = new System.Drawing.Size(52, 13);
            this.lblSubject.TabIndex = 9;
            this.lblSubject.Text = "Disciplina";
            // 
            // clbClass
            // 
            this.clbClass.FormattingEnabled = true;
            this.clbClass.Location = new System.Drawing.Point(6, 75);
            this.clbClass.Margin = new System.Windows.Forms.Padding(2);
            this.clbClass.Name = "clbClass";
            this.clbClass.Size = new System.Drawing.Size(190, 184);
            this.clbClass.TabIndex = 8;
            // 
            // clbSubject
            // 
            this.clbSubject.FormattingEnabled = true;
            this.clbSubject.Location = new System.Drawing.Point(291, 75);
            this.clbSubject.Margin = new System.Windows.Forms.Padding(2);
            this.clbSubject.Name = "clbSubject";
            this.clbSubject.Size = new System.Drawing.Size(190, 184);
            this.clbSubject.TabIndex = 7;
            // 
            // btnSaveTeacher
            // 
            this.btnSaveTeacher.Location = new System.Drawing.Point(211, 288);
            this.btnSaveTeacher.Margin = new System.Windows.Forms.Padding(2);
            this.btnSaveTeacher.Name = "btnSaveTeacher";
            this.btnSaveTeacher.Size = new System.Drawing.Size(63, 20);
            this.btnSaveTeacher.TabIndex = 6;
            this.btnSaveTeacher.Text = "Guardar";
            this.btnSaveTeacher.UseVisualStyleBackColor = true;
            this.btnSaveTeacher.Click += new System.EventHandler(this.btnSaveTeacher_Click);
            // 
            // cmbTeacher
            // 
            this.cmbTeacher.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTeacher.FormattingEnabled = true;
            this.cmbTeacher.Location = new System.Drawing.Point(4, 24);
            this.cmbTeacher.Margin = new System.Windows.Forms.Padding(2);
            this.cmbTeacher.Name = "cmbTeacher";
            this.cmbTeacher.Size = new System.Drawing.Size(92, 21);
            this.cmbTeacher.TabIndex = 1;
            // 
            // lblTeacher
            // 
            this.lblTeacher.AutoSize = true;
            this.lblTeacher.Location = new System.Drawing.Point(2, 7);
            this.lblTeacher.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTeacher.Name = "lblTeacher";
            this.lblTeacher.Size = new System.Drawing.Size(51, 13);
            this.lblTeacher.TabIndex = 0;
            this.lblTeacher.Text = "Professor";
            // 
            // tpClasses
            // 
            this.tpClasses.Controls.Add(this.btnUpdate);
            this.tpClasses.Controls.Add(this.numCapacity);
            this.tpClasses.Controls.Add(this.cmbClass);
            this.tpClasses.Controls.Add(this.lblCurrentCapacity);
            this.tpClasses.Controls.Add(this.lblCapacity);
            this.tpClasses.Controls.Add(this.lblSelectClass);
            this.tpClasses.Location = new System.Drawing.Point(4, 22);
            this.tpClasses.Margin = new System.Windows.Forms.Padding(2);
            this.tpClasses.Name = "tpClasses";
            this.tpClasses.Padding = new System.Windows.Forms.Padding(2);
            this.tpClasses.Size = new System.Drawing.Size(485, 316);
            this.tpClasses.TabIndex = 2;
            this.tpClasses.Text = "Capacidade da turma";
            this.tpClasses.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(195, 292);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(94, 20);
            this.btnUpdate.TabIndex = 11;
            this.btnUpdate.Text = "Atualizar";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // numCapacity
            // 
            this.numCapacity.Location = new System.Drawing.Point(372, 21);
            this.numCapacity.Margin = new System.Windows.Forms.Padding(2);
            this.numCapacity.Name = "numCapacity";
            this.numCapacity.Size = new System.Drawing.Size(109, 20);
            this.numCapacity.TabIndex = 10;
            // 
            // cmbClass
            // 
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.FormattingEnabled = true;
            this.cmbClass.Location = new System.Drawing.Point(7, 21);
            this.cmbClass.Margin = new System.Windows.Forms.Padding(2);
            this.cmbClass.Name = "cmbClass";
            this.cmbClass.Size = new System.Drawing.Size(92, 21);
            this.cmbClass.TabIndex = 9;
            this.cmbClass.SelectedIndexChanged += new System.EventHandler(this.cmbClass_SelectedIndexChanged);
            // 
            // lblCurrentCapacity
            // 
            this.lblCurrentCapacity.AutoSize = true;
            this.lblCurrentCapacity.Location = new System.Drawing.Point(9, 65);
            this.lblCurrentCapacity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCurrentCapacity.Name = "lblCurrentCapacity";
            this.lblCurrentCapacity.Size = new System.Drawing.Size(94, 13);
            this.lblCurrentCapacity.TabIndex = 8;
            this.lblCurrentCapacity.Text = "Capacidade Atual:";
            // 
            // lblCapacity
            // 
            this.lblCapacity.AutoSize = true;
            this.lblCapacity.Location = new System.Drawing.Point(370, 7);
            this.lblCapacity.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCapacity.Name = "lblCapacity";
            this.lblCapacity.Size = new System.Drawing.Size(112, 13);
            this.lblCapacity.TabIndex = 7;
            this.lblCapacity.Text = "Aumentar Capacidade";
            // 
            // lblSelectClass
            // 
            this.lblSelectClass.AutoSize = true;
            this.lblSelectClass.Location = new System.Drawing.Point(4, 6);
            this.lblSelectClass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSelectClass.Name = "lblSelectClass";
            this.lblSelectClass.Size = new System.Drawing.Size(86, 13);
            this.lblSelectClass.TabIndex = 6;
            this.lblSelectClass.Text = "Selecionar turma";
            // 
            // tpValidateData
            // 
            this.tpValidateData.Controls.Add(this.btnReject);
            this.tpValidateData.Controls.Add(this.btnApprove);
            this.tpValidateData.Controls.Add(this.lblPendingRequests);
            this.tpValidateData.Controls.Add(this.lvRequests);
            this.tpValidateData.Location = new System.Drawing.Point(4, 22);
            this.tpValidateData.Margin = new System.Windows.Forms.Padding(2);
            this.tpValidateData.Name = "tpValidateData";
            this.tpValidateData.Padding = new System.Windows.Forms.Padding(2);
            this.tpValidateData.Size = new System.Drawing.Size(485, 316);
            this.tpValidateData.TabIndex = 3;
            this.tpValidateData.Text = "Validar os Dados";
            this.tpValidateData.UseVisualStyleBackColor = true;
            // 
            // btnReject
            // 
            this.btnReject.Location = new System.Drawing.Point(286, 289);
            this.btnReject.Margin = new System.Windows.Forms.Padding(2);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(71, 23);
            this.btnReject.TabIndex = 3;
            this.btnReject.Text = "Rejeitar";
            this.btnReject.UseVisualStyleBackColor = true;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // btnApprove
            // 
            this.btnApprove.Location = new System.Drawing.Point(156, 289);
            this.btnApprove.Margin = new System.Windows.Forms.Padding(2);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(71, 23);
            this.btnApprove.TabIndex = 2;
            this.btnApprove.Text = "Aprovar";
            this.btnApprove.UseVisualStyleBackColor = true;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // lblPendingRequests
            // 
            this.lblPendingRequests.AutoSize = true;
            this.lblPendingRequests.Location = new System.Drawing.Point(6, 2);
            this.lblPendingRequests.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPendingRequests.Name = "lblPendingRequests";
            this.lblPendingRequests.Size = new System.Drawing.Size(102, 13);
            this.lblPendingRequests.TabIndex = 1;
            this.lblPendingRequests.Text = "Pedidos Pendentes:";
            // 
            // lvRequests
            // 
            this.lvRequests.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRequestID,
            this.colRequester,
            this.colChange,
            this.colOldValue,
            this.colNewValue});
            this.lvRequests.FullRowSelect = true;
            this.lvRequests.HideSelection = false;
            this.lvRequests.Location = new System.Drawing.Point(9, 17);
            this.lvRequests.Margin = new System.Windows.Forms.Padding(2);
            this.lvRequests.Name = "lvRequests";
            this.lvRequests.Size = new System.Drawing.Size(462, 268);
            this.lvRequests.TabIndex = 0;
            this.lvRequests.UseCompatibleStateImageBehavior = false;
            this.lvRequests.View = System.Windows.Forms.View.Details;
            // 
            // colRequestID
            // 
            this.colRequestID.Text = "ID";
            // 
            // colRequester
            // 
            this.colRequester.Text = "Solicitante";
            this.colRequester.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colRequester.Width = 80;
            // 
            // colChange
            // 
            this.colChange.Text = "Alteração";
            this.colChange.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colChange.Width = 80;
            // 
            // colOldValue
            // 
            this.colOldValue.Text = "Antigo";
            this.colOldValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.colOldValue.Width = 80;
            // 
            // colNewValue
            // 
            this.colNewValue.Text = "Novo";
            this.colNewValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.colNewValue.Width = 80;
            // 
            // tpSearch
            // 
            this.tpSearch.Controls.Add(this.lvSearchResults);
            this.tpSearch.Controls.Add(this.btnSearch);
            this.tpSearch.Controls.Add(this.cmbFilter);
            this.tpSearch.Controls.Add(this.txtSearch);
            this.tpSearch.Controls.Add(this.lblFilter);
            this.tpSearch.Controls.Add(this.lblSearch);
            this.tpSearch.Location = new System.Drawing.Point(4, 22);
            this.tpSearch.Margin = new System.Windows.Forms.Padding(2);
            this.tpSearch.Name = "tpSearch";
            this.tpSearch.Padding = new System.Windows.Forms.Padding(2);
            this.tpSearch.Size = new System.Drawing.Size(485, 316);
            this.tpSearch.TabIndex = 4;
            this.tpSearch.Text = "Pesquisar";
            this.tpSearch.UseVisualStyleBackColor = true;
            // 
            // lvSearchResults
            // 
            this.lvSearchResults.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colSearchID,
            this.colSearchName,
            this.colSearchType,
            this.colStatus});
            this.lvSearchResults.HideSelection = false;
            this.lvSearchResults.Location = new System.Drawing.Point(6, 40);
            this.lvSearchResults.Margin = new System.Windows.Forms.Padding(2);
            this.lvSearchResults.Name = "lvSearchResults";
            this.lvSearchResults.Size = new System.Drawing.Size(475, 247);
            this.lvSearchResults.TabIndex = 5;
            this.lvSearchResults.UseCompatibleStateImageBehavior = false;
            this.lvSearchResults.View = System.Windows.Forms.View.Details;
            // 
            // colSearchID
            // 
            this.colSearchID.Text = "ID";
            this.colSearchID.Width = 136;
            // 
            // colSearchName
            // 
            this.colSearchName.Text = "Nome";
            this.colSearchName.Width = 127;
            // 
            // colSearchType
            // 
            this.colSearchType.Text = "Tipo";
            this.colSearchType.Width = 105;
            // 
            // colStatus
            // 
            this.colStatus.Text = "Estado";
            this.colStatus.Width = 264;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(209, 289);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(67, 21);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Pesquisar";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // cmbFilter
            // 
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FormattingEnabled = true;
            this.cmbFilter.Location = new System.Drawing.Point(389, 4);
            this.cmbFilter.Margin = new System.Windows.Forms.Padding(2);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(92, 21);
            this.cmbFilter.TabIndex = 3;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(54, 4);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(2);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(158, 20);
            this.txtSearch.TabIndex = 2;
            // 
            // lblFilter
            // 
            this.lblFilter.AutoSize = true;
            this.lblFilter.Location = new System.Drawing.Point(356, 7);
            this.lblFilter.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(29, 13);
            this.lblFilter.TabIndex = 1;
            this.lblFilter.Text = "Filtro";
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(2, 7);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(50, 13);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Pesquisa";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 366);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.tabControlAdmin);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.Text = "MenuAdmin";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.tabControlAdmin.ResumeLayout(false);
            this.tpEntities.ResumeLayout(false);
            this.tpEntities.PerformLayout();
            this.tpTeachers.ResumeLayout(false);
            this.tpTeachers.PerformLayout();
            this.tpClasses.ResumeLayout(false);
            this.tpClasses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCapacity)).EndInit();
            this.tpValidateData.ResumeLayout(false);
            this.tpValidateData.PerformLayout();
            this.tpSearch.ResumeLayout(false);
            this.tpSearch.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabControlAdmin;
        private System.Windows.Forms.TabPage tpEntities;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.ListBox lstStudents;
        private System.Windows.Forms.Button btnCreateUser;
        private System.Windows.Forms.TabPage tpTeachers;
        private System.Windows.Forms.Button btnSaveTeacher;
        private System.Windows.Forms.ComboBox cmbTeacher;
        private System.Windows.Forms.Label lblTeacher;
        private System.Windows.Forms.TabPage tpClasses;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.NumericUpDown numCapacity;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Label lblCurrentCapacity;
        private System.Windows.Forms.Label lblCapacity;
        private System.Windows.Forms.Label lblSelectClass;
        private System.Windows.Forms.TabPage tpValidateData;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Label lblPendingRequests;
        private System.Windows.Forms.ListView lvRequests;
        private System.Windows.Forms.ColumnHeader colRequestID;
        private System.Windows.Forms.ColumnHeader colRequester;
        private System.Windows.Forms.ColumnHeader colChange;
        private System.Windows.Forms.ColumnHeader colOldValue;
        private System.Windows.Forms.ColumnHeader colNewValue;
        private System.Windows.Forms.TabPage tpSearch;
        private System.Windows.Forms.ListView lvSearchResults;
        private System.Windows.Forms.ColumnHeader colSearchID;
        private System.Windows.Forms.ColumnHeader colSearchName;
        private System.Windows.Forms.ColumnHeader colSearchType;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.CheckedListBox clbSubject;
        private System.Windows.Forms.Label lblClassAss;
        private System.Windows.Forms.Label lblSubject;
        private System.Windows.Forms.CheckedListBox clbClass;
        private System.Windows.Forms.Button btnCreateClass;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ListBox lstClass;
        private System.Windows.Forms.Label lblTeachers;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox lstTeachers;
    }
}