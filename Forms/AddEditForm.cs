using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using StudentManagemenSystem.Models;

namespace StudentManagemenSystem.Forms
{
    public partial class AddEditForm : Form
    {
        private Student editingStudent;

        public AddEditForm()
        {
            InitializeComponent();
            InitializeCourses();
        }
        public AddEditForm(Student studentToEdit)
        {
            InitializeComponent();
            InitializeCourses();

            editingStudent = studentToEdit;

            txtName.Text = editingStudent.FullName;
            numAge.Value = editingStudent.Age;
            cbCourse.SelectedItem = editingStudent.Course;
            txtGrades.Text = string.Join(",", editingStudent.Grades);
        }

        private void InitializeCourses()
        {
            cbCourse.Items.Clear();
            cbCourse.Items.Add("Computer Science");
            cbCourse.Items.Add("Mathematics");
            cbCourse.Items.Add("Physics");
            cbCourse.Items.Add("Chemistry");
            cbCourse.Items.Add("Business");
            cbCourse.Items.Add("Engineering");
        }

        private void AddEditForm_Load(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Full Name Is Required,");
                return;
            }

            List<int> grades = new List<int>();
            if (!string.IsNullOrWhiteSpace(txtGrades.Text))
            {
                grades = txtGrades.Text
                    .Split(',')
                    .Select(g => int.Parse(g.Trim()))
                    .ToList();
            }
            if (editingStudent == null)
            {
                Student newStudent = new Student
                {
                    FullName = txtName.Text,
                    Age = (int)numAge.Value,
                    Course = cbCourse.SelectedItem?.ToString(),
                    Grades = grades
                };
                Tag = newStudent;
            }
            else
            {
                editingStudent.FullName = txtName.Text;
                editingStudent.Age = (int)numAge.Value;
                editingStudent.Course = cbCourse.SelectedItem?.ToString();
                editingStudent.Grades = grades;

                Tag = editingStudent;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
