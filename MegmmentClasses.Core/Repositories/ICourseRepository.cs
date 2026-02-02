using MegmmentClasses.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Core.Repositories
{
    public interface ICourseRepository
    {
        public Task<List<Course>> GetAllAsync();
        public Task<Course> GetByCodeAsync(int Id);
        public Task<Course> DeleteAsync(int Id);
        public Task<Course> UpdateAsync(Course course);
        public Task<Course> AddCourseAsync(Course course);
        public Task SaveAsync();
    }
}