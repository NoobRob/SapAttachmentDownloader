namespace SapAttachmentDownloader.WinForms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        private void InitializeComponent()
        {
            grpConnection = new GroupBox();
            lblHost = new Label();
            txtHost = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblCompanyCodes = new Label();
            txtCompanyCodes = new TextBox();
            lblFiscalYear = new Label();
            txtFiscalYear = new TextBox();
            lblOutputFolder = new Label();
            txtOutputFolder = new TextBox();
            btnBrowseFolder = new Button();
            pnlActions = new Panel();
            btnLoadInvoices = new Button();
            btnCheckAndDownload = new Button();
            btnSaveNaming = new Button();
            pnlNaming = new Panel();
            fileNaming = new NamingComposer();
            folderNaming = new NamingComposer();
            progress = new ProgressBar();
            splitMain = new SplitContainer();
            grid = new DataGridView();
            colCompanyCode = new DataGridViewTextBoxColumn();
            colSupplierInvoice = new DataGridViewTextBoxColumn();
            colSupplierReference = new DataGridViewTextBoxColumn();
            colPostingDate = new DataGridViewTextBoxColumn();
            colAccountingDocumentType = new DataGridViewTextBoxColumn();
            colSupplier = new DataGridViewTextBoxColumn();
            colInvoiceGrossAmount = new DataGridViewTextBoxColumn();
            colDocumentCurrency = new DataGridViewTextBoxColumn();
            colAttachmentCount = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            txtLog = new TextBox();
            grpConnection.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlNaming.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // grpConnection
            // 
            grpConnection.Controls.Add(lblHost);
            grpConnection.Controls.Add(txtHost);
            grpConnection.Controls.Add(lblUsername);
            grpConnection.Controls.Add(txtUsername);
            grpConnection.Controls.Add(lblPassword);
            grpConnection.Controls.Add(txtPassword);
            grpConnection.Controls.Add(lblCompanyCodes);
            grpConnection.Controls.Add(txtCompanyCodes);
            grpConnection.Controls.Add(lblFiscalYear);
            grpConnection.Controls.Add(txtFiscalYear);
            grpConnection.Controls.Add(lblOutputFolder);
            grpConnection.Controls.Add(txtOutputFolder);
            grpConnection.Controls.Add(btnBrowseFolder);
            grpConnection.Dock = DockStyle.Top;
            grpConnection.Location = new Point(0, 0);
            grpConnection.Margin = new Padding(4, 5, 4, 5);
            grpConnection.Name = "grpConnection";
            grpConnection.Padding = new Padding(4, 5, 4, 5);
            grpConnection.Size = new Size(1732, 160);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "SAP-Verbindung";
            // 
            // lblHost
            // 
            lblHost.AutoSize = true;
            lblHost.Location = new Point(17, 47);
            lblHost.Margin = new Padding(4, 0, 4, 0);
            lblHost.Name = "lblHost";
            lblHost.Size = new Size(54, 25);
            lblHost.TabIndex = 0;
            lblHost.Text = "Host:";
            // 
            // txtHost
            // 
            txtHost.Location = new Point(157, 42);
            txtHost.Margin = new Padding(4, 5, 4, 5);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(455, 31);
            txtHost.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(643, 47);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(84, 25);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Benutzer:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(743, 42);
            txtUsername.Margin = new Padding(4, 5, 4, 5);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(255, 31);
            txtUsername.TabIndex = 3;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(1029, 47);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(91, 25);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Kennwort:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(1129, 42);
            txtPassword.Margin = new Padding(4, 5, 4, 5);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(227, 31);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblCompanyCodes
            // 
            lblCompanyCodes.AutoSize = true;
            lblCompanyCodes.Location = new Point(17, 103);
            lblCompanyCodes.Margin = new Padding(4, 0, 4, 0);
            lblCompanyCodes.Name = "lblCompanyCodes";
            lblCompanyCodes.Size = new Size(138, 25);
            lblCompanyCodes.TabIndex = 6;
            lblCompanyCodes.Text = "Buchungskreise:";
            // 
            // txtCompanyCodes
            // 
            txtCompanyCodes.Location = new Point(157, 98);
            txtCompanyCodes.Margin = new Padding(4, 5, 4, 5);
            txtCompanyCodes.Name = "txtCompanyCodes";
            txtCompanyCodes.PlaceholderText = "z. B. 1010, 2000, 3000";
            txtCompanyCodes.Size = new Size(455, 31);
            txtCompanyCodes.TabIndex = 7;
            // 
            // lblFiscalYear
            // 
            lblFiscalYear.AutoSize = true;
            lblFiscalYear.Location = new Point(643, 103);
            lblFiscalYear.Margin = new Padding(4, 0, 4, 0);
            lblFiscalYear.Name = "lblFiscalYear";
            lblFiscalYear.Size = new Size(121, 25);
            lblFiscalYear.TabIndex = 8;
            lblFiscalYear.Text = "Geschäftsjahr:";
            // 
            // txtFiscalYear
            // 
            txtFiscalYear.Location = new Point(780, 98);
            txtFiscalYear.Margin = new Padding(4, 5, 4, 5);
            txtFiscalYear.Name = "txtFiscalYear";
            txtFiscalYear.Size = new Size(84, 31);
            txtFiscalYear.TabIndex = 9;
            // 
            // lblOutputFolder
            // 
            lblOutputFolder.AutoSize = true;
            lblOutputFolder.Location = new Point(890, 103);
            lblOutputFolder.Margin = new Padding(4, 0, 4, 0);
            lblOutputFolder.Name = "lblOutputFolder";
            lblOutputFolder.Size = new Size(96, 25);
            lblOutputFolder.TabIndex = 10;
            lblOutputFolder.Text = "Zielordner:";
            // 
            // txtOutputFolder
            // 
            txtOutputFolder.Location = new Point(997, 98);
            txtOutputFolder.Margin = new Padding(4, 5, 4, 5);
            txtOutputFolder.Name = "txtOutputFolder";
            txtOutputFolder.Size = new Size(301, 31);
            txtOutputFolder.TabIndex = 11;
            // 
            // btnBrowseFolder
            // 
            btnBrowseFolder.Location = new Point(1309, 97);
            btnBrowseFolder.Margin = new Padding(4, 5, 4, 5);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Size = new Size(49, 42);
            btnBrowseFolder.TabIndex = 12;
            btnBrowseFolder.Text = "...";
            btnBrowseFolder.UseVisualStyleBackColor = true;
            // 
            // pnlActions
            // 
            pnlActions.Controls.Add(btnLoadInvoices);
            pnlActions.Controls.Add(btnCheckAndDownload);
            pnlActions.Controls.Add(btnSaveNaming);
            pnlActions.Dock = DockStyle.Top;
            pnlActions.Location = new Point(0, 160);
            pnlActions.Margin = new Padding(4, 5, 4, 5);
            pnlActions.Name = "pnlActions";
            pnlActions.Size = new Size(1732, 91);
            pnlActions.TabIndex = 1;
            // 
            // btnLoadInvoices
            // 
            btnLoadInvoices.Location = new Point(17, 8);
            btnLoadInvoices.Margin = new Padding(4, 5, 4, 5);
            btnLoadInvoices.Name = "btnLoadInvoices";
            btnLoadInvoices.Size = new Size(371, 68);
            btnLoadInvoices.TabIndex = 0;
            btnLoadInvoices.Text = "1) Rechnungen laden";
            btnLoadInvoices.UseVisualStyleBackColor = true;
            // 
            // btnCheckAndDownload
            // 
            btnCheckAndDownload.Location = new Point(400, 8);
            btnCheckAndDownload.Margin = new Padding(4, 5, 4, 5);
            btnCheckAndDownload.Name = "btnCheckAndDownload";
            btnCheckAndDownload.Size = new Size(371, 68);
            btnCheckAndDownload.TabIndex = 1;
            btnCheckAndDownload.Text = "2) Anhänge prüfen && herunterladen";
            btnCheckAndDownload.UseVisualStyleBackColor = true;
            // 
            // btnSaveNaming
            // 
            btnSaveNaming.Location = new Point(1462, 19);
            btnSaveNaming.Margin = new Padding(4, 5, 4, 5);
            btnSaveNaming.Name = "btnSaveNaming";
            btnSaveNaming.Size = new Size(257, 47);
            btnSaveNaming.TabIndex = 2;
            btnSaveNaming.Text = "Einstellungen speichern";
            btnSaveNaming.UseVisualStyleBackColor = true;
            btnSaveNaming.Click += btnSaveNaming_Click;
            // 
            // pnlNaming
            // 
            pnlNaming.Controls.Add(fileNaming);
            pnlNaming.Controls.Add(folderNaming);
            pnlNaming.Dock = DockStyle.Top;
            pnlNaming.Location = new Point(0, 251);
            pnlNaming.Margin = new Padding(4, 5, 4, 5);
            pnlNaming.Name = "pnlNaming";
            pnlNaming.Size = new Size(1732, 631);
            pnlNaming.TabIndex = 2;
            // 
            // fileNaming
            // 
            fileNaming.Location = new Point(11, 13);
            fileNaming.Margin = new Padding(6, 8, 6, 8);
            fileNaming.Name = "fileNaming";
            fileNaming.Size = new Size(843, 603);
            fileNaming.TabIndex = 0;
            // 
            // folderNaming
            // 
            folderNaming.Location = new Point(871, 13);
            folderNaming.Margin = new Padding(6, 8, 6, 8);
            folderNaming.Name = "folderNaming";
            folderNaming.Size = new Size(843, 603);
            folderNaming.TabIndex = 1;
            // 
            // progress
            // 
            progress.Dock = DockStyle.Bottom;
            progress.Location = new Point(0, 1317);
            progress.Margin = new Padding(4, 5, 4, 5);
            progress.Name = "progress";
            progress.Size = new Size(1732, 30);
            progress.TabIndex = 4;
            // 
            // splitMain
            // 
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(0, 882);
            splitMain.Margin = new Padding(4, 5, 4, 5);
            splitMain.Name = "splitMain";
            splitMain.Orientation = Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            splitMain.Panel1.Controls.Add(grid);
            // 
            // splitMain.Panel2
            // 
            splitMain.Panel2.Controls.Add(txtLog);
            splitMain.Size = new Size(1732, 435);
            splitMain.SplitterDistance = 268;
            splitMain.SplitterWidth = 7;
            splitMain.TabIndex = 3;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grid.Columns.AddRange(new DataGridViewColumn[] { colCompanyCode, colSupplierInvoice, colSupplierReference, colPostingDate, colAccountingDocumentType, colSupplier, colInvoiceGrossAmount, colDocumentCurrency, colAttachmentCount, colStatus });
            grid.Dock = DockStyle.Fill;
            grid.Location = new Point(0, 0);
            grid.Margin = new Padding(4, 5, 4, 5);
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersWidth = 62;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1732, 268);
            grid.TabIndex = 0;
            // 
            // colCompanyCode
            // 
            colCompanyCode.DataPropertyName = "CompanyCode";
            colCompanyCode.HeaderText = "BuKr.";
            colCompanyCode.MinimumWidth = 8;
            colCompanyCode.Name = "colCompanyCode";
            colCompanyCode.ReadOnly = true;
            colCompanyCode.Width = 75;
            // 
            // colSupplierInvoice
            // 
            colSupplierInvoice.DataPropertyName = "SupplierInvoice";
            colSupplierInvoice.HeaderText = "Rechnungsnummer";
            colSupplierInvoice.MinimumWidth = 8;
            colSupplierInvoice.Name = "colSupplierInvoice";
            colSupplierInvoice.ReadOnly = true;
            colSupplierInvoice.Width = 180;
            // 
            // colSupplierReference
            // 
            colSupplierReference.DataPropertyName = "SupplierReference";
            colSupplierReference.HeaderText = "Lieferanten-Ref.";
            colSupplierReference.MinimumWidth = 8;
            colSupplierReference.Name = "colSupplierReference";
            colSupplierReference.ReadOnly = true;
            colSupplierReference.Width = 165;
            // 
            // colPostingDate
            // 
            colPostingDate.DataPropertyName = "PostingDate";
            colPostingDate.HeaderText = "Buchungsdatum";
            colPostingDate.MinimumWidth = 8;
            colPostingDate.Name = "colPostingDate";
            colPostingDate.ReadOnly = true;
            colPostingDate.Width = 165;
            // 
            // colAccountingDocumentType
            // 
            colAccountingDocumentType.DataPropertyName = "AccountingDocumentType";
            colAccountingDocumentType.HeaderText = "Typ";
            colAccountingDocumentType.MinimumWidth = 8;
            colAccountingDocumentType.Name = "colAccountingDocumentType";
            colAccountingDocumentType.ReadOnly = true;
            colAccountingDocumentType.Width = 75;
            // 
            // colSupplier
            // 
            colSupplier.DataPropertyName = "Supplier";
            colSupplier.HeaderText = "Lieferant-Nr.";
            colSupplier.MinimumWidth = 8;
            colSupplier.Name = "colSupplier";
            colSupplier.ReadOnly = true;
            colSupplier.Width = 135;
            // 
            // colInvoiceGrossAmount
            // 
            colInvoiceGrossAmount.DataPropertyName = "InvoiceGrossAmount";
            colInvoiceGrossAmount.HeaderText = "Bruttobetrag";
            colInvoiceGrossAmount.MinimumWidth = 8;
            colInvoiceGrossAmount.Name = "colInvoiceGrossAmount";
            colInvoiceGrossAmount.ReadOnly = true;
            colInvoiceGrossAmount.Width = 135;
            // 
            // colDocumentCurrency
            // 
            colDocumentCurrency.DataPropertyName = "DocumentCurrency";
            colDocumentCurrency.HeaderText = "Whrg.";
            colDocumentCurrency.MinimumWidth = 8;
            colDocumentCurrency.Name = "colDocumentCurrency";
            colDocumentCurrency.ReadOnly = true;
            colDocumentCurrency.Width = 75;
            // 
            // colAttachmentCount
            // 
            colAttachmentCount.DataPropertyName = "AttachmentCount";
            colAttachmentCount.HeaderText = "Anhänge";
            colAttachmentCount.MinimumWidth = 8;
            colAttachmentCount.Name = "colAttachmentCount";
            colAttachmentCount.ReadOnly = true;
            colAttachmentCount.Width = 105;
            // 
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStatus.DataPropertyName = "Status";
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 330;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // txtLog
            // 
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 10F);
            txtLog.Location = new Point(0, 0);
            txtLog.Margin = new Padding(4, 5, 4, 5);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.Size = new Size(1732, 160);
            txtLog.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1732, 1347);
            Controls.Add(splitMain);
            Controls.Add(progress);
            Controls.Add(pnlNaming);
            Controls.Add(pnlActions);
            Controls.Add(grpConnection);
            Margin = new Padding(4, 5, 4, 5);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FUCHS – SAP Eingangsrechnungen: Anhang-Download";
            Load += MainForm_Load;
            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            pnlActions.ResumeLayout(false);
            pnlNaming.ResumeLayout(false);
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpConnection;
        private System.Windows.Forms.Label lblHost;
        private System.Windows.Forms.TextBox txtHost;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblCompanyCodes;
        private System.Windows.Forms.TextBox txtCompanyCodes;
        private System.Windows.Forms.Label lblFiscalYear;
        private System.Windows.Forms.TextBox txtFiscalYear;
        private System.Windows.Forms.Label lblOutputFolder;
        private System.Windows.Forms.TextBox txtOutputFolder;
        private System.Windows.Forms.Button btnBrowseFolder;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnLoadInvoices;
        private System.Windows.Forms.Button btnCheckAndDownload;
        private System.Windows.Forms.Panel pnlNaming;
        private NamingComposer fileNaming;
        private NamingComposer folderNaming;
        private System.Windows.Forms.Button btnSaveNaming;
        private System.Windows.Forms.ProgressBar progress;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCompanyCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPostingDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAccountingDocumentType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInvoiceGrossAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDocumentCurrency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAttachmentCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.TextBox txtLog;
    }
}
