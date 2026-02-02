using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MegmmentClasses.Data.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly DataContext _context;
        public TeacherRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _context.teacher.ToListAsync();
        }

        public async Task<Teacher> GetByIdAsync(string Id)
        {
            return await _context.teacher.FirstOrDefaultAsync(t => t.Id == Id);
        }

        public async Task<Teacher> GetByNameAsync(string name)
        {
            return await _context.teacher.FirstOrDefaultAsync(t => t.Name == name);
        }

        public async Task<Teacher> AddTeacherAsync(Teacher teacher)
        {
            var result = await _context.teacher.AddAsync(teacher);
            return result.Entity;
        }

        public async Task<Teacher> UpdateAsync(Teacher teacher)
        {
            var t = await GetByIdAsync(teacher.Id);
            t.Phone = teacher.Phone;
            t.Name = teacher.Name;
            t.Courses = teacher.Courses;
            return t;
        }

        public async Task<Teacher> DeleteAsync(string Id)
        {
            var t = await GetByIdAsync(Id);
            _context.teacher.Remove(t);
            return t;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}