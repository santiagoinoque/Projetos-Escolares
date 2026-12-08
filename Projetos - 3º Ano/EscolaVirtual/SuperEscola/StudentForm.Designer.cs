namespace SuperEscola
{
    partial class StudentForm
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
            this.tbProfile = new System.Windows.Forms.TabPage();
            this.txtClassName = new System.Windows.Forms.TextBox();
            this.txtBirthDate = new System.Windows.Forms.TextBox();
            this.txtHouse2 = new System.Windows.Forms.TextBox();
            this.txtHouse = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtNif = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblStatus2 = new System.Windows.Forms.Label();
            this.cbClass = new System.Windows.Forms.ComboBox();
            this.lblClassData = new System.Windows.Forms.Label();
            this.lblHouse = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblBirthDate = new System.Windows.Forms.Label();
            this.lblNif = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.tbMesage = new System.Windows.Forms.TabPage();
            this.btnMessageSend = new System.Windows.Forms.Button();
            this.btnSeen = new System.Windows.Forms.Button();
            this.lblMensage = new System.Windows.Forms.Label();
            this.lblSentDate = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblMsgSelected = new System.Windows.Forms.Label();
            this.lstMessages = new System.Windows.Forms.ListView();
            this.chSender = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chSubjetMessage = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chDateMessages = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chState = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpCard = new System.Windows.Forms.TabPage();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.lblHistoric = new System.Windows.Forms.Label();
            this.ltvHistoric = new System.Windows.Forms.ListView();
            this.chDateHist = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chAmmount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.txtDeposit = new System.Windows.Forms.TextBox();
            this.lblDeposit = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.tpMissing = new System.Windows.Forms.TabPage();
            this.lblTotalMissing = new System.Windows.Forms.Label();
            this.lblJustified = new System.Windows.Forms.Label();
            this.lblUnjustified = new System.Windows.Forms.Label();
            this.lstMissing = new System.Windows.Forms.ListView();
            this.chDate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chSubject = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chTeacher2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cbSubjectMissed = new System.Windows.Forms.ComboBox();
            this.lblSubjectMissed = new System.Windows.Forms.Label();
            this.tpGrades = new System.Windows.Forms.TabPage();
            this.cbYear = new System.Windows.Forms.ComboBox();
            this.blYear = new System.Windows.Forms.Label();
            this.cbSubject = new System.Windows.Forms.ComboBox();
            this.lblSubjectGrade = new System.Windows.Forms.Label();
            this.lblNum = new System.Windows.Forms.Label();
            this.lstGrades = new System.Windows.Forms.ListView();
            this.chDiscipline = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chTeacher = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chModule = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.chGrade = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tpStart = new System.Windows.Forms.TabPage();
            this.lblMesages = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblMissed = new System.Windows.Forms.Label();
            this.lblAverage = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.lblinfo = new System.Windows.Forms.Label();
            this.tabStart = new System.Windows.Forms.TabControl();
            this.tbProfile.SuspendLayout();
            this.tbMesage.SuspendLayout();
            this.tpCard.SuspendLayout();
            this.tpMissing.SuspendLayout();
            this.tpGrades.SuspendLayout();
            this.tpStart.SuspendLayout();
            this.tabStart.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(438, 343);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(2);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(56, 19);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Sair";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // tbProfile
            // 
            this.tbProfile.Controls.Add(this.txtClassName);
            this.tbProfile.Controls.Add(this.txtBirthDate);
            this.tbProfile.Controls.Add(this.txtHouse2);
            this.tbProfile.Controls.Add(this.txtHouse);
            this.tbProfile.Controls.Add(this.txtPhone);
            this.tbProfile.Controls.Add(this.txtEmail);
            this.tbProfile.Controls.Add(this.txtNif);
            this.tbProfile.Controls.Add(this.txtName);
            this.tbProfile.Controls.Add(this.lblStatus2);
            this.tbProfile.Controls.Add(this.cbClass);
            this.tbProfile.Controls.Add(this.lblClassData);
            this.tbProfile.Controls.Add(this.lblHouse);
            this.tbProfile.Controls.Add(this.lblPhone);
            this.tbProfile.Controls.Add(this.lblEmail);
            this.tbProfile.Controls.Add(this.lblBirthDate);
            this.tbProfile.Controls.Add(this.lblNif);
            this.tbProfile.Controls.Add(this.lblName);
            this.tbProfile.Controls.Add(this.btnEdit);
            this.tbProfile.Controls.Add(this.btnSave);
            this.tbProfile.Location = new System.Drawing.Point(4, 22);
            this.tbProfile.Margin = new System.Windows.Forms.Padding(2);
            this.tbProfile.Name = "tbProfile";
            this.tbProfile.Padding = new System.Windows.Forms.Padding(2);
            this.tbProfile.Size = new System.Drawing.Size(485, 316);
            this.tbProfile.TabIndex = 6;
            this.tbProfile.Text = "Perfil";
            this.tbProfile.UseVisualStyleBackColor = true;
            // 
            // txtClassName
            // 
            this.txtClassName.Location = new System.Drawing.Point(65, 184);
            this.txtClassName.Margin = new System.Windows.Forms.Padding(2);
            this.txtClassName.Name = "txtClassName";
            this.txtClassName.ReadOnly = true;
            this.txtClassName.Size = new System.Drawing.Size(146, 20);
            this.txtClassName.TabIndex = 21;
            // 
            // txtBirthDate
            // 
            this.txtBirthDate.Location = new System.Drawing.Point(141, 59);
            this.txtBirthDate.Margin = new System.Windows.Forms.Padding(2);
            this.txtBirthDate.Name = "txtBirthDate";
            this.txtBirthDate.ReadOnly = true;
            this.txtBirthDate.Size = new System.Drawing.Size(146, 20);
            this.txtBirthDate.TabIndex = 20;
            // 
            // txtHouse2
            // 
            this.txtHouse2.Location = new System.Drawing.Point(65, 156);
            this.txtHouse2.Margin = new System.Windows.Forms.Padding(2);
            this.txtHouse2.Name = "txtHouse2";
            this.txtHouse2.ReadOnly = true;
            this.txtHouse2.Size = new System.Drawing.Size(146, 20);
            this.txtHouse2.TabIndex = 13;
            // 
            // txtHouse
            // 
            this.txtHouse.Location = new System.Drawing.Point(65, 133);
            this.txtHouse.Margin = new System.Windows.Forms.Padding(2);
            this.txtHouse.Name = "txtHouse";
            this.txtHouse.ReadOnly = true;
            this.txtHouse.Size = new System.Drawing.Size(146, 20);
            this.txtHouse.TabIndex = 12;
            // 
            // txtPhone
            // 
            this.txtPhone.Location = new System.Drawing.Point(143, 109);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(2);
            this.txtPhone.MaxLength = 9;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.ReadOnly = true;
            this.txtPhone.Size = new System.Drawing.Size(146, 20);
            this.txtPhone.TabIndex = 11;
            this.txtPhone.TextChanged += new System.EventHandler(this.txtPhone_TextChanged);
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(48, 84);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(146, 20);
            this.txtEmail.TabIndex = 7;
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // txtNif
            // 
            this.txtNif.Location = new System.Drawing.Point(34, 36);
            this.txtNif.Margin = new System.Windows.Forms.Padding(2);
            this.txtNif.MaxLength = 9;
            this.txtNif.Name = "txtNif";
            this.txtNif.ReadOnly = true;
            this.txtNif.Size = new System.Drawing.Size(146, 20);
            this.txtNif.TabIndex = 6;
            this.txtNif.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNif_KeyPress);
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(113, 11);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.ReadOnly = true;
            this.txtName.Size = new System.Drawing.Size(146, 20);
            this.txtName.TabIndex = 5;
            // 
            // lblStatus2
            // 
            this.lblStatus2.AutoSize = true;
            this.lblStatus2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblStatus2.Location = new System.Drawing.Point(4, 289);
            this.lblStatus2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus2.Name = "lblStatus2";
            this.lblStatus2.Size = new System.Drawing.Size(296, 17);
            this.lblStatus2.TabIndex = 19;
            this.lblStatus2.Text = "Estado do pedido: Sem alterações pendentes";
            // 
            // cbClass
            // 
            this.cbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClass.FormattingEnabled = true;
            this.cbClass.Location = new System.Drawing.Point(65, 183);
            this.cbClass.Margin = new System.Windows.Forms.Padding(2);
            this.cbClass.Name = "cbClass";
            this.cbClass.Size = new System.Drawing.Size(146, 21);
            this.cbClass.TabIndex = 16;
            this.cbClass.Visible = false;
            // 
            // lblClassData
            // 
            this.lblClassData.AutoSize = true;
            this.lblClassData.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblClassData.Location = new System.Drawing.Point(4, 183);
            this.lblClassData.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClassData.Name = "lblClassData";
            this.lblClassData.Size = new System.Drawing.Size(57, 17);
            this.lblClassData.TabIndex = 14;
            this.lblClassData.Text = "Turma: ";
            // 
            // lblHouse
            // 
            this.lblHouse.AutoSize = true;
            this.lblHouse.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblHouse.Location = new System.Drawing.Point(4, 134);
            this.lblHouse.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHouse.Name = "lblHouse";
            this.lblHouse.Size = new System.Drawing.Size(64, 17);
            this.lblHouse.TabIndex = 9;
            this.lblHouse.Text = "Morada: ";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblPhone.Location = new System.Drawing.Point(4, 108);
            this.lblPhone.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(146, 17);
            this.lblPhone.TabIndex = 8;
            this.lblPhone.Text = "Número de Telefone: ";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblEmail.Location = new System.Drawing.Point(4, 84);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(50, 17);
            this.lblEmail.TabIndex = 3;
            this.lblEmail.Text = "Email: ";
            // 
            // lblBirthDate
            // 
            this.lblBirthDate.AutoSize = true;
            this.lblBirthDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblBirthDate.Location = new System.Drawing.Point(4, 59);
            this.lblBirthDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBirthDate.Name = "lblBirthDate";
            this.lblBirthDate.Size = new System.Drawing.Size(142, 17);
            this.lblBirthDate.TabIndex = 2;
            this.lblBirthDate.Text = "Data de nascimento: ";
            // 
            // lblNif
            // 
            this.lblNif.AutoSize = true;
            this.lblNif.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblNif.Location = new System.Drawing.Point(4, 36);
            this.lblNif.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNif.Name = "lblNif";
            this.lblNif.Size = new System.Drawing.Size(37, 17);
            this.lblNif.TabIndex = 1;
            this.lblNif.Text = "NIF: ";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblName.Location = new System.Drawing.Point(4, 11);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(116, 17);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "Nome Completo: ";
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.btnEdit.Location = new System.Drawing.Point(204, 231);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(64, 29);
            this.btnEdit.TabIndex = 17;
            this.btnEdit.Text = "Editar";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.btnSave.Location = new System.Drawing.Point(204, 231);
            this.btnSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(64, 29);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "Guardar";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tbMesage
            // 
            this.tbMesage.Controls.Add(this.btnMessageSend);
            this.tbMesage.Controls.Add(this.btnSeen);
            this.tbMesage.Controls.Add(this.lblMensage);
            this.tbMesage.Controls.Add(this.lblSentDate);
            this.tbMesage.Controls.Add(this.lblFrom);
            this.tbMesage.Controls.Add(this.lblMsgSelected);
            this.tbMesage.Controls.Add(this.lstMessages);
            this.tbMesage.Location = new System.Drawing.Point(4, 22);
            this.tbMesage.Margin = new System.Windows.Forms.Padding(2);
            this.tbMesage.Name = "tbMesage";
            this.tbMesage.Size = new System.Drawing.Size(485, 316);
            this.tbMesage.TabIndex = 4;
            this.tbMesage.Text = "Mensagens";
            this.tbMesage.UseVisualStyleBackColor = true;
            // 
            // btnMessageSend
            // 
            this.btnMessageSend.Location = new System.Drawing.Point(244, 290);
            this.btnMessageSend.Margin = new System.Windows.Forms.Padding(2);
            this.btnMessageSend.Name = "btnMessageSend";
            this.btnMessageSend.Size = new System.Drawing.Size(111, 24);
            this.btnMessageSend.TabIndex = 16;
            this.btnMessageSend.Text = "Enviar Mensagem";
            this.btnMessageSend.UseVisualStyleBackColor = true;
            // 
            // btnSeen
            // 
            this.btnSeen.Location = new System.Drawing.Point(129, 290);
            this.btnSeen.Margin = new System.Windows.Forms.Padding(2);
            this.btnSeen.Name = "btnSeen";
            this.btnSeen.Size = new System.Drawing.Size(111, 24);
            this.btnSeen.TabIndex = 15;
            this.btnSeen.Text = "Marcar como lida";
            this.btnSeen.UseVisualStyleBackColor = true;
            // 
            // lblMensage
            // 
            this.lblMensage.AutoSize = true;
            this.lblMensage.Location = new System.Drawing.Point(6, 252);
            this.lblMensage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMensage.Name = "lblMensage";
            this.lblMensage.Size = new System.Drawing.Size(25, 13);
            this.lblMensage.TabIndex = 5;
            this.lblMensage.Text = "000";
            // 
            // lblSentDate
            // 
            this.lblSentDate.AutoSize = true;
            this.lblSentDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblSentDate.Location = new System.Drawing.Point(6, 235);
            this.lblSentDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSentDate.Name = "lblSentDate";
            this.lblSentDate.Size = new System.Drawing.Size(46, 17);
            this.lblSentDate.TabIndex = 4;
            this.lblSentDate.Text = "Data: ";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblFrom.Location = new System.Drawing.Point(6, 219);
            this.lblFrom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(34, 17);
            this.lblFrom.TabIndex = 3;
            this.lblFrom.Text = "De: ";
            // 
            // lblMsgSelected
            // 
            this.lblMsgSelected.AutoSize = true;
            this.lblMsgSelected.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.12F);
            this.lblMsgSelected.Location = new System.Drawing.Point(146, 196);
            this.lblMsgSelected.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMsgSelected.Name = "lblMsgSelected";
            this.lblMsgSelected.Size = new System.Drawing.Size(185, 20);
            this.lblMsgSelected.TabIndex = 2;
            this.lblMsgSelected.Text = "Mensagem selecionada";
            // 
            // lstMessages
            // 
            this.lstMessages.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chSender,
            this.chSubjetMessage,
            this.chDateMessages,
            this.chState});
            this.lstMessages.FullRowSelect = true;
            this.lstMessages.HideSelection = false;
            this.lstMessages.Location = new System.Drawing.Point(0, 0);
            this.lstMessages.Margin = new System.Windows.Forms.Padding(2);
            this.lstMessages.Name = "lstMessages";
            this.lstMessages.Size = new System.Drawing.Size(483, 194);
            this.lstMessages.TabIndex = 1;
            this.lstMessages.UseCompatibleStateImageBehavior = false;
            this.lstMessages.View = System.Windows.Forms.View.Details;
            // 
            // chSender
            // 
            this.chSender.Text = "Remetente";
            this.chSender.Width = 110;
            // 
            // chSubjetMessage
            // 
            this.chSubjetMessage.Text = "Assunto";
            this.chSubjetMessage.Width = 150;
            // 
            // chDateMessages
            // 
            this.chDateMessages.Text = "Data";
            this.chDateMessages.Width = 128;
            // 
            // chState
            // 
            this.chState.Text = "Estado";
            this.chState.Width = 91;
            // 
            // tpCard
            // 
            this.tpCard.Controls.Add(this.btnDeposit);
            this.tpCard.Controls.Add(this.lblHistoric);
            this.tpCard.Controls.Add(this.ltvHistoric);
            this.tpCard.Controls.Add(this.txtDeposit);
            this.tpCard.Controls.Add(this.lblDeposit);
            this.tpCard.Controls.Add(this.lblBalance);
            this.tpCard.Controls.Add(this.lblCurrent);
            this.tpCard.Location = new System.Drawing.Point(4, 22);
            this.tpCard.Margin = new System.Windows.Forms.Padding(2);
            this.tpCard.Name = "tpCard";
            this.tpCard.Padding = new System.Windows.Forms.Padding(2);
            this.tpCard.Size = new System.Drawing.Size(485, 316);
            this.tpCard.TabIndex = 2;
            this.tpCard.Text = "Cartão";
            this.tpCard.UseVisualStyleBackColor = true;
            // 
            // btnDeposit
            // 
            this.btnDeposit.Location = new System.Drawing.Point(289, 291);
            this.btnDeposit.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(73, 21);
            this.btnDeposit.TabIndex = 3;
            this.btnDeposit.Text = "Depositar";
            this.btnDeposit.UseVisualStyleBackColor = true;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // lblHistoric
            // 
            this.lblHistoric.AutoSize = true;
            this.lblHistoric.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblHistoric.Location = new System.Drawing.Point(8, 25);
            this.lblHistoric.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblHistoric.Name = "lblHistoric";
            this.lblHistoric.Size = new System.Drawing.Size(63, 17);
            this.lblHistoric.TabIndex = 5;
            this.lblHistoric.Text = "Histórico";
            // 
            // ltvHistoric
            // 
            this.ltvHistoric.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chDateHist,
            this.chAmmount});
            this.ltvHistoric.HideSelection = false;
            this.ltvHistoric.Location = new System.Drawing.Point(5, 44);
            this.ltvHistoric.Margin = new System.Windows.Forms.Padding(2);
            this.ltvHistoric.Name = "ltvHistoric";
            this.ltvHistoric.Size = new System.Drawing.Size(476, 227);
            this.ltvHistoric.TabIndex = 4;
            this.ltvHistoric.UseCompatibleStateImageBehavior = false;
            this.ltvHistoric.View = System.Windows.Forms.View.Details;
            // 
            // chDateHist
            // 
            this.chDateHist.DisplayIndex = 1;
            this.chDateHist.Text = "Data";
            this.chDateHist.Width = 118;
            // 
            // chAmmount
            // 
            this.chAmmount.DisplayIndex = 0;
            this.chAmmount.Text = "Quantidade";
            this.chAmmount.Width = 124;
            // 
            // txtDeposit
            // 
            this.txtDeposit.Location = new System.Drawing.Point(122, 292);
            this.txtDeposit.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeposit.Name = "txtDeposit";
            this.txtDeposit.Size = new System.Drawing.Size(163, 20);
            this.txtDeposit.TabIndex = 3;
            this.txtDeposit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDeposit_KeyPress);
            // 
            // lblDeposit
            // 
            this.lblDeposit.AutoSize = true;
            this.lblDeposit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblDeposit.Location = new System.Drawing.Point(124, 273);
            this.lblDeposit.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeposit.Name = "lblDeposit";
            this.lblDeposit.Size = new System.Drawing.Size(114, 17);
            this.lblDeposit.TabIndex = 3;
            this.lblDeposit.Text = "Efetuar Depósito";
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.12F);
            this.lblBalance.Location = new System.Drawing.Point(213, 22);
            this.lblBalance.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(58, 20);
            this.lblBalance.TabIndex = 1;
            this.lblBalance.Text = "00,00€";
            // 
            // lblCurrent
            // 
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.12F);
            this.lblCurrent.Location = new System.Drawing.Point(195, 2);
            this.lblCurrent.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(94, 20);
            this.lblCurrent.TabIndex = 0;
            this.lblCurrent.Text = "Saldo Atual";
            // 
            // tpMissing
            // 
            this.tpMissing.Controls.Add(this.lblTotalMissing);
            this.tpMissing.Controls.Add(this.lblJustified);
            this.tpMissing.Controls.Add(this.lblUnjustified);
            this.tpMissing.Controls.Add(this.lstMissing);
            this.tpMissing.Controls.Add(this.cbStatus);
            this.tpMissing.Controls.Add(this.lblStatus);
            this.tpMissing.Controls.Add(this.cbSubjectMissed);
            this.tpMissing.Controls.Add(this.lblSubjectMissed);
            this.tpMissing.Location = new System.Drawing.Point(4, 22);
            this.tpMissing.Margin = new System.Windows.Forms.Padding(2);
            this.tpMissing.Name = "tpMissing";
            this.tpMissing.Padding = new System.Windows.Forms.Padding(2);
            this.tpMissing.Size = new System.Drawing.Size(485, 316);
            this.tpMissing.TabIndex = 1;
            this.tpMissing.Text = "Faltas";
            this.tpMissing.UseVisualStyleBackColor = true;
            // 
            // lblTotalMissing
            // 
            this.lblTotalMissing.AutoSize = true;
            this.lblTotalMissing.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblTotalMissing.Location = new System.Drawing.Point(332, 262);
            this.lblTotalMissing.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTotalMissing.Name = "lblTotalMissing";
            this.lblTotalMissing.Size = new System.Drawing.Size(110, 17);
            this.lblTotalMissing.TabIndex = 19;
            this.lblTotalMissing.Text = "Total de Faltas: ";
            // 
            // lblJustified
            // 
            this.lblJustified.AutoSize = true;
            this.lblJustified.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblJustified.Location = new System.Drawing.Point(6, 262);
            this.lblJustified.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblJustified.Name = "lblJustified";
            this.lblJustified.Size = new System.Drawing.Size(128, 17);
            this.lblJustified.TabIndex = 18;
            this.lblJustified.Text = "Faltas justificadas: ";
            // 
            // lblUnjustified
            // 
            this.lblUnjustified.AutoSize = true;
            this.lblUnjustified.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblUnjustified.Location = new System.Drawing.Point(6, 289);
            this.lblUnjustified.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblUnjustified.Name = "lblUnjustified";
            this.lblUnjustified.Size = new System.Drawing.Size(139, 17);
            this.lblUnjustified.TabIndex = 17;
            this.lblUnjustified.Text = "Faltas injustificadas: ";
            // 
            // lstMissing
            // 
            this.lstMissing.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chDate,
            this.chSubject,
            this.chTeacher2});
            this.lstMissing.HideSelection = false;
            this.lstMissing.Location = new System.Drawing.Point(0, 58);
            this.lstMissing.Margin = new System.Windows.Forms.Padding(2);
            this.lstMissing.Name = "lstMissing";
            this.lstMissing.Size = new System.Drawing.Size(476, 201);
            this.lstMissing.TabIndex = 16;
            this.lstMissing.UseCompatibleStateImageBehavior = false;
            this.lstMissing.View = System.Windows.Forms.View.Details;
            // 
            // chDate
            // 
            this.chDate.DisplayIndex = 2;
            this.chDate.Text = "Data";
            this.chDate.Width = 180;
            // 
            // chSubject
            // 
            this.chSubject.DisplayIndex = 0;
            this.chSubject.Text = "Disciplina";
            this.chSubject.Width = 180;
            // 
            // chTeacher2
            // 
            this.chTeacher2.DisplayIndex = 1;
            this.chTeacher2.Text = "Professor";
            this.chTeacher2.Width = 180;
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Location = new System.Drawing.Point(75, 30);
            this.cbStatus.Margin = new System.Windows.Forms.Padding(2);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(92, 21);
            this.cbStatus.TabIndex = 15;
            this.cbStatus.SelectedIndexChanged += new System.EventHandler(this.cbStatus_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblStatus.Location = new System.Drawing.Point(6, 31);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 17);
            this.lblStatus.TabIndex = 14;
            this.lblStatus.Text = "Estado: ";
            // 
            // cbSubjectMissed
            // 
            this.cbSubjectMissed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSubjectMissed.FormattingEnabled = true;
            this.cbSubjectMissed.Location = new System.Drawing.Point(75, 6);
            this.cbSubjectMissed.Margin = new System.Windows.Forms.Padding(2);
            this.cbSubjectMissed.Name = "cbSubjectMissed";
            this.cbSubjectMissed.Size = new System.Drawing.Size(92, 21);
            this.cbSubjectMissed.TabIndex = 13;
            // 
            // lblSubjectMissed
            // 
            this.lblSubjectMissed.AutoSize = true;
            this.lblSubjectMissed.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblSubjectMissed.Location = new System.Drawing.Point(4, 6);
            this.lblSubjectMissed.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubjectMissed.Name = "lblSubjectMissed";
            this.lblSubjectMissed.Size = new System.Drawing.Size(76, 17);
            this.lblSubjectMissed.TabIndex = 12;
            this.lblSubjectMissed.Text = "Disciplina: ";
            // 
            // tpGrades
            // 
            this.tpGrades.Controls.Add(this.cbYear);
            this.tpGrades.Controls.Add(this.blYear);
            this.tpGrades.Controls.Add(this.cbSubject);
            this.tpGrades.Controls.Add(this.lblSubjectGrade);
            this.tpGrades.Controls.Add(this.lblNum);
            this.tpGrades.Controls.Add(this.lstGrades);
            this.tpGrades.Location = new System.Drawing.Point(4, 22);
            this.tpGrades.Margin = new System.Windows.Forms.Padding(2);
            this.tpGrades.Name = "tpGrades";
            this.tpGrades.Padding = new System.Windows.Forms.Padding(2);
            this.tpGrades.Size = new System.Drawing.Size(485, 316);
            this.tpGrades.TabIndex = 0;
            this.tpGrades.Text = "Notas";
            this.tpGrades.UseVisualStyleBackColor = true;
            // 
            // cbYear
            // 
            this.cbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbYear.FormattingEnabled = true;
            this.cbYear.Location = new System.Drawing.Point(389, 4);
            this.cbYear.Margin = new System.Windows.Forms.Padding(2);
            this.cbYear.Name = "cbYear";
            this.cbYear.Size = new System.Drawing.Size(92, 21);
            this.cbYear.TabIndex = 14;
            // 
            // blYear
            // 
            this.blYear.AutoSize = true;
            this.blYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.blYear.Location = new System.Drawing.Point(307, 5);
            this.blYear.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.blYear.Name = "blYear";
            this.blYear.Size = new System.Drawing.Size(78, 17);
            this.blYear.TabIndex = 13;
            this.blYear.Text = "Ano letivo: ";
            // 
            // cbSubject
            // 
            this.cbSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSubject.FormattingEnabled = true;
            this.cbSubject.Location = new System.Drawing.Point(84, 4);
            this.cbSubject.Margin = new System.Windows.Forms.Padding(2);
            this.cbSubject.Name = "cbSubject";
            this.cbSubject.Size = new System.Drawing.Size(92, 21);
            this.cbSubject.TabIndex = 12;
            this.cbSubject.SelectedIndexChanged += new System.EventHandler(this.cbSubject_SelectedIndexChanged);
            // 
            // lblSubjectGrade
            // 
            this.lblSubjectGrade.AutoSize = true;
            this.lblSubjectGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblSubjectGrade.Location = new System.Drawing.Point(4, 5);
            this.lblSubjectGrade.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubjectGrade.Name = "lblSubjectGrade";
            this.lblSubjectGrade.Size = new System.Drawing.Size(76, 17);
            this.lblSubjectGrade.TabIndex = 11;
            this.lblSubjectGrade.Text = "Disciplina: ";
            // 
            // lblNum
            // 
            this.lblNum.AutoSize = true;
            this.lblNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblNum.Location = new System.Drawing.Point(6, 42);
            this.lblNum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNum.Name = "lblNum";
            this.lblNum.Size = new System.Drawing.Size(89, 17);
            this.lblNum.TabIndex = 10;
            this.lblNum.Text = "Média Geral:";
            // 
            // lstGrades
            // 
            this.lstGrades.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.chDiscipline,
            this.chTeacher,
            this.chModule,
            this.chGrade});
            this.lstGrades.HideSelection = false;
            this.lstGrades.Location = new System.Drawing.Point(2, 61);
            this.lstGrades.Margin = new System.Windows.Forms.Padding(2);
            this.lstGrades.Name = "lstGrades";
            this.lstGrades.Size = new System.Drawing.Size(481, 251);
            this.lstGrades.TabIndex = 0;
            this.lstGrades.UseCompatibleStateImageBehavior = false;
            this.lstGrades.View = System.Windows.Forms.View.Details;
            // 
            // chDiscipline
            // 
            this.chDiscipline.Text = "Disciplina";
            this.chDiscipline.Width = 150;
            // 
            // chTeacher
            // 
            this.chTeacher.Text = "Professor";
            this.chTeacher.Width = 150;
            // 
            // chModule
            // 
            this.chModule.Text = "Módulo";
            this.chModule.Width = 150;
            // 
            // chGrade
            // 
            this.chGrade.Text = "Nota";
            this.chGrade.Width = 150;
            // 
            // tpStart
            // 
            this.tpStart.Controls.Add(this.lblMesages);
            this.tpStart.Controls.Add(this.label1);
            this.tpStart.Controls.Add(this.lblMissed);
            this.tpStart.Controls.Add(this.lblAverage);
            this.tpStart.Controls.Add(this.lblYear);
            this.tpStart.Controls.Add(this.lblClass);
            this.tpStart.Controls.Add(this.lblinfo);
            this.tpStart.Location = new System.Drawing.Point(4, 22);
            this.tpStart.Margin = new System.Windows.Forms.Padding(2);
            this.tpStart.Name = "tpStart";
            this.tpStart.Size = new System.Drawing.Size(485, 316);
            this.tpStart.TabIndex = 3;
            this.tpStart.Text = "Início";
            this.tpStart.UseVisualStyleBackColor = true;
            // 
            // lblMesages
            // 
            this.lblMesages.AutoSize = true;
            this.lblMesages.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.9F);
            this.lblMesages.Location = new System.Drawing.Point(163, 222);
            this.lblMesages.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMesages.Name = "lblMesages";
            this.lblMesages.Size = new System.Drawing.Size(159, 17);
            this.lblMesages.TabIndex = 5;
            this.lblMesages.Text = "Sem mensagens novas.";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.12F);
            this.label1.Location = new System.Drawing.Point(162, 188);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Mensagens Novas";
            // 
            // lblMissed
            // 
            this.lblMissed.AutoSize = true;
            this.lblMissed.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblMissed.Location = new System.Drawing.Point(3, 115);
            this.lblMissed.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMissed.Name = "lblMissed";
            this.lblMissed.Size = new System.Drawing.Size(54, 17);
            this.lblMissed.TabIndex = 4;
            this.lblMissed.Text = "Faltas: ";
            // 
            // lblAverage
            // 
            this.lblAverage.AutoSize = true;
            this.lblAverage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblAverage.Location = new System.Drawing.Point(3, 90);
            this.lblAverage.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAverage.Name = "lblAverage";
            this.lblAverage.Size = new System.Drawing.Size(54, 17);
            this.lblAverage.TabIndex = 3;
            this.lblAverage.Text = "Média: ";
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblYear.Location = new System.Drawing.Point(3, 65);
            this.lblYear.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(41, 17);
            this.lblYear.TabIndex = 2;
            this.lblYear.Text = "Ano: ";
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.1F);
            this.lblClass.Location = new System.Drawing.Point(3, 41);
            this.lblClass.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(57, 17);
            this.lblClass.TabIndex = 1;
            this.lblClass.Text = "Turma: ";
            // 
            // lblinfo
            // 
            this.lblinfo.AutoSize = true;
            this.lblinfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.13F);
            this.lblinfo.Location = new System.Drawing.Point(2, 11);
            this.lblinfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblinfo.Name = "lblinfo";
            this.lblinfo.Size = new System.Drawing.Size(107, 22);
            this.lblinfo.TabIndex = 0;
            this.lblinfo.Text = "Informações";
            // 
            // tabStart
            // 
            this.tabStart.Controls.Add(this.tpStart);
            this.tabStart.Controls.Add(this.tpGrades);
            this.tabStart.Controls.Add(this.tpMissing);
            this.tabStart.Controls.Add(this.tpCard);
            this.tabStart.Controls.Add(this.tbMesage);
            this.tabStart.Controls.Add(this.tbProfile);
            this.tabStart.Location = new System.Drawing.Point(1, 1);
            this.tabStart.Margin = new System.Windows.Forms.Padding(2);
            this.tabStart.Name = "tabStart";
            this.tabStart.SelectedIndex = 0;
            this.tabStart.Size = new System.Drawing.Size(493, 342);
            this.tabStart.TabIndex = 3;
            // 
            // StudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 366);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.tabStart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximizeBox = false;
            this.Name = "StudentForm";
            this.Text = " ";
            this.Load += new System.EventHandler(this.StudentForm_Load);
            this.tbProfile.ResumeLayout(false);
            this.tbProfile.PerformLayout();
            this.tbMesage.ResumeLayout(false);
            this.tbMesage.PerformLayout();
            this.tpCard.ResumeLayout(false);
            this.tpCard.PerformLayout();
            this.tpMissing.ResumeLayout(false);
            this.tpMissing.PerformLayout();
            this.tpGrades.ResumeLayout(false);
            this.tpGrades.PerformLayout();
            this.tpStart.ResumeLayout(false);
            this.tpStart.PerformLayout();
            this.tabStart.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabPage tbProfile;
        private System.Windows.Forms.TextBox txtClassName;
        private System.Windows.Forms.TextBox txtBirthDate;
        private System.Windows.Forms.TextBox txtHouse2;
        private System.Windows.Forms.TextBox txtHouse;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtNif;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblStatus2;
        private System.Windows.Forms.ComboBox cbClass;
        private System.Windows.Forms.Label lblClassData;
        private System.Windows.Forms.Label lblHouse;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblBirthDate;
        private System.Windows.Forms.Label lblNif;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.TabPage tbMesage;
        private System.Windows.Forms.Label lblMensage;
        private System.Windows.Forms.Label lblSentDate;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblMsgSelected;
        private System.Windows.Forms.ListView lstMessages;
        private System.Windows.Forms.ColumnHeader chSender;
        private System.Windows.Forms.ColumnHeader chSubjetMessage;
        private System.Windows.Forms.ColumnHeader chDateMessages;
        private System.Windows.Forms.ColumnHeader chState;
        private System.Windows.Forms.TabPage tpCard;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Label lblHistoric;
        private System.Windows.Forms.ListView ltvHistoric;
        private System.Windows.Forms.ColumnHeader chDateHist;
        private System.Windows.Forms.ColumnHeader chAmmount;
        private System.Windows.Forms.TextBox txtDeposit;
        private System.Windows.Forms.Label lblDeposit;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TabPage tpMissing;
        private System.Windows.Forms.Label lblTotalMissing;
        private System.Windows.Forms.Label lblJustified;
        private System.Windows.Forms.Label lblUnjustified;
        private System.Windows.Forms.ListView lstMissing;
        private System.Windows.Forms.ColumnHeader chDate;
        private System.Windows.Forms.ColumnHeader chSubject;
        private System.Windows.Forms.ColumnHeader chTeacher2;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cbSubjectMissed;
        private System.Windows.Forms.Label lblSubjectMissed;
        private System.Windows.Forms.TabPage tpGrades;
        private System.Windows.Forms.ComboBox cbYear;
        private System.Windows.Forms.Label blYear;
        private System.Windows.Forms.ComboBox cbSubject;
        private System.Windows.Forms.Label lblSubjectGrade;
        private System.Windows.Forms.Label lblNum;
        private System.Windows.Forms.ListView lstGrades;
        private System.Windows.Forms.ColumnHeader chDiscipline;
        private System.Windows.Forms.ColumnHeader chTeacher;
        private System.Windows.Forms.ColumnHeader chModule;
        private System.Windows.Forms.ColumnHeader chGrade;
        private System.Windows.Forms.TabPage tpStart;
        private System.Windows.Forms.Label lblMesages;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblMissed;
        private System.Windows.Forms.Label lblAverage;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblinfo;
        private System.Windows.Forms.TabControl tabStart;
        private System.Windows.Forms.Button btnMessageSend;
        private System.Windows.Forms.Button btnSeen;
    }
}