using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StudentManagemenSystem.Models;

namespace StudentManagemenSystem.Services
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();

        private int nextId = 1;

        public List<Student> GetAll()
        {
            return students;
        }

        public void Add(Student student)
        {
            student.Id = nextId++;
            students.Add(student);
        }

        public void Update(Student updatedStudent)
        {
            var existing = students.FirstOrDefault(s => s.Id == updatedStudent.Id);
            if (existing == null) return;

            existing.FullName = updatedStudent.FullName;
            existing.Age = updatedStudent.Age;
            existing.Course = updatedStudent.Course;
            existing.Grades = updatedStudent.Grades;
        }

        public void Delete(int id)
        {
            students.RemoveAll(s => s.Id == id);
        }

    }
}
