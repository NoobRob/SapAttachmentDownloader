namespace SapAttachmentDownloader.WinForms
{
    partial class NamingComposer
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

        #region Vom Komponenten-Designer generierter Code

        private void InitializeComponent()
        {
            grpMain = new GroupBox();
            rbMode1 = new RadioButton();
            rbMode2 = new RadioButton();
            lblAvailable = new Label();
            lstAvailable = new ListBox();
            btnAddField = new Button();
            btnRemoveField = new Button();
            lblSelected = new Label();
            lstSelected = new ListBox();
            btnMoveUp = new Button();
            btnMoveDown = new Button();
            lblLiteral = new Label();
            txtLiteral = new TextBox();
            btnAddText = new Button();
            lblSeparator = new Label();
            txtSeparator = new TextBox();
            lblDateFormat = new Label();
            txtDateFormat = new TextBox();
            lblPreview = new Label();
            lblTip = new Label();
            grpMain.SuspendLayout();
            SuspendLayout();
            // 
            // grpMain
            // 
            grpMain.Controls.Add(rbMode1);
            grpMain.Controls.Add(rbMode2);
            grpMain.Controls.Add(lblAvailable);
            grpMain.Controls.Add(lstAvailable);
            grpMain.Controls.Add(btnAddField);
            grpMain.Controls.Add(btnRemoveField);
            grpMain.Controls.Add(lblSelected);
            grpMain.Controls.Add(lstSelected);
            grpMain.Controls.Add(btnMoveUp);
            grpMain.Controls.Add(btnMoveDown);
            grpMain.Controls.Add(lblLiteral);
            grpMain.Controls.Add(txtLiteral);
            grpMain.Controls.Add(btnAddText);
            grpMain.Controls.Add(lblSeparator);
            grpMain.Controls.Add(txtSeparator);
            grpMain.Controls.Add(lblDateFormat);
            grpMain.Controls.Add(txtDateFormat);
            grpMain.Controls.Add(lblPreview);
            grpMain.Controls.Add(lblTip);
            grpMain.Dock = DockStyle.Fill;
            grpMain.Location = new Point(0, 0);
            grpMain.Margin = new Padding(4, 5, 4, 5);
            grpMain.Name = "grpMain";
            grpMain.Padding = new Padding(4, 5, 4, 5);
            grpMain.Size = new Size(843, 517);
            grpMain.TabIndex = 0;
            grpMain.TabStop = false;
            grpMain.Text = "Benennung";
            // 
            // rbMode1
            // 
            rbMode1.AutoSize = true;
            rbMode1.Checked = true;
            rbMode1.Location = new Point(17, 40);
            rbMode1.Margin = new Padding(4, 5, 4, 5);
            rbMode1.Name = "rbMode1";
            rbMode1.Size = new Size(108, 29);
            rbMode1.TabIndex = 0;
            rbMode1.TabStop = true;
            rbMode1.Text = "Modus 1";
            rbMode1.UseVisualStyleBackColor = true;
            // 
            // rbMode2
            // 
            rbMode2.AutoSize = true;
            rbMode2.Location = new Point(429, 40);
            rbMode2.Margin = new Padding(4, 5, 4, 5);
            rbMode2.Name = "rbMode2";
            rbMode2.Size = new Size(108, 29);
            rbMode2.TabIndex = 1;
            rbMode2.Text = "Modus 2";
            rbMode2.UseVisualStyleBackColor = true;
            // 
            // lblAvailable
            // 
            lblAvailable.AutoSize = true;
            lblAvailable.Location = new Point(17, 87);
            lblAvailable.Margin = new Padding(4, 0, 4, 0);
            lblAvailable.Name = "lblAvailable";
            lblAvailable.Size = new Size(152, 25);
            lblAvailable.TabIndex = 2;
            lblAvailable.Text = "Verfügbare Felder";
            // 
            // lstAvailable
            // 
            lstAvailable.FormattingEnabled = true;
            lstAvailable.ItemHeight = 25;
            lstAvailable.Location = new Point(17, 117);
            lstAvailable.Margin = new Padding(4, 5, 4, 5);
            lstAvailable.Name = "lstAvailable";
            lstAvailable.SelectionMode = SelectionMode.MultiExtended;
            lstAvailable.Size = new Size(341, 179);
            lstAvailable.TabIndex = 3;
            // 
            // btnAddField
            // 
            btnAddField.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold);
            btnAddField.Location = new Point(366, 145);
            btnAddField.Margin = new Padding(4, 5, 4, 5);
            btnAddField.Name = "btnAddField";
            btnAddField.Size = new Size(43, 45);
            btnAddField.TabIndex = 4;
            btnAddField.Text = ">";
            btnAddField.UseVisualStyleBackColor = true;
            // 
            // btnRemoveField
            // 
            btnRemoveField.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold);
            btnRemoveField.Location = new Point(366, 228);
            btnRemoveField.Margin = new Padding(4, 5, 4, 5);
            btnRemoveField.Name = "btnRemoveField";
            btnRemoveField.Size = new Size(43, 45);
            btnRemoveField.TabIndex = 5;
            btnRemoveField.Text = "<";
            btnRemoveField.UseVisualStyleBackColor = true;
            // 
            // lblSelected
            // 
            lblSelected.AutoSize = true;
            lblSelected.Location = new Point(420, 87);
            lblSelected.Margin = new Padding(4, 0, 4, 0);
            lblSelected.Name = "lblSelected";
            lblSelected.Size = new Size(302, 25);
            lblSelected.TabIndex = 6;
            lblSelected.Text = "Ausgewählt (Reihenfolge = Ergebnis)";
            // 
            // lstSelected
            // 
            lstSelected.FormattingEnabled = true;
            lstSelected.ItemHeight = 25;
            lstSelected.Location = new Point(420, 117);
            lstSelected.Margin = new Padding(4, 5, 4, 5);
            lstSelected.Name = "lstSelected";
            lstSelected.SelectionMode = SelectionMode.MultiExtended;
            lstSelected.Size = new Size(341, 179);
            lstSelected.TabIndex = 7;
            // 
            // btnMoveUp
            // 
            btnMoveUp.Location = new Point(771, 145);
            btnMoveUp.Margin = new Padding(4, 5, 4, 5);
            btnMoveUp.Name = "btnMoveUp";
            btnMoveUp.Size = new Size(43, 45);
            btnMoveUp.TabIndex = 8;
            btnMoveUp.Text = "▲";
            btnMoveUp.UseVisualStyleBackColor = true;
            // 
            // btnMoveDown
            // 
            btnMoveDown.Location = new Point(771, 215);
            btnMoveDown.Margin = new Padding(4, 5, 4, 5);
            btnMoveDown.Name = "btnMoveDown";
            btnMoveDown.Size = new Size(43, 45);
            btnMoveDown.TabIndex = 9;
            btnMoveDown.Text = "▼";
            btnMoveDown.UseVisualStyleBackColor = true;
            btnMoveDown.Click += btnMoveDown_Click;
            // 
            // lblLiteral
            // 
            lblLiteral.AutoSize = true;
            lblLiteral.Location = new Point(17, 320);
            lblLiteral.Margin = new Padding(4, 0, 4, 0);
            lblLiteral.Name = "lblLiteral";
            lblLiteral.Size = new Size(94, 25);
            lblLiteral.TabIndex = 10;
            lblLiteral.Text = "Freier Text:";
            // 
            // txtLiteral
            // 
            txtLiteral.Location = new Point(129, 315);
            txtLiteral.Margin = new Padding(4, 5, 4, 5);
            txtLiteral.Name = "txtLiteral";
            txtLiteral.Size = new Size(227, 31);
            txtLiteral.TabIndex = 11;
            // 
            // btnAddText
            // 
            btnAddText.Location = new Point(369, 312);
            btnAddText.Margin = new Padding(4, 5, 4, 5);
            btnAddText.Name = "btnAddText";
            btnAddText.Size = new Size(186, 45);
            btnAddText.TabIndex = 12;
            btnAddText.Text = "Text hinzufügen";
            btnAddText.UseVisualStyleBackColor = true;
            // 
            // lblSeparator
            // 
            lblSeparator.AutoSize = true;
            lblSeparator.Location = new Point(17, 373);
            lblSeparator.Margin = new Padding(4, 0, 4, 0);
            lblSeparator.Name = "lblSeparator";
            lblSeparator.Size = new Size(116, 25);
            lblSeparator.TabIndex = 13;
            lblSeparator.Text = "Trennzeichen:";
            // 
            // txtSeparator
            // 
            txtSeparator.Location = new Point(134, 368);
            txtSeparator.Margin = new Padding(4, 5, 4, 5);
            txtSeparator.Name = "txtSeparator";
            txtSeparator.Size = new Size(113, 31);
            txtSeparator.TabIndex = 14;
            // 
            // lblDateFormat
            // 
            lblDateFormat.AutoSize = true;
            lblDateFormat.Location = new Point(286, 373);
            lblDateFormat.Margin = new Padding(4, 0, 4, 0);
            lblDateFormat.Name = "lblDateFormat";
            lblDateFormat.Size = new Size(132, 25);
            lblDateFormat.TabIndex = 15;
            lblDateFormat.Text = "Datumsformat:";
            // 
            // txtDateFormat
            // 
            txtDateFormat.Location = new Point(442, 368);
            txtDateFormat.Margin = new Padding(4, 5, 4, 5);
            txtDateFormat.Name = "txtDateFormat";
            txtDateFormat.Size = new Size(113, 31);
            txtDateFormat.TabIndex = 16;
            // 
            // lblPreview
            // 
            lblPreview.AutoSize = true;
            lblPreview.Location = new Point(17, 414);
            lblPreview.Margin = new Padding(4, 0, 4, 0);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new Size(88, 25);
            lblPreview.TabIndex = 17;
            lblPreview.Text = "Vorschau:";
            // 
            // lblTip
            // 
            lblTip.AutoSize = true;
            lblTip.ForeColor = Color.Gray;
            lblTip.Location = new Point(17, 458);
            lblTip.Margin = new Padding(4, 0, 4, 0);
            lblTip.MaximumSize = new Size(800, 0);
            lblTip.Name = "lblTip";
            lblTip.Size = new Size(47, 25);
            lblTip.TabIndex = 18;
            lblTip.Text = "Tipp";
            // 
            // NamingComposer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grpMain);
            Margin = new Padding(4, 5, 4, 5);
            Name = "NamingComposer";
            Size = new Size(843, 517);
            grpMain.ResumeLayout(false);
            grpMain.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpMain;
        private System.Windows.Forms.RadioButton rbMode1;
        private System.Windows.Forms.RadioButton rbMode2;
        private System.Windows.Forms.Label lblAvailable;
        private System.Windows.Forms.ListBox lstAvailable;
        private System.Windows.Forms.Button btnAddField;
        private System.Windows.Forms.Button btnRemoveField;
        private System.Windows.Forms.Label lblSelected;
        private System.Windows.Forms.ListBox lstSelected;
        private System.Windows.Forms.Button btnMoveUp;
        private System.Windows.Forms.Button btnMoveDown;
        private System.Windows.Forms.Label lblLiteral;
        private System.Windows.Forms.TextBox txtLiteral;
        private System.Windows.Forms.Button btnAddText;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.TextBox txtSeparator;
        private System.Windows.Forms.Label lblDateFormat;
        private System.Windows.Forms.TextBox txtDateFormat;
        private System.Windows.Forms.Label lblPreview;
        private System.Windows.Forms.Label lblTip;
    }
}
