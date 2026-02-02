using MegmmentClasses.Core.Entities;

namespace MegmmentClasses.Models
{
    public class CoursePModel
    {
        public int Id { get; set; }
        public string NameCourse { get; set; }
        public string TeacherId { get; set; }
        public eGrade GradeStart { get; set; }
        public eGrade GradeEnd { get; set; }
        public eDays Days { get; set; }
        public TimeOnly Time { get; set; }
    }
}
