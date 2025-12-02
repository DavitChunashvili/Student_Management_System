📘 Student Management System (C# Windows Forms)

A simple and beginner-friendly Student Management System built using C# Windows Forms.
This project demonstrates clean architecture, reusable forms, and basic CRUD operations without using a database.
It is designed for learning and portfolio purposes.

🚀 Features
✔ Add Student

Add a new student with:

Full Name

Age

Course

Grades (comma-separated)

✔ Edit Student

Select a student from the table and modify their information using the same form.

✔ Delete Student

Remove selected students with confirmation dialog.

✔ Search Students

Search by name or course in real time.

✔ Auto-calculated GPA

Grades are stored as a list of integers and the average is calculated automatically.

✔ Modern, clean DataGridView UI

Columns auto-resize to fill the form.

🏗 Project Structure
/StudentManagementSystem
│
├── Models
│   └── Student.cs
│
├── Services
│   └── StudentService.cs
│
├── Forms
│   ├── MainForm.cs
│   └── AddEditForm.cs
│
└── Program.cs

Models

Defines the Student class

Contains fields: Id, FullName, Age, Course, Grades

Includes a calculated property AverageGrade

Services

StudentService acts as an in-memory database

Handles Add, Update, Delete, GetAll

Forms

MainForm — displays student list and controls

AddEditForm — handles adding and editing student records

🖥 UI Overview
Main Window

DataGridView listing all students

Search bar

Buttons: Add, Edit, Delete

Add/Edit Form

TextBox for name

NumericUpDown for age

ComboBox for course selection

TextBox for grades

Save/Cancel buttons

🧠 How It Works
🔹 Adding a Student

User clicks Add Student

AddEditForm opens in Add mode

After saving:

A new Student object is created

Passed back using form.Tag

Added through StudentService.Add()

🔹 Editing a Student

User selects a row

Clicks Edit Student

Form opens with pre-filled fields

After saving:

Data is updated via StudentService.Update()

🔹 Deleting a Student

Removes selected student by ID

Refreshes the DataGridView

🧩 Technologies Used

C#

.NET Framework / .NET (Windows Forms)

LINQ

Object-oriented design


🎯 Future Improvements (Optional)

You can expand this project with:

JSON save/load support

SQL Server database

Student photos

Sorting and filtering

Dark/Light theme

Export to Excel

Pagination for large data

Custom UI theme (Guna UI, Bunifu, Siticone)