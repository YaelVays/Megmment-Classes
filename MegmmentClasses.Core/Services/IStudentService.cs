using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.Services
{
    public interface IStudentService
    {
        public Task<List<Student>> GetAllAsync();
        public Task<Student> GetByIdAsync(string id);
        public Task<Student> GetByNameAsync(string name);
        public Task<Student> DeleteAsync(string id);
        public Task<Student> UpdateAsync(Student student);
        public Task<Student> AddAsync(Student student);
    }
}
