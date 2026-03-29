using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.Repositories
{
    public interface IStudentRepository
    {
        public Task<List<Student>> GetAllAsync();
        public Task<Student> GetByIdAsync(string id);
        public Task<Student> GetByNameAsync(string name);
        public Task<Student> DeleteAsync(string id);
        public Task<Student> UpdateAsync(Student student);
        public Task<Student> AddAsync(Student student);
        public Task<int> SyncStudentsToUsersAsync();
        public Task<AppUser?> GetUserByCredentialsAsync(string userName, string password);
        public Task SaveAsync();
    }
}
