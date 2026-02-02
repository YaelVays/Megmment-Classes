using System.ComponentModel.DataAnnotations;

namespace MegmmentClasses.Core.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public string NameCourse { get; set; }
        public string TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        public eGrade GradeStart { get; set; }
        public eGrade GradeEnd { get; set; }
        public eDays Days { get; set; }
        public TimeOnly Time { get; set; }
        public List<Student> Students{ get; set; }
    }
}