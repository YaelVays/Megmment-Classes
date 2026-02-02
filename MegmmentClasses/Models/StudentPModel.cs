using MegmmentClasses.Core.DTOs;
using MegmmentClasses.Core.Entities;

namespace MegmmentClasses.Models
{
    public class StudentPModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public eGrade Grade { get; set; }
        public string Phone { get; set; }
    }
}
