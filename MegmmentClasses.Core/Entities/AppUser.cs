using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.Entities
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        // זה יהיה ה-ID של הסטודנט (קשר של 1 ל-1)
        public string StudentId { get; set; }
        public Student Student { get; set; }

        public string UserName { get; set; } // ברירת מחדל: StudentId
        public string Password { get; set; } // ברירת מחדל: Student.Phone
    }
}
