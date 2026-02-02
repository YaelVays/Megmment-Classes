using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.Repositories
{
    public interface ITeacherRepository
    {
        public Task<List<Teacher>> GetAllAsync();
        public Task<Teacher> GetByIdAsync(string id);
        public Task<Teacher> GetByNameAsync(string name);
        public Task<Teacher> DeleteAsync(string id);
        public Task<Teacher> UpdateAsync(Teacher teacher);
        public Task<Teacher> AddTeacherAsync(Teacher teacher);
        public Task SaveAsync();
    }
}
