using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.DTOs
{
    public class CourseDTOForTeacher
    {
        public int Code { get; set; }
        public string NameCourse { get; set; }
        public eGrade GradeStart { get; set; }
        public eGrade GradeEnd { get; set; }
        public eDays Days { get; set; }
        public TimeOnly Time { get; set; }
        public List<StudentDTO> Students { get; set; }
    }
}
