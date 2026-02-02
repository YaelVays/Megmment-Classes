using System.ComponentModel.DataAnnotations;

namespace MegmmentClasses.Core.Entities
{
    public class Student
    {
        [Key]
        public string Id { get; set; }
        public string Name { get; set; }
        public eGrade Grade { get; set; }
        public string Phone { get; set; }
        public List<Course> Courses { get; set; }
    }
}