using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.DTOs
{
    public class StudentDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public eGrade Grade { get; set; }
        public string Phone { get; set; }
        public List<CourseDTO> Courses { get; set; }
    }
}
