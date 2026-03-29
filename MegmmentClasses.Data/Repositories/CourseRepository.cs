using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MegmmentClasses.Data.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly DataContext _context;
        public CourseRepository(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.course.ToListAsync();
        }

        public async Task<Course> GetByCodeAsync(int Id)
        {
            return await _context.course.FirstOrDefaultAsync(c => c.Id == Id);
        }

        public async Task<Course> AddCourseAsync(Course course)
        {
            var result = await _context.course.AddAsync(course);
            return result.Entity;
        }

        public async Task<Course> UpdateAsync(Course course)
        {
            var c = await GetByCodeAsync(course.Id);
            c.TeacherId = course.TeacherId;
            c.NameCourse = course.NameCourse;
            c.Students = course.Students;
            c.Time = course.Time;
            c.Days = course.Days;
            c.GradeStart = course.GradeStart;
            c.GradeEnd = course.GradeEnd;
            return c;
        }

        public async Task<Course> DeleteAsync(int Id)
        {
            var c = await GetByCodeAsync(Id);
            _context.course.Remove(c);
            return c;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}