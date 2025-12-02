namespace StudentManagemenSystem.Forms
{
    partial class AddEditForm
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
            txtName = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtGrades = new TextBox();
            label5 = new Label();
            numAge = new NumericUpDown();
            cbCourse = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(124, 150);
            txtName.Name = "txtName";
            txtName.Size = new Size(179, 27);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DodgerBlue;
            label1.Location = new Point(254, 32);
            label1.Name = "label1";
            label1.Size = new Size(281, 41);
            label1.TabIndex = 2;
            label1.Text = "Add / Edit Student";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DodgerBlue;
            label2.Location = new Point(12, 150);
            label2.Name = "label2";
            label2.Size = new Size(106, 28);
            label2.TabIndex = 3;
            label2.Text = "Full Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DodgerBlue;
            label3.Location = new Point(12, 223);
            label3.Name = "label3";
            label3.Size = new Size(50, 28);
            label3.TabIndex = 5;
            label3.Text = "Age:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DodgerBlue;
            label4.Location = new Point(441, 223);
            label4.Name = "label4";
            label4.Size = new Size(77, 28);
            label4.TabIndex = 9;
            label4.Text = "Grades:";
            // 
            // txtGrades
            // 
            txtGrades.Location = new Point(553, 224);
            txtGrades.Name = "txtGrades";
            txtGrades.Size = new Size(190, 27);
            txtGrades.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DodgerBlue;
            label5.Location = new Point(441, 150);
            label5.Name = "label5";
            label5.Size = new Size(76, 28);
            label5.TabIndex = 7;
            label5.Text = "Course:";
            // 
            // numAge
            // 
            numAge.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            numAge.ForeColor = Color.DodgerBlue;
            numAge.Location = new Point(124, 223);
            numAge.Name = "numAge";
            numAge.Size = new Size(179, 34);
            numAge.TabIndex = 10;
            // 
            // cbCourse
            // 
            cbCourse.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCourse.FormattingEnabled = true;
            cbCourse.Location = new Point(553, 154);
            cbCourse.Name = "cbCourse";
            cbCourse.Size = new Size(190, 28);
            cbCourse.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.DodgerBlue;
            btnSave.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(169, 344);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(183, 48);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.DodgerBlue;
            btnCancel.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(441, 344);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(183, 48);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // AddEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(809, 457);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cbCourse);
            Controls.Add(numAge);
            Controls.Add(label4);
            Controls.Add(txtGrades);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtName);
            Name = "AddEditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddEditForm";
            Load += AddEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtGrades;
        private Label label5;
        private NumericUpDown numAge;
        private ComboBox cbCourse;
        private Button btnSave;
        private Button btnCancel;
    }
}