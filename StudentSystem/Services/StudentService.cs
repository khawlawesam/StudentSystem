using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;
using StudentSystem.Interfaces;
using System.Linq;

namespace StudentSystem.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext appDbContext;
        public StudentService(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        public List<Student> GetAllStudents()
        {
            return appDbContext.Students
                .AsNoTracking()
                .Include(s => s.Department)
                .ToList();
        }
        public List<Department> GetAllDepartments()
        {
            return appDbContext.Departments
                .AsNoTracking()
                .ToList();
        }
        public List<Student> FilterByDepartment(int departmentId)
        {
            return appDbContext.Students
                .AsNoTracking()
                .Include(s => s.Department)
                .Where(s => s.DepartmentId == departmentId)
                .OrderByDescending(s => s.Grade)
                .ToList();

        }
        public List<Student> GetTopStudents()
        {
            var studentsList = appDbContext.Students
                .AsNoTracking()
                .Include(s => s.Department)
                .ToList();
            if (studentsList.Count == 0)
            {
                return new List<Student>();
            }
            double maxGrade = studentsList.Max(s => s.Grade);
            return studentsList
                .Where(s => s.Grade <= maxGrade)
                .OrderByDescending(s => s.Grade)
                .Take(3)
                .ToList();
        }
        public double GetTotalGrade(IEnumerable<Student> students)
        {
            return students.Sum(s => s.Grade);
        }
        public void Add(Student student)
        {
            appDbContext.Students.Add(student);
            appDbContext.SaveChanges();
        }
        public void Edit(Student student)
        {
            appDbContext.Students.Update(student);
            appDbContext.SaveChanges();
        }
        public void Remove(int id)
        {
            var item = appDbContext.Students.Find(id);
            if (item != null)
            {
                appDbContext.Students.Remove(item);
                appDbContext.SaveChanges();
            }
        }

    }
}
   
