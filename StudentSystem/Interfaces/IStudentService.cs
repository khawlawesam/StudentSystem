using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        List<Department> GetAllDepartments();
        List<Student> FilterByDepartment(int departmentId);
        List<Student> GetTopStudents();
        double GetTotalGrade(IEnumerable<Student> students);
        void Add(Student student);
        void Edit(Student student);
        void Remove(int id);

    }
}
