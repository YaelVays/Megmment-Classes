using MegmmentClasses.Core.Entities;
using MegmmentClasses.Core.Repositories;
using MegmmentClasses.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MegmmentClasses.Service
{
    public class CourseService:ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }
        public async Task<List<Course>> GetAllAsync()
        { return await _courseRepository.GetAllAsync(); }
        public async Task<Course> GetByCodeAsync(int Id)
        { return await _courseRepository.GetByCodeAsync(Id); }
        public async Task<Course> DeleteAsync(int Id)
        { 
            var c = await _courseRepository.DeleteAsync(Id);
            await _courseRepository.SaveAsync();
            return c;
        }
        public async Task<Course> UpdateAsync(Course course)
        { 
            var c = await _courseRepository.UpdateAsync(course);
            await _courseRepository.SaveAsync();
            return c;
        }
        public async Task<Course> AddAsync(Course course)
        {  
            var c = await _courseRepository.AddCourseAsync(course);
            await _courseRepository.SaveAsync();
            return c;
        }
    }
}
