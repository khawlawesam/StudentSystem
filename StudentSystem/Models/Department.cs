using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSystem.Models
{
   public class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public List<Student> Students { get; set; } = new();
    }
}
