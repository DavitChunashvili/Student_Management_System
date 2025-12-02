using StudentManagemenSystem.Forms;
using StudentManagemenSystem.Services;
using StudentManagemenSystem.Models;


namespace StudentManagemenSystem
{
    public partial class MainForm : Form 
    {
        private StudentService service = new StudentService();
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            studentsGrid.AutoGenerateColumns = true;
            studentsGrid.ReadOnly = true;
            studentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            studentsGrid.AllowUserToAddRows = false;   

            RefreshGrid();

        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Student selected = GetSelectedStudent();
            if(selected == null)
            {
                MessageBox.Show("Please select a student to update.");
                return;
            }
            AddEditForm form = new AddEditForm(selected);

            if(form.ShowDialog() == DialogResult.OK)
            {
                service.Update(selected);
                RefreshGrid();
            }

        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            Student selected = GetSelectedStudent();

            if(selected == null)
            {
                MessageBox.Show("Please Select a student to delete");
                return;
            }
            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete {selected.FullName}?",
                "Confirm delete",
                MessageBoxButtons.YesNo
                );
            if(result == DialogResult.Yes)
            {
                service.Delete(selected.Id);
                RefreshGrid();
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddEditForm form = new AddEditForm();

            if(form.ShowDialog() == DialogResult.OK)
            {
                Student newStudent = (Student)form.Tag;
                service.Add(newStudent);
                RefreshGrid();
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = searchTextBox.Text.ToLower().Trim();

            var filtered = service.GetAll()
                .Where(s =>
                       s.FullName.ToLower().Contains(keyword) ||
                       s.Course.ToLower().Contains(keyword)
                       ).
                       ToList();
            studentsGrid.DataSource = null;
            studentsGrid.DataSource = filtered;
        }
        private Student GetSelectedStudent()
        {
            if(studentsGrid.SelectedRows.Count == 0)
                return null;

            return studentsGrid.SelectedRows[0].DataBoundItem as Student;
            
        }

        private void RefreshGrid()
        {
            studentsGrid.DataSource = null;
            studentsGrid.DataSource = service.GetAll();
        }
    }
}
