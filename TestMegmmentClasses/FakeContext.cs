using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MegmmentClasses.Entities;


namespace TestMegmmentClasses
{
    internal class FakeContext
    {
        public static  List<Student> students { get; set; }
        public static List<course> courses { get; set; }
        public static List<Techer> Techers { get; set; }

        public FakeContext()
        {
            students = new List<Student> { new Student { Id = "58", Name = "Shira Ifrach", Grade = eGrade.א, Phon="0527144432"}
            , new Student { Id = "100", Name = "Batya Tam", Grade = eGrade.ה Phone = "054564432" } };

           
            courses=new List<course>  {  new Course {  Code = 1,  NameCourse = "Gym",  Teacher = new Teacher { Id = "123456782", Name = "Chana Cohen", Phone = "0556726726" },
                    GradeEnd = eGrade.ב, GradeStart = eGrade.א,  Days = eDays.רביעי,  Time = new TimeOnly(15, 30),
                    Students = new List<Student> { new Student { Id = "123456782", Grade = eGrade.א, Phone = "0548488484", Name = "Miryam Levin" } }
                },
            new Course {  Code = 2,  NameCourse = "Gym",  Teacher = new Teacher { Id = "10", Name = "Aviva", Phone = "0555559878" },
                    GradeEnd = eGrade.ד, GradeStart = eGrade.ו,  Days = eDays.רביעי,  Time = new TimeOnly(17, 30),
                    Students = new List<Student> { new Student { Id = "58", Grade = eGrade.א, Phone = "0527144432", Name = "Shira Ifrach" } }
            };

            Techers = new List<Techer> {new Techer { Id:"10", Name:"Aviva", Phone"0555559878" } , new Techer { Id:"123456782", Name:"Chana Cohen", Phone="0556726726" } };



        }
    }
}
