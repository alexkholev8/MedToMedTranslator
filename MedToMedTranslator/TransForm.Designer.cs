namespace MedToMedTranslator
{
    partial class TransForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TransForm));
            this.grpConnString = new System.Windows.Forms.GroupBox();
            this.grpTransferOptions = new System.Windows.Forms.GroupBox();
            this.optTransferFiles = new System.Windows.Forms.RadioButton();
            this.optTransferRecords = new System.Windows.Forms.RadioButton();
            this.optTransferAllData = new System.Windows.Forms.RadioButton();
            this.grpSource = new System.Windows.Forms.GroupBox();
            this.chkTransferWrongPhones = new System.Windows.Forms.CheckBox();
            this.chkTransferAnswer = new System.Windows.Forms.CheckBox();
            this.lblSrcCatalogError = new System.Windows.Forms.Label();
            this.lblSrcDataSourceError = new System.Windows.Forms.Label();
            this.lblSrcPasswordError = new System.Windows.Forms.Label();
            this.lblSrcUserIdError = new System.Windows.Forms.Label();
            this.lblSrcCatalog = new System.Windows.Forms.Label();
            this.lblSrcDataSource = new System.Windows.Forms.Label();
            this.txtSrcPassword = new System.Windows.Forms.TextBox();
            this.lblSrcPassword = new System.Windows.Forms.Label();
            this.txtSrcUserID = new System.Windows.Forms.TextBox();
            this.lblSrcUserId = new System.Windows.Forms.Label();
            this.txtSrcDataSource = new System.Windows.Forms.TextBox();
            this.txtSrcCatalog = new System.Windows.Forms.TextBox();
            this.grpTarget = new System.Windows.Forms.GroupBox();
            this.lblDocDescCodeError = new System.Windows.Forms.Label();
            this.cmbDocumentDescriptionCode = new System.Windows.Forms.ComboBox();
            this.lblDocDescriptCode = new System.Windows.Forms.Label();
            this.lblTgtCatalogError = new System.Windows.Forms.Label();
            this.lblTgtDataSourceError = new System.Windows.Forms.Label();
            this.lblTgtPasswordError = new System.Windows.Forms.Label();
            this.lblTgtUserIdError = new System.Windows.Forms.Label();
            this.lblTgtCatalog = new System.Windows.Forms.Label();
            this.lblTgtDataSource = new System.Windows.Forms.Label();
            this.txtTgtPassword = new System.Windows.Forms.TextBox();
            this.lblTgtPassword = new System.Windows.Forms.Label();
            this.txtTgtUserID = new System.Windows.Forms.TextBox();
            this.lblTgtUserId = new System.Windows.Forms.Label();
            this.txtTgtDataSource = new System.Windows.Forms.TextBox();
            this.txtTgtCatalog = new System.Windows.Forms.TextBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.chkDefaultData = new System.Windows.Forms.CheckBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblSrcLibrary = new System.Windows.Forms.Label();
            this.txtSourceDirectory = new System.Windows.Forms.TextBox();
            this.lblSourceDirectoryError = new System.Windows.Forms.Label();
            this.lblTgtDirectory = new System.Windows.Forms.Label();
            this.txtDestinationDirectory = new System.Windows.Forms.TextBox();
            this.lblDestinationDirError = new System.Windows.Forms.Label();
            this.grpFilesTransferDefinition = new System.Windows.Forms.GroupBox();
            this.grpDestinationLibrary = new System.Windows.Forms.GroupBox();
            this.btnEmployeesDestinationDirectory = new System.Windows.Forms.Button();
            this.btnDestinationDirectory = new System.Windows.Forms.Button();
            this.lblTgtEmployeesDirectory = new System.Windows.Forms.Label();
            this.lblEmployeesDestibationDirError = new System.Windows.Forms.Label();
            this.txtEmployeesDestinationDirectory = new System.Windows.Forms.TextBox();
            this.grpSourceLibrary = new System.Windows.Forms.GroupBox();
            this.btnSourceDirectory = new System.Windows.Forms.Button();
            this.chkSplitLibrary = new System.Windows.Forms.CheckBox();
            this.cmbCompany = new System.Windows.Forms.ComboBox();
            this.btnTransferMode = new System.Windows.Forms.Button();
            this.lblTransferMode = new System.Windows.Forms.Label();
            this.btnTransferModeAlt = new System.Windows.Forms.Button();
            this.lblUpdateMode = new System.Windows.Forms.Label();
            this.chkCheckTables = new System.Windows.Forms.CheckBox();
            this.grpSrcExtLibrary = new System.Windows.Forms.GroupBox();
            this.lblExtSrcLibrary = new System.Windows.Forms.Label();
            this.btnExtSourceDirectory = new System.Windows.Forms.Button();
            this.lblExtSourceDirectoryError = new System.Windows.Forms.Label();
            this.txtExtSourceDirectory = new System.Windows.Forms.TextBox();
            this.grpConnString.SuspendLayout();
            this.grpTransferOptions.SuspendLayout();
            this.grpSource.SuspendLayout();
            this.grpTarget.SuspendLayout();
            this.grpFilesTransferDefinition.SuspendLayout();
            this.grpDestinationLibrary.SuspendLayout();
            this.grpSourceLibrary.SuspendLayout();
            this.grpSrcExtLibrary.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpConnString
            // 
            this.grpConnString.Controls.Add(this.grpTransferOptions);
            this.grpConnString.Controls.Add(this.grpSource);
            this.grpConnString.Controls.Add(this.grpTarget);
            this.grpConnString.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpConnString.Location = new System.Drawing.Point(8, 7);
            this.grpConnString.Name = "grpConnString";
            this.grpConnString.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpConnString.Size = new System.Drawing.Size(892, 376);
            this.grpConnString.TabIndex = 1;
            this.grpConnString.TabStop = false;
            this.grpConnString.Text = "Connection String Definition";
            // 
            // grpTransferOptions
            // 
            this.grpTransferOptions.Controls.Add(this.optTransferFiles);
            this.grpTransferOptions.Controls.Add(this.optTransferRecords);
            this.grpTransferOptions.Controls.Add(this.optTransferAllData);
            this.grpTransferOptions.Location = new System.Drawing.Point(11, 290);
            this.grpTransferOptions.Name = "grpTransferOptions";
            this.grpTransferOptions.Size = new System.Drawing.Size(871, 76);
            this.grpTransferOptions.TabIndex = 4;
            this.grpTransferOptions.TabStop = false;
            this.grpTransferOptions.Text = "Transfer Options";
            // 
            // optTransferFiles
            // 
            this.optTransferFiles.AutoSize = true;
            this.optTransferFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optTransferFiles.Location = new System.Drawing.Point(684, 32);
            this.optTransferFiles.Name = "optTransferFiles";
            this.optTransferFiles.Size = new System.Drawing.Size(150, 24);
            this.optTransferFiles.TabIndex = 2;
            this.optTransferFiles.Text = "Transfer files only";
            this.optTransferFiles.UseVisualStyleBackColor = true;
            this.optTransferFiles.Visible = false;
            this.optTransferFiles.CheckedChanged += new System.EventHandler(this.optTransferFiles_CheckedChanged);
            // 
            // optTransferRecords
            // 
            this.optTransferRecords.AutoSize = true;
            this.optTransferRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optTransferRecords.Location = new System.Drawing.Point(365, 32);
            this.optTransferRecords.Name = "optTransferRecords";
            this.optTransferRecords.Size = new System.Drawing.Size(202, 24);
            this.optTransferRecords.TabIndex = 1;
            this.optTransferRecords.Text = "Transfer DB records only";
            this.optTransferRecords.UseVisualStyleBackColor = true;
            this.optTransferRecords.CheckedChanged += new System.EventHandler(this.optTransferRecords_CheckedChanged);
            // 
            // optTransferAllData
            // 
            this.optTransferAllData.AutoSize = true;
            this.optTransferAllData.Checked = true;
            this.optTransferAllData.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.optTransferAllData.Location = new System.Drawing.Point(15, 32);
            this.optTransferAllData.Name = "optTransferAllData";
            this.optTransferAllData.Size = new System.Drawing.Size(233, 24);
            this.optTransferAllData.TabIndex = 0;
            this.optTransferAllData.TabStop = true;
            this.optTransferAllData.Text = "Transfer DB records and files";
            this.optTransferAllData.UseVisualStyleBackColor = true;
            this.optTransferAllData.CheckedChanged += new System.EventHandler(this.optTransferAllData_CheckedChanged);
            // 
            // grpSource
            // 
            this.grpSource.Controls.Add(this.chkTransferWrongPhones);
            this.grpSource.Controls.Add(this.chkTransferAnswer);
            this.grpSource.Controls.Add(this.lblSrcCatalogError);
            this.grpSource.Controls.Add(this.lblSrcDataSourceError);
            this.grpSource.Controls.Add(this.lblSrcPasswordError);
            this.grpSource.Controls.Add(this.lblSrcUserIdError);
            this.grpSource.Controls.Add(this.lblSrcCatalog);
            this.grpSource.Controls.Add(this.lblSrcDataSource);
            this.grpSource.Controls.Add(this.txtSrcPassword);
            this.grpSource.Controls.Add(this.lblSrcPassword);
            this.grpSource.Controls.Add(this.txtSrcUserID);
            this.grpSource.Controls.Add(this.lblSrcUserId);
            this.grpSource.Controls.Add(this.txtSrcDataSource);
            this.grpSource.Controls.Add(this.txtSrcCatalog);
            this.grpSource.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpSource.ForeColor = System.Drawing.Color.MediumBlue;
            this.grpSource.Location = new System.Drawing.Point(452, 30);
            this.grpSource.Name = "grpSource";
            this.grpSource.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSource.Size = new System.Drawing.Size(430, 254);
            this.grpSource.TabIndex = 3;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "מסד נתונים המקורי (Sybase)";
            // 
            // chkTransferWrongPhones
            // 
            this.chkTransferWrongPhones.AutoSize = true;
            this.chkTransferWrongPhones.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTransferWrongPhones.ForeColor = System.Drawing.Color.Black;
            this.chkTransferWrongPhones.Location = new System.Drawing.Point(76, 220);
            this.chkTransferWrongPhones.Name = "chkTransferWrongPhones";
            this.chkTransferWrongPhones.Size = new System.Drawing.Size(314, 20);
            this.chkTransferWrongPhones.TabIndex = 21;
            this.chkTransferWrongPhones.Text = "Transfer incorrect phone numbers and emails";
            this.chkTransferWrongPhones.UseVisualStyleBackColor = true;
            this.chkTransferWrongPhones.CheckedChanged += new System.EventHandler(this.chkTransferWrongPhones_CheckedChanged);
            // 
            // chkTransferAnswer
            // 
            this.chkTransferAnswer.AutoSize = true;
            this.chkTransferAnswer.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkTransferAnswer.ForeColor = System.Drawing.Color.Black;
            this.chkTransferAnswer.Location = new System.Drawing.Point(30, 189);
            this.chkTransferAnswer.Name = "chkTransferAnswer";
            this.chkTransferAnswer.Size = new System.Drawing.Size(360, 20);
            this.chkTransferAnswer.TabIndex = 20;
            this.chkTransferAnswer.Text = "Transfer unpublished answers to external documents";
            this.chkTransferAnswer.UseVisualStyleBackColor = true;
            this.chkTransferAnswer.CheckedChanged += new System.EventHandler(this.chkTransferAnswer_CheckedChanged);
            // 
            // lblSrcCatalogError
            // 
            this.lblSrcCatalogError.AutoSize = true;
            this.lblSrcCatalogError.BackColor = System.Drawing.Color.White;
            this.lblSrcCatalogError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcCatalogError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcCatalogError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcCatalogError.Location = new System.Drawing.Point(220, 150);
            this.lblSrcCatalogError.Name = "lblSrcCatalogError";
            this.lblSrcCatalogError.Size = new System.Drawing.Size(64, 16);
            this.lblSrcCatalogError.TabIndex = 19;
            this.lblSrcCatalogError.Text = "שדה חובה";
            this.lblSrcCatalogError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcCatalogError.Visible = false;
            // 
            // lblSrcDataSourceError
            // 
            this.lblSrcDataSourceError.AutoSize = true;
            this.lblSrcDataSourceError.BackColor = System.Drawing.Color.White;
            this.lblSrcDataSourceError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcDataSourceError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcDataSourceError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcDataSourceError.Location = new System.Drawing.Point(220, 109);
            this.lblSrcDataSourceError.Name = "lblSrcDataSourceError";
            this.lblSrcDataSourceError.Size = new System.Drawing.Size(64, 16);
            this.lblSrcDataSourceError.TabIndex = 18;
            this.lblSrcDataSourceError.Text = "שדה חובה";
            this.lblSrcDataSourceError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcDataSourceError.Visible = false;
            // 
            // lblSrcPasswordError
            // 
            this.lblSrcPasswordError.AutoSize = true;
            this.lblSrcPasswordError.BackColor = System.Drawing.Color.White;
            this.lblSrcPasswordError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcPasswordError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcPasswordError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcPasswordError.Location = new System.Drawing.Point(220, 68);
            this.lblSrcPasswordError.Name = "lblSrcPasswordError";
            this.lblSrcPasswordError.Size = new System.Drawing.Size(64, 16);
            this.lblSrcPasswordError.TabIndex = 17;
            this.lblSrcPasswordError.Text = "שדה חובה";
            this.lblSrcPasswordError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcPasswordError.Visible = false;
            // 
            // lblSrcUserIdError
            // 
            this.lblSrcUserIdError.AutoSize = true;
            this.lblSrcUserIdError.BackColor = System.Drawing.Color.White;
            this.lblSrcUserIdError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSrcUserIdError.ForeColor = System.Drawing.Color.Red;
            this.lblSrcUserIdError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcUserIdError.Location = new System.Drawing.Point(220, 27);
            this.lblSrcUserIdError.Name = "lblSrcUserIdError";
            this.lblSrcUserIdError.Size = new System.Drawing.Size(64, 16);
            this.lblSrcUserIdError.TabIndex = 16;
            this.lblSrcUserIdError.Text = "שדה חובה";
            this.lblSrcUserIdError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSrcUserIdError.Visible = false;
            // 
            // lblSrcCatalog
            // 
            this.lblSrcCatalog.AutoSize = true;
            this.lblSrcCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcCatalog.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcCatalog.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcCatalog.Location = new System.Drawing.Point(6, 149);
            this.lblSrcCatalog.Name = "lblSrcCatalog";
            this.lblSrcCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcCatalog.Size = new System.Drawing.Size(82, 16);
            this.lblSrcCatalog.TabIndex = 15;
            this.lblSrcCatalog.Text = "Server Name";
            this.lblSrcCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSrcDataSource
            // 
            this.lblSrcDataSource.AutoSize = true;
            this.lblSrcDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcDataSource.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcDataSource.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcDataSource.Location = new System.Drawing.Point(6, 108);
            this.lblSrcDataSource.Name = "lblSrcDataSource";
            this.lblSrcDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcDataSource.Size = new System.Drawing.Size(80, 16);
            this.lblSrcDataSource.TabIndex = 14;
            this.lblSrcDataSource.Text = "Data Source";
            this.lblSrcDataSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSrcPassword
            // 
            this.txtSrcPassword.Enabled = false;
            this.txtSrcPassword.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcPassword.Location = new System.Drawing.Point(129, 64);
            this.txtSrcPassword.Name = "txtSrcPassword";
            this.txtSrcPassword.ReadOnly = true;
            this.txtSrcPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcPassword.Size = new System.Drawing.Size(261, 22);
            this.txtSrcPassword.TabIndex = 3;
            this.txtSrcPassword.Text = "sql";
            // 
            // lblSrcPassword
            // 
            this.lblSrcPassword.AutoSize = true;
            this.lblSrcPassword.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcPassword.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcPassword.Location = new System.Drawing.Point(6, 67);
            this.lblSrcPassword.Name = "lblSrcPassword";
            this.lblSrcPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcPassword.Size = new System.Drawing.Size(65, 16);
            this.lblSrcPassword.TabIndex = 12;
            this.lblSrcPassword.Text = "Password";
            this.lblSrcPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSrcUserID
            // 
            this.txtSrcUserID.Enabled = false;
            this.txtSrcUserID.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcUserID.Location = new System.Drawing.Point(129, 23);
            this.txtSrcUserID.Name = "txtSrcUserID";
            this.txtSrcUserID.ReadOnly = true;
            this.txtSrcUserID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcUserID.Size = new System.Drawing.Size(261, 22);
            this.txtSrcUserID.TabIndex = 1;
            this.txtSrcUserID.Text = "dba";
            // 
            // lblSrcUserId
            // 
            this.lblSrcUserId.AutoSize = true;
            this.lblSrcUserId.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblSrcUserId.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSrcUserId.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSrcUserId.Location = new System.Drawing.Point(6, 26);
            this.lblSrcUserId.Name = "lblSrcUserId";
            this.lblSrcUserId.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcUserId.Size = new System.Drawing.Size(49, 16);
            this.lblSrcUserId.TabIndex = 10;
            this.lblSrcUserId.Text = "User Id";
            this.lblSrcUserId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSrcDataSource
            // 
            this.txtSrcDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcDataSource.Location = new System.Drawing.Point(129, 105);
            this.txtSrcDataSource.Name = "txtSrcDataSource";
            this.txtSrcDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcDataSource.Size = new System.Drawing.Size(261, 22);
            this.txtSrcDataSource.TabIndex = 5;
            this.txtSrcDataSource.TextChanged += new System.EventHandler(this.txtSrcDataSource_TextChanged);
            // 
            // txtSrcCatalog
            // 
            this.txtSrcCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSrcCatalog.Location = new System.Drawing.Point(129, 146);
            this.txtSrcCatalog.Name = "txtSrcCatalog";
            this.txtSrcCatalog.ReadOnly = true;
            this.txtSrcCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSrcCatalog.Size = new System.Drawing.Size(261, 22);
            this.txtSrcCatalog.TabIndex = 7;
            // 
            // grpTarget
            // 
            this.grpTarget.Controls.Add(this.lblDocDescCodeError);
            this.grpTarget.Controls.Add(this.cmbDocumentDescriptionCode);
            this.grpTarget.Controls.Add(this.lblDocDescriptCode);
            this.grpTarget.Controls.Add(this.lblTgtCatalogError);
            this.grpTarget.Controls.Add(this.lblTgtDataSourceError);
            this.grpTarget.Controls.Add(this.lblTgtPasswordError);
            this.grpTarget.Controls.Add(this.lblTgtUserIdError);
            this.grpTarget.Controls.Add(this.lblTgtCatalog);
            this.grpTarget.Controls.Add(this.lblTgtDataSource);
            this.grpTarget.Controls.Add(this.txtTgtPassword);
            this.grpTarget.Controls.Add(this.lblTgtPassword);
            this.grpTarget.Controls.Add(this.txtTgtUserID);
            this.grpTarget.Controls.Add(this.lblTgtUserId);
            this.grpTarget.Controls.Add(this.txtTgtDataSource);
            this.grpTarget.Controls.Add(this.txtTgtCatalog);
            this.grpTarget.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.grpTarget.ForeColor = System.Drawing.Color.DarkRed;
            this.grpTarget.Location = new System.Drawing.Point(11, 30);
            this.grpTarget.Name = "grpTarget";
            this.grpTarget.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpTarget.Size = new System.Drawing.Size(430, 254);
            this.grpTarget.TabIndex = 2;
            this.grpTarget.TabStop = false;
            this.grpTarget.Text = " מסד נתונים היעדי (SQL Server)";
            // 
            // lblDocDescCodeError
            // 
            this.lblDocDescCodeError.AutoSize = true;
            this.lblDocDescCodeError.BackColor = System.Drawing.Color.White;
            this.lblDocDescCodeError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDocDescCodeError.ForeColor = System.Drawing.Color.Red;
            this.lblDocDescCodeError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDocDescCodeError.Location = new System.Drawing.Point(172, 219);
            this.lblDocDescCodeError.Name = "lblDocDescCodeError";
            this.lblDocDescCodeError.Size = new System.Drawing.Size(64, 16);
            this.lblDocDescCodeError.TabIndex = 25;
            this.lblDocDescCodeError.Text = "שדה חובה";
            this.lblDocDescCodeError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDocDescCodeError.Visible = false;
            // 
            // cmbDocumentDescriptionCode
            // 
            this.cmbDocumentDescriptionCode.BackColor = System.Drawing.Color.White;
            this.cmbDocumentDescriptionCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDocumentDescriptionCode.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDocumentDescriptionCode.FormattingEnabled = true;
            this.cmbDocumentDescriptionCode.Location = new System.Drawing.Point(6, 215);
            this.cmbDocumentDescriptionCode.Name = "cmbDocumentDescriptionCode";
            this.cmbDocumentDescriptionCode.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbDocumentDescriptionCode.Size = new System.Drawing.Size(411, 24);
            this.cmbDocumentDescriptionCode.TabIndex = 23;
            this.cmbDocumentDescriptionCode.SelectedIndexChanged += new System.EventHandler(this.cmbDocumentDescriptionCode_SelectedIndexChanged);
            this.cmbDocumentDescriptionCode.TextUpdate += new System.EventHandler(this.cmbDocumentDescriptionCode_TextUpdate);
            // 
            // lblDocDescriptCode
            // 
            this.lblDocDescriptCode.AutoSize = true;
            this.lblDocDescriptCode.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblDocDescriptCode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDocDescriptCode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDocDescriptCode.Location = new System.Drawing.Point(6, 191);
            this.lblDocDescriptCode.Name = "lblDocDescriptCode";
            this.lblDocDescriptCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblDocDescriptCode.Size = new System.Drawing.Size(178, 16);
            this.lblDocDescriptCode.TabIndex = 24;
            this.lblDocDescriptCode.Text = "Document Description Code: ";
            this.lblDocDescriptCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTgtCatalogError
            // 
            this.lblTgtCatalogError.AutoSize = true;
            this.lblTgtCatalogError.BackColor = System.Drawing.Color.White;
            this.lblTgtCatalogError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTgtCatalogError.ForeColor = System.Drawing.Color.Red;
            this.lblTgtCatalogError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtCatalogError.Location = new System.Drawing.Point(223, 150);
            this.lblTgtCatalogError.Name = "lblTgtCatalogError";
            this.lblTgtCatalogError.Size = new System.Drawing.Size(64, 16);
            this.lblTgtCatalogError.TabIndex = 20;
            this.lblTgtCatalogError.Text = "שדה חובה";
            this.lblTgtCatalogError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTgtCatalogError.Visible = false;
            // 
            // lblTgtDataSourceError
            // 
            this.lblTgtDataSourceError.AutoSize = true;
            this.lblTgtDataSourceError.BackColor = System.Drawing.Color.White;
            this.lblTgtDataSourceError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTgtDataSourceError.ForeColor = System.Drawing.Color.Red;
            this.lblTgtDataSourceError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtDataSourceError.Location = new System.Drawing.Point(223, 109);
            this.lblTgtDataSourceError.Name = "lblTgtDataSourceError";
            this.lblTgtDataSourceError.Size = new System.Drawing.Size(64, 16);
            this.lblTgtDataSourceError.TabIndex = 19;
            this.lblTgtDataSourceError.Text = "שדה חובה";
            this.lblTgtDataSourceError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTgtDataSourceError.Visible = false;
            // 
            // lblTgtPasswordError
            // 
            this.lblTgtPasswordError.AutoSize = true;
            this.lblTgtPasswordError.BackColor = System.Drawing.Color.White;
            this.lblTgtPasswordError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTgtPasswordError.ForeColor = System.Drawing.Color.Red;
            this.lblTgtPasswordError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtPasswordError.Location = new System.Drawing.Point(223, 68);
            this.lblTgtPasswordError.Name = "lblTgtPasswordError";
            this.lblTgtPasswordError.Size = new System.Drawing.Size(64, 16);
            this.lblTgtPasswordError.TabIndex = 18;
            this.lblTgtPasswordError.Text = "שדה חובה";
            this.lblTgtPasswordError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTgtPasswordError.Visible = false;
            // 
            // lblTgtUserIdError
            // 
            this.lblTgtUserIdError.AutoSize = true;
            this.lblTgtUserIdError.BackColor = System.Drawing.Color.White;
            this.lblTgtUserIdError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTgtUserIdError.ForeColor = System.Drawing.Color.Red;
            this.lblTgtUserIdError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtUserIdError.Location = new System.Drawing.Point(223, 26);
            this.lblTgtUserIdError.Name = "lblTgtUserIdError";
            this.lblTgtUserIdError.Size = new System.Drawing.Size(64, 16);
            this.lblTgtUserIdError.TabIndex = 17;
            this.lblTgtUserIdError.Text = "שדה חובה";
            this.lblTgtUserIdError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTgtUserIdError.Visible = false;
            // 
            // lblTgtCatalog
            // 
            this.lblTgtCatalog.AutoSize = true;
            this.lblTgtCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblTgtCatalog.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTgtCatalog.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtCatalog.Location = new System.Drawing.Point(6, 149);
            this.lblTgtCatalog.Name = "lblTgtCatalog";
            this.lblTgtCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtCatalog.Size = new System.Drawing.Size(52, 16);
            this.lblTgtCatalog.TabIndex = 7;
            this.lblTgtCatalog.Text = "Catalog";
            this.lblTgtCatalog.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTgtDataSource
            // 
            this.lblTgtDataSource.AutoSize = true;
            this.lblTgtDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblTgtDataSource.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTgtDataSource.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtDataSource.Location = new System.Drawing.Point(6, 108);
            this.lblTgtDataSource.Name = "lblTgtDataSource";
            this.lblTgtDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtDataSource.Size = new System.Drawing.Size(80, 16);
            this.lblTgtDataSource.TabIndex = 6;
            this.lblTgtDataSource.Text = "Data Source";
            this.lblTgtDataSource.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTgtPassword
            // 
            this.txtTgtPassword.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTgtPassword.Location = new System.Drawing.Point(132, 64);
            this.txtTgtPassword.Name = "txtTgtPassword";
            this.txtTgtPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTgtPassword.Size = new System.Drawing.Size(261, 22);
            this.txtTgtPassword.TabIndex = 2;
            this.txtTgtPassword.UseSystemPasswordChar = true;
            this.txtTgtPassword.TextChanged += new System.EventHandler(this.txtTgtPassword_TextChanged);
            // 
            // lblTgtPassword
            // 
            this.lblTgtPassword.AutoSize = true;
            this.lblTgtPassword.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblTgtPassword.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTgtPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtPassword.Location = new System.Drawing.Point(6, 67);
            this.lblTgtPassword.Name = "lblTgtPassword";
            this.lblTgtPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtPassword.Size = new System.Drawing.Size(65, 16);
            this.lblTgtPassword.TabIndex = 4;
            this.lblTgtPassword.Text = "Password";
            this.lblTgtPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTgtUserID
            // 
            this.txtTgtUserID.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTgtUserID.Location = new System.Drawing.Point(132, 22);
            this.txtTgtUserID.Name = "txtTgtUserID";
            this.txtTgtUserID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTgtUserID.Size = new System.Drawing.Size(261, 22);
            this.txtTgtUserID.TabIndex = 0;
            this.txtTgtUserID.TextChanged += new System.EventHandler(this.txtTgtUserID_TextChanged);
            // 
            // lblTgtUserId
            // 
            this.lblTgtUserId.AutoSize = true;
            this.lblTgtUserId.Font = new System.Drawing.Font("Arial", 9.75F);
            this.lblTgtUserId.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTgtUserId.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblTgtUserId.Location = new System.Drawing.Point(6, 26);
            this.lblTgtUserId.Name = "lblTgtUserId";
            this.lblTgtUserId.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtUserId.Size = new System.Drawing.Size(49, 16);
            this.lblTgtUserId.TabIndex = 2;
            this.lblTgtUserId.Text = "User Id";
            this.lblTgtUserId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTgtDataSource
            // 
            this.txtTgtDataSource.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTgtDataSource.Location = new System.Drawing.Point(132, 105);
            this.txtTgtDataSource.Name = "txtTgtDataSource";
            this.txtTgtDataSource.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTgtDataSource.Size = new System.Drawing.Size(261, 22);
            this.txtTgtDataSource.TabIndex = 4;
            this.txtTgtDataSource.TextChanged += new System.EventHandler(this.txtTgtDataSource_TextChanged);
            // 
            // txtTgtCatalog
            // 
            this.txtTgtCatalog.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtTgtCatalog.Location = new System.Drawing.Point(132, 146);
            this.txtTgtCatalog.Name = "txtTgtCatalog";
            this.txtTgtCatalog.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTgtCatalog.Size = new System.Drawing.Size(261, 22);
            this.txtTgtCatalog.TabIndex = 6;
            this.txtTgtCatalog.TextChanged += new System.EventHandler(this.txtTgtCatalog_TextChanged);
            this.txtTgtCatalog.Leave += new System.EventHandler(this.txtTgtCatalog_Leave);
            // 
            // txtStatus
            // 
            this.txtStatus.BackColor = System.Drawing.SystemColors.Window;
            this.txtStatus.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtStatus.Location = new System.Drawing.Point(8, 576);
            this.txtStatus.Multiline = true;
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtStatus.Size = new System.Drawing.Size(892, 62);
            this.txtStatus.TabIndex = 13;
            this.txtStatus.TabStop = false;
            // 
            // chkDefaultData
            // 
            this.chkDefaultData.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkDefaultData.AutoSize = true;
            this.chkDefaultData.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkDefaultData.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDefaultData.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkDefaultData.Location = new System.Drawing.Point(728, 647);
            this.chkDefaultData.Name = "chkDefaultData";
            this.chkDefaultData.Size = new System.Drawing.Size(85, 26);
            this.chkDefaultData.TabIndex = 17;
            this.chkDefaultData.Text = "ברירת מחדל";
            this.chkDefaultData.UseVisualStyleBackColor = true;
            this.chkDefaultData.CheckedChanged += new System.EventHandler(this.chkDefaultData_CheckedChanged);
            // 
            // chkShowPassword
            // 
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkShowPassword.Checked = true;
            this.chkShowPassword.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowPassword.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkShowPassword.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.chkShowPassword.Location = new System.Drawing.Point(727, 680);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(87, 20);
            this.chkShowPassword.TabIndex = 14;
            this.chkShowPassword.Text = "הצג סיסמה";
            this.chkShowPassword.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);
            // 
            // btnTransfer
            // 
            this.btnTransfer.BackColor = System.Drawing.Color.LightBlue;
            this.btnTransfer.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnTransfer.ForeColor = System.Drawing.Color.DarkRed;
            this.btnTransfer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnTransfer.Location = new System.Drawing.Point(327, 665);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(83, 30);
            this.btnTransfer.TabIndex = 15;
            this.btnTransfer.Text = "העברה";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(491, 665);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(83, 30);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "סגור";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblSrcLibrary
            // 
            this.lblSrcLibrary.AutoSize = true;
            this.lblSrcLibrary.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSrcLibrary.ForeColor = System.Drawing.Color.Black;
            this.lblSrcLibrary.Location = new System.Drawing.Point(6, 28);
            this.lblSrcLibrary.Name = "lblSrcLibrary";
            this.lblSrcLibrary.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSrcLibrary.Size = new System.Drawing.Size(65, 16);
            this.lblSrcLibrary.TabIndex = 21;
            this.lblSrcLibrary.Text = "Directory";
            this.lblSrcLibrary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSourceDirectory
            // 
            this.txtSourceDirectory.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtSourceDirectory.Location = new System.Drawing.Point(134, 25);
            this.txtSourceDirectory.Name = "txtSourceDirectory";
            this.txtSourceDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSourceDirectory.Size = new System.Drawing.Size(261, 22);
            this.txtSourceDirectory.TabIndex = 25;
            this.txtSourceDirectory.WordWrap = false;
            this.txtSourceDirectory.TextChanged += new System.EventHandler(this.txtSourceDirectory_TextChanged);
            // 
            // lblSourceDirectoryError
            // 
            this.lblSourceDirectoryError.AutoSize = true;
            this.lblSourceDirectoryError.BackColor = System.Drawing.Color.White;
            this.lblSourceDirectoryError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSourceDirectoryError.ForeColor = System.Drawing.Color.Red;
            this.lblSourceDirectoryError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblSourceDirectoryError.Location = new System.Drawing.Point(225, 28);
            this.lblSourceDirectoryError.Name = "lblSourceDirectoryError";
            this.lblSourceDirectoryError.Size = new System.Drawing.Size(64, 16);
            this.lblSourceDirectoryError.TabIndex = 26;
            this.lblSourceDirectoryError.Text = "שדה חובה";
            this.lblSourceDirectoryError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSourceDirectoryError.Visible = false;
            // 
            // lblTgtDirectory
            // 
            this.lblTgtDirectory.AutoSize = true;
            this.lblTgtDirectory.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTgtDirectory.ForeColor = System.Drawing.Color.Black;
            this.lblTgtDirectory.Location = new System.Drawing.Point(5, 28);
            this.lblTgtDirectory.Name = "lblTgtDirectory";
            this.lblTgtDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtDirectory.Size = new System.Drawing.Size(65, 16);
            this.lblTgtDirectory.TabIndex = 22;
            this.lblTgtDirectory.Text = "Directory";
            this.lblTgtDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDestinationDirectory
            // 
            this.txtDestinationDirectory.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtDestinationDirectory.Location = new System.Drawing.Point(143, 25);
            this.txtDestinationDirectory.Name = "txtDestinationDirectory";
            this.txtDestinationDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDestinationDirectory.Size = new System.Drawing.Size(261, 22);
            this.txtDestinationDirectory.TabIndex = 18;
            this.txtDestinationDirectory.TextChanged += new System.EventHandler(this.txtDestinationDirectory_TextChanged);
            // 
            // lblDestinationDirError
            // 
            this.lblDestinationDirError.AutoSize = true;
            this.lblDestinationDirError.BackColor = System.Drawing.Color.White;
            this.lblDestinationDirError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblDestinationDirError.ForeColor = System.Drawing.Color.Red;
            this.lblDestinationDirError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblDestinationDirError.Location = new System.Drawing.Point(234, 28);
            this.lblDestinationDirError.Name = "lblDestinationDirError";
            this.lblDestinationDirError.Size = new System.Drawing.Size(64, 16);
            this.lblDestinationDirError.TabIndex = 25;
            this.lblDestinationDirError.Text = "שדה חובה";
            this.lblDestinationDirError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDestinationDirError.Visible = false;
            // 
            // grpFilesTransferDefinition
            // 
            this.grpFilesTransferDefinition.Controls.Add(this.grpSrcExtLibrary);
            this.grpFilesTransferDefinition.Controls.Add(this.grpDestinationLibrary);
            this.grpFilesTransferDefinition.Controls.Add(this.grpSourceLibrary);
            this.grpFilesTransferDefinition.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpFilesTransferDefinition.Location = new System.Drawing.Point(8, 389);
            this.grpFilesTransferDefinition.Name = "grpFilesTransferDefinition";
            this.grpFilesTransferDefinition.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grpFilesTransferDefinition.Size = new System.Drawing.Size(892, 176);
            this.grpFilesTransferDefinition.TabIndex = 27;
            this.grpFilesTransferDefinition.TabStop = false;
            this.grpFilesTransferDefinition.Text = "Document Files Transfer Definition";
            // 
            // grpDestinationLibrary
            // 
            this.grpDestinationLibrary.Controls.Add(this.btnEmployeesDestinationDirectory);
            this.grpDestinationLibrary.Controls.Add(this.btnDestinationDirectory);
            this.grpDestinationLibrary.Controls.Add(this.lblTgtEmployeesDirectory);
            this.grpDestinationLibrary.Controls.Add(this.lblEmployeesDestibationDirError);
            this.grpDestinationLibrary.Controls.Add(this.txtEmployeesDestinationDirectory);
            this.grpDestinationLibrary.Controls.Add(this.lblTgtDirectory);
            this.grpDestinationLibrary.Controls.Add(this.lblDestinationDirError);
            this.grpDestinationLibrary.Controls.Add(this.txtDestinationDirectory);
            this.grpDestinationLibrary.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDestinationLibrary.ForeColor = System.Drawing.Color.DarkRed;
            this.grpDestinationLibrary.Location = new System.Drawing.Point(9, 21);
            this.grpDestinationLibrary.Name = "grpDestinationLibrary";
            this.grpDestinationLibrary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpDestinationLibrary.Size = new System.Drawing.Size(437, 91);
            this.grpDestinationLibrary.TabIndex = 1;
            this.grpDestinationLibrary.TabStop = false;
            this.grpDestinationLibrary.Text = "ספריית היעד";
            // 
            // btnEmployeesDestinationDirectory
            // 
            this.btnEmployeesDestinationDirectory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmployeesDestinationDirectory.ForeColor = System.Drawing.Color.Black;
            this.btnEmployeesDestinationDirectory.Location = new System.Drawing.Point(406, 59);
            this.btnEmployeesDestinationDirectory.Name = "btnEmployeesDestinationDirectory";
            this.btnEmployeesDestinationDirectory.Size = new System.Drawing.Size(28, 23);
            this.btnEmployeesDestinationDirectory.TabIndex = 30;
            this.btnEmployeesDestinationDirectory.Text = "...";
            this.btnEmployeesDestinationDirectory.UseVisualStyleBackColor = true;
            this.btnEmployeesDestinationDirectory.Click += new System.EventHandler(this.btnEmployeesDestinationDirectory_Click);
            // 
            // btnDestinationDirectory
            // 
            this.btnDestinationDirectory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDestinationDirectory.ForeColor = System.Drawing.Color.Black;
            this.btnDestinationDirectory.Location = new System.Drawing.Point(406, 25);
            this.btnDestinationDirectory.Name = "btnDestinationDirectory";
            this.btnDestinationDirectory.Size = new System.Drawing.Size(28, 23);
            this.btnDestinationDirectory.TabIndex = 29;
            this.btnDestinationDirectory.Text = "...";
            this.btnDestinationDirectory.UseVisualStyleBackColor = true;
            this.btnDestinationDirectory.Click += new System.EventHandler(this.btnDestinationDirectory_Click);
            // 
            // lblTgtEmployeesDirectory
            // 
            this.lblTgtEmployeesDirectory.AutoSize = true;
            this.lblTgtEmployeesDirectory.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTgtEmployeesDirectory.ForeColor = System.Drawing.Color.Black;
            this.lblTgtEmployeesDirectory.Location = new System.Drawing.Point(5, 62);
            this.lblTgtEmployeesDirectory.Name = "lblTgtEmployeesDirectory";
            this.lblTgtEmployeesDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTgtEmployeesDirectory.Size = new System.Drawing.Size(138, 16);
            this.lblTgtEmployeesDirectory.TabIndex = 27;
            this.lblTgtEmployeesDirectory.Text = "Employees Directory";
            this.lblTgtEmployeesDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEmployeesDestibationDirError
            // 
            this.lblEmployeesDestibationDirError.AutoSize = true;
            this.lblEmployeesDestibationDirError.BackColor = System.Drawing.Color.White;
            this.lblEmployeesDestibationDirError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEmployeesDestibationDirError.ForeColor = System.Drawing.Color.Red;
            this.lblEmployeesDestibationDirError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblEmployeesDestibationDirError.Location = new System.Drawing.Point(234, 62);
            this.lblEmployeesDestibationDirError.Name = "lblEmployeesDestibationDirError";
            this.lblEmployeesDestibationDirError.Size = new System.Drawing.Size(64, 16);
            this.lblEmployeesDestibationDirError.TabIndex = 28;
            this.lblEmployeesDestibationDirError.Text = "שדה חובה";
            this.lblEmployeesDestibationDirError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmployeesDestibationDirError.Visible = false;
            // 
            // txtEmployeesDestinationDirectory
            // 
            this.txtEmployeesDestinationDirectory.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtEmployeesDestinationDirectory.Location = new System.Drawing.Point(143, 59);
            this.txtEmployeesDestinationDirectory.Name = "txtEmployeesDestinationDirectory";
            this.txtEmployeesDestinationDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtEmployeesDestinationDirectory.Size = new System.Drawing.Size(261, 22);
            this.txtEmployeesDestinationDirectory.TabIndex = 26;
            this.txtEmployeesDestinationDirectory.TextChanged += new System.EventHandler(this.txtEmployeesDestinationDirectory_TextChanged);
            // 
            // grpSourceLibrary
            // 
            this.grpSourceLibrary.Controls.Add(this.btnSourceDirectory);
            this.grpSourceLibrary.Controls.Add(this.chkSplitLibrary);
            this.grpSourceLibrary.Controls.Add(this.lblSourceDirectoryError);
            this.grpSourceLibrary.Controls.Add(this.txtSourceDirectory);
            this.grpSourceLibrary.Controls.Add(this.lblSrcLibrary);
            this.grpSourceLibrary.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSourceLibrary.ForeColor = System.Drawing.Color.MediumBlue;
            this.grpSourceLibrary.Location = new System.Drawing.Point(454, 21);
            this.grpSourceLibrary.Name = "grpSourceLibrary";
            this.grpSourceLibrary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSourceLibrary.Size = new System.Drawing.Size(431, 80);
            this.grpSourceLibrary.TabIndex = 0;
            this.grpSourceLibrary.TabStop = false;
            this.grpSourceLibrary.Text = "ספריית המקור של מסמכים סרוקים";
            // 
            // btnSourceDirectory
            // 
            this.btnSourceDirectory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSourceDirectory.ForeColor = System.Drawing.Color.Black;
            this.btnSourceDirectory.Location = new System.Drawing.Point(398, 25);
            this.btnSourceDirectory.Name = "btnSourceDirectory";
            this.btnSourceDirectory.Size = new System.Drawing.Size(28, 23);
            this.btnSourceDirectory.TabIndex = 30;
            this.btnSourceDirectory.Text = "...";
            this.btnSourceDirectory.UseVisualStyleBackColor = true;
            this.btnSourceDirectory.Click += new System.EventHandler(this.btnSourceDirectory_Click);
            // 
            // chkSplitLibrary
            // 
            this.chkSplitLibrary.AutoSize = true;
            this.chkSplitLibrary.Checked = true;
            this.chkSplitLibrary.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSplitLibrary.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSplitLibrary.ForeColor = System.Drawing.Color.Black;
            this.chkSplitLibrary.Location = new System.Drawing.Point(330, 56);
            this.chkSplitLibrary.Name = "chkSplitLibrary";
            this.chkSplitLibrary.Size = new System.Drawing.Size(96, 20);
            this.chkSplitLibrary.TabIndex = 27;
            this.chkSplitLibrary.Text = "Split Library";
            this.chkSplitLibrary.UseVisualStyleBackColor = true;
            this.chkSplitLibrary.CheckedChanged += new System.EventHandler(this.chkSplitLibrary_CheckedChanged);
            // 
            // cmbCompany
            // 
            this.cmbCompany.FormattingEnabled = true;
            this.cmbCompany.Items.AddRange(new object[] {
            "היבטים",
            "מאר",
            "דר הירש"});
            this.cmbCompany.Location = new System.Drawing.Point(824, 648);
            this.cmbCompany.Name = "cmbCompany";
            this.cmbCompany.Size = new System.Drawing.Size(75, 25);
            this.cmbCompany.TabIndex = 28;
            this.cmbCompany.Text = "היבטים";
            this.cmbCompany.SelectedIndexChanged += new System.EventHandler(this.cmbCompany_SelectedIndexChanged);
            // 
            // btnTransferMode
            // 
            this.btnTransferMode.BackColor = System.Drawing.Color.LimeGreen;
            this.btnTransferMode.Enabled = false;
            this.btnTransferMode.FlatAppearance.BorderSize = 0;
            this.btnTransferMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransferMode.Location = new System.Drawing.Point(245, 649);
            this.btnTransferMode.Name = "btnTransferMode";
            this.btnTransferMode.Size = new System.Drawing.Size(15, 15);
            this.btnTransferMode.TabIndex = 29;
            this.btnTransferMode.UseVisualStyleBackColor = false;
            // 
            // lblTransferMode
            // 
            this.lblTransferMode.AutoSize = true;
            this.lblTransferMode.Location = new System.Drawing.Point(63, 648);
            this.lblTransferMode.Name = "lblTransferMode";
            this.lblTransferMode.Size = new System.Drawing.Size(177, 17);
            this.lblTransferMode.TabIndex = 30;
            this.lblTransferMode.Text = "Transfer All Records Mode";
            // 
            // btnTransferModeAlt
            // 
            this.btnTransferModeAlt.BackColor = System.Drawing.Color.Orange;
            this.btnTransferModeAlt.Enabled = false;
            this.btnTransferModeAlt.FlatAppearance.BorderSize = 0;
            this.btnTransferModeAlt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransferModeAlt.Location = new System.Drawing.Point(245, 662);
            this.btnTransferModeAlt.Name = "btnTransferModeAlt";
            this.btnTransferModeAlt.Size = new System.Drawing.Size(15, 15);
            this.btnTransferModeAlt.TabIndex = 31;
            this.btnTransferModeAlt.UseVisualStyleBackColor = false;
            // 
            // lblUpdateMode
            // 
            this.lblUpdateMode.AutoSize = true;
            this.lblUpdateMode.Location = new System.Drawing.Point(38, 661);
            this.lblUpdateMode.Name = "lblUpdateMode";
            this.lblUpdateMode.Size = new System.Drawing.Size(202, 17);
            this.lblUpdateMode.TabIndex = 32;
            this.lblUpdateMode.Text = "AddNew+Update+Delete Mode";
            this.lblUpdateMode.Visible = false;
            // 
            // chkCheckTables
            // 
            this.chkCheckTables.AutoSize = true;
            this.chkCheckTables.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkCheckTables.Checked = true;
            this.chkCheckTables.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCheckTables.Location = new System.Drawing.Point(86, 683);
            this.chkCheckTables.Name = "chkCheckTables";
            this.chkCheckTables.Size = new System.Drawing.Size(173, 21);
            this.chkCheckTables.TabIndex = 33;
            this.chkCheckTables.Text = "בדיקת טבלאות לפני הסבה";
            this.chkCheckTables.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkCheckTables.TextImageRelation = System.Windows.Forms.TextImageRelation.TextAboveImage;
            this.chkCheckTables.UseVisualStyleBackColor = true;
            // 
            // grpSrcExtLibrary
            // 
            this.grpSrcExtLibrary.Controls.Add(this.btnExtSourceDirectory);
            this.grpSrcExtLibrary.Controls.Add(this.lblExtSourceDirectoryError);
            this.grpSrcExtLibrary.Controls.Add(this.txtExtSourceDirectory);
            this.grpSrcExtLibrary.Controls.Add(this.lblExtSrcLibrary);
            this.grpSrcExtLibrary.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpSrcExtLibrary.ForeColor = System.Drawing.Color.MediumBlue;
            this.grpSrcExtLibrary.Location = new System.Drawing.Point(454, 110);
            this.grpSrcExtLibrary.Name = "grpSrcExtLibrary";
            this.grpSrcExtLibrary.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpSrcExtLibrary.Size = new System.Drawing.Size(431, 57);
            this.grpSrcExtLibrary.TabIndex = 2;
            this.grpSrcExtLibrary.TabStop = false;
            this.grpSrcExtLibrary.Text = "ספריית המקור של מסמכים חיצוניים";
            // 
            // lblExtSrcLibrary
            // 
            this.lblExtSrcLibrary.AutoSize = true;
            this.lblExtSrcLibrary.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExtSrcLibrary.ForeColor = System.Drawing.Color.Black;
            this.lblExtSrcLibrary.Location = new System.Drawing.Point(6, 28);
            this.lblExtSrcLibrary.Name = "lblExtSrcLibrary";
            this.lblExtSrcLibrary.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblExtSrcLibrary.Size = new System.Drawing.Size(88, 16);
            this.lblExtSrcLibrary.TabIndex = 22;
            this.lblExtSrcLibrary.Text = "Ext Directory";
            this.lblExtSrcLibrary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnExtSourceDirectory
            // 
            this.btnExtSourceDirectory.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExtSourceDirectory.ForeColor = System.Drawing.Color.Black;
            this.btnExtSourceDirectory.Location = new System.Drawing.Point(398, 25);
            this.btnExtSourceDirectory.Name = "btnExtSourceDirectory";
            this.btnExtSourceDirectory.Size = new System.Drawing.Size(28, 23);
            this.btnExtSourceDirectory.TabIndex = 33;
            this.btnExtSourceDirectory.Text = "...";
            this.btnExtSourceDirectory.UseVisualStyleBackColor = true;
            this.btnExtSourceDirectory.Click += new System.EventHandler(this.btnExtSourceDirectory_Click);
            // 
            // lblExtSourceDirectoryError
            // 
            this.lblExtSourceDirectoryError.AutoSize = true;
            this.lblExtSourceDirectoryError.BackColor = System.Drawing.Color.White;
            this.lblExtSourceDirectoryError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblExtSourceDirectoryError.ForeColor = System.Drawing.Color.Red;
            this.lblExtSourceDirectoryError.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblExtSourceDirectoryError.Location = new System.Drawing.Point(225, 28);
            this.lblExtSourceDirectoryError.Name = "lblExtSourceDirectoryError";
            this.lblExtSourceDirectoryError.Size = new System.Drawing.Size(64, 16);
            this.lblExtSourceDirectoryError.TabIndex = 32;
            this.lblExtSourceDirectoryError.Text = "שדה חובה";
            this.lblExtSourceDirectoryError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblExtSourceDirectoryError.Visible = false;
            // 
            // txtExtSourceDirectory
            // 
            this.txtExtSourceDirectory.Font = new System.Drawing.Font("Arial", 9.75F);
            this.txtExtSourceDirectory.Location = new System.Drawing.Point(134, 25);
            this.txtExtSourceDirectory.Name = "txtExtSourceDirectory";
            this.txtExtSourceDirectory.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtExtSourceDirectory.Size = new System.Drawing.Size(261, 22);
            this.txtExtSourceDirectory.TabIndex = 31;
            this.txtExtSourceDirectory.WordWrap = false;
            this.txtExtSourceDirectory.TextChanged += new System.EventHandler(this.txtExtSourceDirectory_TextChanged);
            // 
            // TransForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(907, 711);
            this.Controls.Add(this.chkCheckTables);
            this.Controls.Add(this.lblUpdateMode);
            this.Controls.Add(this.btnTransferModeAlt);
            this.Controls.Add(this.lblTransferMode);
            this.Controls.Add(this.btnTransferMode);
            this.Controls.Add(this.cmbCompany);
            this.Controls.Add(this.grpFilesTransferDefinition);
            this.Controls.Add(this.chkDefaultData);
            this.Controls.Add(this.chkShowPassword);
            this.Controls.Add(this.btnTransfer);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.grpConnString);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TransForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "הסבת נתונים";
            this.grpConnString.ResumeLayout(false);
            this.grpTransferOptions.ResumeLayout(false);
            this.grpTransferOptions.PerformLayout();
            this.grpSource.ResumeLayout(false);
            this.grpSource.PerformLayout();
            this.grpTarget.ResumeLayout(false);
            this.grpTarget.PerformLayout();
            this.grpFilesTransferDefinition.ResumeLayout(false);
            this.grpDestinationLibrary.ResumeLayout(false);
            this.grpDestinationLibrary.PerformLayout();
            this.grpSourceLibrary.ResumeLayout(false);
            this.grpSourceLibrary.PerformLayout();
            this.grpSrcExtLibrary.ResumeLayout(false);
            this.grpSrcExtLibrary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.Label lblSrcCatalogError;
        private System.Windows.Forms.Label lblSrcDataSourceError;
        private System.Windows.Forms.Label lblSrcPasswordError;
        private System.Windows.Forms.Label lblSrcUserIdError;
        private System.Windows.Forms.Label lblSrcCatalog;
        private System.Windows.Forms.Label lblSrcDataSource;
        private System.Windows.Forms.TextBox txtSrcPassword;
        private System.Windows.Forms.Label lblSrcPassword;
        private System.Windows.Forms.TextBox txtSrcUserID;
        private System.Windows.Forms.Label lblSrcUserId;
        private System.Windows.Forms.TextBox txtSrcDataSource;
        private System.Windows.Forms.TextBox txtSrcCatalog;
        private System.Windows.Forms.GroupBox grpTarget;
        private System.Windows.Forms.Label lblTgtCatalogError;
        private System.Windows.Forms.Label lblTgtDataSourceError;
        private System.Windows.Forms.Label lblTgtPasswordError;
        private System.Windows.Forms.Label lblTgtUserIdError;
        private System.Windows.Forms.Label lblTgtCatalog;
        private System.Windows.Forms.Label lblTgtDataSource;
        private System.Windows.Forms.TextBox txtTgtPassword;
        private System.Windows.Forms.Label lblTgtPassword;
        private System.Windows.Forms.TextBox txtTgtUserID;
        private System.Windows.Forms.Label lblTgtUserId;
        private System.Windows.Forms.TextBox txtTgtDataSource;
        private System.Windows.Forms.TextBox txtTgtCatalog;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.CheckBox chkDefaultData;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.CheckBox chkTransferAnswer;
        private System.Windows.Forms.GroupBox grpConnString;
        private System.Windows.Forms.ComboBox cmbDocumentDescriptionCode;
        private System.Windows.Forms.Label lblDocDescriptCode;
        private System.Windows.Forms.Label lblDocDescCodeError;
        private System.Windows.Forms.Label lblSrcLibrary;
        private System.Windows.Forms.TextBox txtSourceDirectory;
        private System.Windows.Forms.Label lblSourceDirectoryError;
        private System.Windows.Forms.Label lblTgtDirectory;
        private System.Windows.Forms.TextBox txtDestinationDirectory;
        private System.Windows.Forms.Label lblDestinationDirError;
        private System.Windows.Forms.GroupBox grpFilesTransferDefinition;
        private System.Windows.Forms.GroupBox grpSourceLibrary;
        private System.Windows.Forms.GroupBox grpDestinationLibrary;
        private System.Windows.Forms.CheckBox chkTransferWrongPhones;
        private System.Windows.Forms.ComboBox cmbCompany;
        private System.Windows.Forms.GroupBox grpTransferOptions;
        private System.Windows.Forms.RadioButton optTransferFiles;
        private System.Windows.Forms.RadioButton optTransferRecords;
        private System.Windows.Forms.RadioButton optTransferAllData;
        private System.Windows.Forms.CheckBox chkSplitLibrary;
        private System.Windows.Forms.Button btnTransferMode;
        private System.Windows.Forms.Label lblTransferMode;
        private System.Windows.Forms.Button btnTransferModeAlt;
        private System.Windows.Forms.Label lblUpdateMode;
        private System.Windows.Forms.Label lblTgtEmployeesDirectory;
        private System.Windows.Forms.Label lblEmployeesDestibationDirError;
        private System.Windows.Forms.TextBox txtEmployeesDestinationDirectory;
        private System.Windows.Forms.Button btnEmployeesDestinationDirectory;
        private System.Windows.Forms.Button btnDestinationDirectory;
        private System.Windows.Forms.Button btnSourceDirectory;
        private System.Windows.Forms.CheckBox chkCheckTables;
        private System.Windows.Forms.GroupBox grpSrcExtLibrary;
        private System.Windows.Forms.Button btnExtSourceDirectory;
        private System.Windows.Forms.Label lblExtSourceDirectoryError;
        private System.Windows.Forms.TextBox txtExtSourceDirectory;
        private System.Windows.Forms.Label lblExtSrcLibrary;
    }
}

