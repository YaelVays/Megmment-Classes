using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.DTOs
{
    public class CourseDTO
    {
        public int Id { get; set; }
        public string NameCourse { get; set; }
        public TeacherDTO Teacher { get; set; }
        public eGrade GradeStart { get; set; }
        public eGrade GradeEnd { get; set; }
        public eDays Days { get; set; }
        public TimeOnly Time { get; set; }
    }
}
