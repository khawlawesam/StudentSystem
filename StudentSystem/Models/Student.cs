using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
    public  class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? ClassRoom { get; set; }
        public string? AcademicYear { get; set; }
        public double Grade { get; set; }
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
    }
}
